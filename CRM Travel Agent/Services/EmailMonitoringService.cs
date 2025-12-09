using CRM_Travel_Agent.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CRM_Travel_Agent.Services
{
    public class EmailMonitoringService : BackgroundService
    {
        private readonly ILogger<EmailMonitoringService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IServiceProvider _serviceProvider;
        private readonly HashSet<string> _processedMessageIds;
        private Timer? _timer;

        public EmailMonitoringService(
            ILogger<EmailMonitoringService> logger,
            IConfiguration configuration,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _configuration = configuration;
            _serviceProvider = serviceProvider;
            _processedMessageIds = new HashSet<string>();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Email Monitoring Service started");

            // Check if email integration is enabled
            var emailEnabled = _configuration.GetValue<bool>("Email:IsEnabled");
            if (!emailEnabled)
            {
                _logger.LogInformation("Email integration is disabled. Service will not monitor emails.");
                return;
            }

            // Run every 30 seconds
            _timer = new Timer(
                async (state) => await CheckEmailsAsync(),
                null,
                TimeSpan.Zero,  // Start immediately
                TimeSpan.FromSeconds(30));  // Run every 30 seconds

            // Keep the service running
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task CheckEmailsAsync()
        {
            try
            {
                // Check if email is still enabled
                var emailEnabled = _configuration.GetValue<bool>("Email:IsEnabled");
                if (!emailEnabled)
                {
                    return;
                }

                var autoCreateTickets = _configuration.GetValue<bool>("Email:AutoCreateTickets", true);
                if (!autoCreateTickets)
                {
                    _logger.LogDebug("Auto-create tickets is disabled. Skipping email check.");
                    return;
                }

                var emailAddress = _configuration["Email:EmailAddress"];
                var password = _configuration["Email:Password"];
                var imapServer = _configuration["Email:ImapServer"];
                var imapPort = _configuration.GetValue<int>("Email:ImapPort", 993);
                var useSsl = _configuration.GetValue<bool>("Email:UseSsl", true);

                if (string.IsNullOrWhiteSpace(emailAddress) || string.IsNullOrWhiteSpace(password))
                {
                    _logger.LogWarning("Email credentials not configured. Skipping email check.");
                    return;
                }

                using var client = new ImapClient();
                
                // Connect with timeout
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                await client.ConnectAsync(imapServer, imapPort, useSsl, cts.Token);
                await client.AuthenticateAsync(emailAddress, password, cts.Token);

                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadOnly, cts.Token);

                // Search for unread emails from the last 24 hours
                var yesterday = DateTime.Now.AddHours(-24);
                var query = SearchQuery.And(
                    SearchQuery.NotSeen,
                    SearchQuery.DeliveredAfter(yesterday)
                );

                var uids = await inbox.SearchAsync(query, cts.Token);

                _logger.LogInformation($"Found {uids.Count} unread email(s) from the last 24 hours");

                if (uids.Count > 0)
                {
                    // Process emails
                    var newEmailsProcessed = 0;

                    foreach (var uid in uids)
                    {
                        try
                        {
                            var message = await inbox.GetMessageAsync(uid, cts.Token);
                            
                            // Use Message-ID to prevent duplicate processing
                            var messageId = message.MessageId ?? $"{uid}_{message.Date:yyyyMMddHHmmss}";
                            
                            if (_processedMessageIds.Contains(messageId))
                            {
                                _logger.LogDebug($"Email already processed: {messageId}");
                                continue;
                            }

                            // Create ticket from email
                            await CreateTicketFromEmailAsync(message, messageId);
                            
                            _processedMessageIds.Add(messageId);
                            newEmailsProcessed++;

                            // Limit processed message IDs cache to prevent memory growth
                            if (_processedMessageIds.Count > 10000)
                            {
                                var toRemove = _processedMessageIds.Take(5000).ToList();
                                foreach (var id in toRemove)
                                {
                                    _processedMessageIds.Remove(id);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"Error processing email UID {uid}");
                        }
                    }

                    if (newEmailsProcessed > 0)
                    {
                        _logger.LogInformation($"Successfully created {newEmailsProcessed} ticket(s) from new emails");
                    }
                }

                await client.DisconnectAsync(true, cts.Token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking emails");
            }
        }

        private async Task CreateTicketFromEmailAsync(MimeKit.MimeMessage message, string messageId)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var ticketService = scope.ServiceProvider.GetRequiredService<ITicketService>();

                // Check if ticket already exists for this email message ID
                var existingTicket = await ticketService.GetTicketByEmailMessageIdAsync(messageId);
                if (existingTicket != null)
                {
                    _logger.LogDebug($"Ticket already exists for email Message-ID: {messageId} (Ticket: {existingTicket.TicketNumber})");
                    return;
                }

                // Extract email details
                var from = message.From.FirstOrDefault()?.ToString() ?? "Unknown";
                var subject = message.Subject ?? "No Subject";
                var body = message.TextBody ?? message.HtmlBody ?? "No content";

                // Get default settings
                var defaultDepartmentId = _configuration.GetValue<int?>("Email:DefaultDepartmentId");
                var defaultPriority = _configuration.GetValue<int>("Email:DefaultPriority", 2);

                // Create ticket
                var ticket = new Ticket
                {
                    TicketNumber = GenerateTicketNumber(),
                    Subject = TruncateString(subject, 200),
                    Content = TruncateString(body, 5000),
                    SenderEmail = ExtractEmailAddress(from),
                    EmailMessageId = messageId,  // Store the email message ID
                    Source = MessageSource.Email,
                    Status = TicketStatus.Active,
                    Priority = defaultPriority,
                    DepartmentId = defaultDepartmentId,
                    CreatedAt = DateTime.UtcNow
                };

                await ticketService.CreateTicketAsync(ticket);

                _logger.LogInformation($"Created ticket {ticket.TicketNumber} from email: {subject} (Message-ID: {messageId})");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating ticket from email: {message.Subject}");
                throw;
            }
        }

        private string GenerateTicketNumber()
        {
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            return $"TKT-{timestamp}-{random}";
        }

        private string ExtractEmailAddress(string fromField)
        {
            // Extract email from "Name <email@domain.com>" format
            var startIndex = fromField.IndexOf('<');
            var endIndex = fromField.IndexOf('>');

            if (startIndex >= 0 && endIndex > startIndex)
            {
                return fromField.Substring(startIndex + 1, endIndex - startIndex - 1);
            }

            // If no brackets, try to validate the whole string as email
            if (fromField.Contains('@'))
            {
                return fromField.Trim();
            }

            return fromField;
        }

        private string TruncateString(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            return value.Length <= maxLength ? value : value.Substring(0, maxLength - 3) + "...";
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Email Monitoring Service stopping");
            _timer?.Change(Timeout.Infinite, 0);
            await base.StopAsync(cancellationToken);
        }

        public override void Dispose()
        {
            _timer?.Dispose();
            base.Dispose();
        }
    }
}
