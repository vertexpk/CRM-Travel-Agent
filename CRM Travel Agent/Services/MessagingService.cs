using CRM_Travel_Agent.Models;

namespace CRM_Travel_Agent.Services
{
    public interface IMessagingService
    {
        Task<Ticket> ProcessIncomingMessageAsync(IncomingMessage message);
    }

    public class IncomingMessage
    {
        public MessageSource Source { get; set; }
        public string SenderEmail { get; set; }
        public string? SenderPhone { get; set; }
        public string? SenderName { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }
        public DateTime ReceivedAt { get; set; }
    }

    public class MessagingService : IMessagingService
    {
        private readonly ITicketService _ticketService;

        public MessagingService(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        public async Task<Ticket> ProcessIncomingMessageAsync(IncomingMessage message)
        {
            // Create a ticket from the incoming message
            var ticket = new Ticket
            {
                Subject = message.Subject ?? "No Subject",
                Content = message.Content,
                Source = message.Source,
                SenderEmail = message.SenderEmail,
                SenderPhone = message.SenderPhone,
                SenderName = message.SenderName,
                Status = TicketStatus.Active,
                Priority = DeterminePriority(message.Content)
            };

            // Auto-assign department based on message content or rules
            ticket.DepartmentId = await DetermineDepartmentAsync(message);

            // Create the ticket
            return await _ticketService.CreateTicketAsync(ticket);
        }

        private int DeterminePriority(string content)
        {
            // Simple priority determination logic
            var urgentKeywords = new[] { "urgent", "emergency", "asap", "critical", "immediately" };
            var highKeywords = new[] { "important", "priority", "soon" };

            var lowerContent = content.ToLower();

            if (urgentKeywords.Any(k => lowerContent.Contains(k)))
                return 4; // Urgent

            if (highKeywords.Any(k => lowerContent.Contains(k)))
                return 3; // High

            return 1; // Low (default)
        }

        private async Task<int?> DetermineDepartmentAsync(IncomingMessage message)
        {
            // Implement department routing logic based on:
            // - Keywords in subject/content
            // - Sender email domain
            // - Phone number patterns
            // - Time-based routing
            
            // For now, return null (unassigned)
            // This can be extended with ML-based routing or rule-based logic
            return await Task.FromResult<int?>(null);
        }
    }
}
