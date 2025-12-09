using Microsoft.AspNetCore.Mvc;
using CRM_Travel_Agent.Models.ViewModels;
using CRM_Travel_Agent.Services;
using System.Text.Json;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit;

namespace CRM_Travel_Agent.Controllers
{
    public class SettingsController : Controller
    {
        private readonly IDepartmentService _departmentService;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public SettingsController(
            IDepartmentService departmentService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _departmentService = departmentService;
            _configuration = configuration;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Integrations()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            var whatsappEnabled = _configuration.GetValue<bool>("WhatsApp:IsEnabled");
            var whatsappConfigured = !string.IsNullOrEmpty(_configuration["WhatsApp:AccessToken"]) && 
                                     !string.IsNullOrEmpty(_configuration["WhatsApp:PhoneNumberId"]);
            
            var emailEnabled = _configuration.GetValue<bool>("Email:IsEnabled");
            var emailConfigured = !string.IsNullOrEmpty(_configuration["Email:EmailAddress"]) && 
                                  !string.IsNullOrEmpty(_configuration["Email:Password"]);

            var viewModel = new IntegrationSettingsViewModel
            {
                WebhookBaseUrl = baseUrl,
                WhatsApp = new WhatsAppSettings
                {
                    IsEnabled = whatsappEnabled,
                    ApiUrl = _configuration["WhatsApp:ApiUrl"] ?? "https://graph.facebook.com/v18.0",
                    AccessToken = _configuration["WhatsApp:AccessToken"] ?? "",
                    PhoneNumberId = _configuration["WhatsApp:PhoneNumberId"] ?? "",
                    VerifyToken = _configuration["WhatsApp:VerifyToken"] ?? "crm_travel_agent_verify_token",
                    WebhookUrl = $"{baseUrl}/api/webhooks/whatsapp",
                    AutoCreateTickets = _configuration.GetValue<bool>("WhatsApp:AutoCreateTickets", true),
                    DefaultDepartmentId = _configuration.GetValue<int?>("WhatsApp:DefaultDepartmentId"),
                    DefaultPriority = _configuration.GetValue<int>("WhatsApp:DefaultPriority", 2),
                    ConnectionStatus = whatsappEnabled && whatsappConfigured ? "Configured" : "Not Configured"
                },
                Email = new EmailSettings
                {
                    IsEnabled = emailEnabled,
                    Provider = Enum.Parse<EmailProvider>(_configuration["Email:Provider"] ?? "Gmail"),
                    ImapServer = _configuration["Email:ImapServer"] ?? "",
                    ImapPort = _configuration.GetValue<int>("Email:ImapPort", 993),
                    SmtpServer = _configuration["Email:SmtpServer"] ?? "",
                    SmtpPort = _configuration.GetValue<int>("Email:SmtpPort", 587),
                    EmailAddress = _configuration["Email:EmailAddress"] ?? "",
                    Password = _configuration["Email:Password"] ?? "",
                    UseSsl = _configuration.GetValue<bool>("Email:UseSsl", true),
                    AutoCreateTickets = _configuration.GetValue<bool>("Email:AutoCreateTickets", true),
                    DefaultDepartmentId = _configuration.GetValue<int?>("Email:DefaultDepartmentId"),
                    DefaultPriority = _configuration.GetValue<int>("Email:DefaultPriority", 2),
                    CheckIntervalMinutes = _configuration.GetValue<int>("Email:CheckIntervalMinutes", 5),
                    ConnectionStatus = emailEnabled && emailConfigured ? "Configured" : "Not Configured"
                }
            };

            ViewBag.Departments = departments;
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> SaveWhatsAppSettings([FromBody] WhatsAppSettings settings)
        {
            try
            {
                if (string.IsNullOrEmpty(settings.AccessToken) && settings.IsEnabled)
                {
                    return Json(new { success = false, message = "Access Token is required when WhatsApp is enabled" });
                }

                // Save to appsettings.json
                var appSettingsPath = Path.Combine(_environment.ContentRootPath, "appsettings.json");
                var json = await System.IO.File.ReadAllTextAsync(appSettingsPath);
                var jsonObj = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                
                if (jsonObj != null)
                {
                    var whatsappConfig = new Dictionary<string, object>
                    {
                        { "IsEnabled", settings.IsEnabled },
                        { "ApiUrl", settings.ApiUrl },
                        { "AccessToken", settings.AccessToken },
                        { "PhoneNumberId", settings.PhoneNumberId },
                        { "VerifyToken", settings.VerifyToken },
                        { "AutoCreateTickets", settings.AutoCreateTickets },
                        { "DefaultDepartmentId", settings.DefaultDepartmentId },
                        { "DefaultPriority", settings.DefaultPriority }
                    };
                    
                    jsonObj["WhatsApp"] = whatsappConfig;
                    
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    var updatedJson = JsonSerializer.Serialize(jsonObj, options);
                    await System.IO.File.WriteAllTextAsync(appSettingsPath, updatedJson);
                }

                return Json(new { 
                    success = true, 
                    message = "WhatsApp settings saved successfully. Refresh the page to see changes.",
                    webhookUrl = settings.WebhookUrl
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveEmailSettings([FromBody] EmailSettings settings)
        {
            try
            {
                if (string.IsNullOrEmpty(settings.EmailAddress) && settings.IsEnabled)
                {
                    return Json(new { success = false, message = "Email address is required when Email is enabled" });
                }

                // Save to appsettings.json
                var appSettingsPath = Path.Combine(_environment.ContentRootPath, "appsettings.json");
                var json = await System.IO.File.ReadAllTextAsync(appSettingsPath);
                var jsonObj = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                
                if (jsonObj != null)
                {
                    var emailConfig = new Dictionary<string, object>
                    {
                        { "IsEnabled", settings.IsEnabled },
                        { "Provider", settings.Provider.ToString() },
                        { "ImapServer", settings.ImapServer },
                        { "ImapPort", settings.ImapPort },
                        { "SmtpServer", settings.SmtpServer },
                        { "SmtpPort", settings.SmtpPort },
                        { "EmailAddress", settings.EmailAddress },
                        { "Password", settings.Password },
                        { "UseSsl", settings.UseSsl },
                        { "AutoCreateTickets", settings.AutoCreateTickets },
                        { "DefaultDepartmentId", settings.DefaultDepartmentId },
                        { "DefaultPriority", settings.DefaultPriority },
                        { "CheckIntervalMinutes", settings.CheckIntervalMinutes }
                    };
                    
                    jsonObj["Email"] = emailConfig;
                    
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    var updatedJson = JsonSerializer.Serialize(jsonObj, options);
                    await System.IO.File.WriteAllTextAsync(appSettingsPath, updatedJson);
                }

                return Json(new { 
                    success = true, 
                    message = "Email settings saved successfully. Refresh the page to see changes."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> TestWhatsAppConnection()
        {
            try
            {
                Console.WriteLine("=== TestWhatsAppConnection Called ===");
                
                // Read and log raw body
                Request.EnableBuffering();
                using var reader = new StreamReader(Request.Body, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                Request.Body.Position = 0;
                
                Console.WriteLine($"Raw Request Body: {body}");
                Console.WriteLine($"Content-Type: {Request.ContentType}");
                
                // Manually deserialize
                WhatsAppSettings? settings = null;
                if (!string.IsNullOrEmpty(body))
                {
                    settings = JsonSerializer.Deserialize<WhatsAppSettings>(body, new JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    });
                }
                
                Console.WriteLine($"Settings null: {settings == null}");
                
                if (settings == null)
                {
                    Console.WriteLine("ERROR: Settings object is null");
                    return Json(new TestConnectionViewModel
                    {
                        IntegrationType = "WhatsApp",
                        IsSuccessful = false,
                        Message = "Invalid settings provided - check console logs"
                    });
                }

                Console.WriteLine($"ApiUrl: {settings.ApiUrl}");
                Console.WriteLine($"AccessToken: {(string.IsNullOrEmpty(settings.AccessToken) ? "EMPTY" : "SET")}");
                Console.WriteLine($"PhoneNumberId: {settings.PhoneNumberId}");
                Console.WriteLine($"WebhookUrl: {settings.WebhookUrl}");

                var result = new TestConnectionViewModel
                {
                    IntegrationType = "WhatsApp",
                    IsSuccessful = false,
                    Message = "Test connection feature coming soon"
                };

                // Validate required fields
                if (string.IsNullOrWhiteSpace(settings.AccessToken))
                {
                    result.Message = "Access Token is required";
                    return Json(result);
                }

                if (string.IsNullOrWhiteSpace(settings.PhoneNumberId))
                {
                    result.Message = "Phone Number ID is required";
                    return Json(result);
                }

                if (string.IsNullOrWhiteSpace(settings.ApiUrl))
                {
                    result.Message = "API URL is required";
                    return Json(result);
                }

                // Test real WhatsApp connection by verifying access token
                try
                {
                    using var httpClient = new HttpClient();
                    var url = $"{settings.ApiUrl.TrimEnd('/')}/{settings.PhoneNumberId}";
                    httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {settings.AccessToken}");
                    
                    var response = await httpClient.GetAsync(url);
                    var responseContent = await response.Content.ReadAsStringAsync();
                    
                    if (response.IsSuccessStatusCode)
                    {
                        result.IsSuccessful = true;
                        result.Message = "WhatsApp Business API connection successful!";
                        result.Details = new Dictionary<string, string>
                        {
                            { "API URL", settings.ApiUrl },
                            { "Phone Number ID", settings.PhoneNumberId },
                            { "Webhook", settings.WebhookUrl ?? "Not configured" },
                            { "Status", "Connected" }
                        };
                    }
                    else
                    {
                        result.Message = $"Failed to connect: {response.StatusCode} - {responseContent}";
                    }
                }
                catch (Exception ex)
                {
                    result.Message = $"Connection failed: {ex.Message}";
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new TestConnectionViewModel
                {
                    IntegrationType = "WhatsApp",
                    IsSuccessful = false,
                    Message = $"Connection test failed: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> TestEmailConnection()
        {
            try
            {
                Console.WriteLine("=== TestEmailConnection Called ===");
                
                // Read and log raw body
                Request.EnableBuffering();
                using var reader = new StreamReader(Request.Body, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                Request.Body.Position = 0;
                
                Console.WriteLine($"Raw Request Body: {body}");
                Console.WriteLine($"Content-Type: {Request.ContentType}");
                
                // Manually deserialize
                EmailSettings? settings = null;
                if (!string.IsNullOrEmpty(body))
                {
                    settings = JsonSerializer.Deserialize<EmailSettings>(body, new JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    });
                }
                
                Console.WriteLine($"Settings null: {settings == null}");
                
                if (settings == null)
                {
                    Console.WriteLine("ERROR: Settings object is null");
                    return Json(new TestConnectionViewModel
                    {
                        IntegrationType = "Email",
                        IsSuccessful = false,
                        Message = "Invalid settings provided - check console logs"
                    });
                }

                Console.WriteLine($"Provider: {settings.Provider}");
                Console.WriteLine($"EmailAddress: {settings.EmailAddress}");
                Console.WriteLine($"Password: {(string.IsNullOrEmpty(settings.Password) ? "EMPTY" : "SET")}");
                Console.WriteLine($"ImapServer: {settings.ImapServer}");
                Console.WriteLine($"ImapPort: {settings.ImapPort}");
                Console.WriteLine($"SmtpServer: {settings.SmtpServer}");
                Console.WriteLine($"SmtpPort: {settings.SmtpPort}");
                Console.WriteLine($"UseSsl: {settings.UseSsl}");

                var result = new TestConnectionViewModel
                {
                    IntegrationType = "Email",
                    IsSuccessful = false,
                    Message = "Test connection feature coming soon"
                };

                // Validate required fields
                if (string.IsNullOrWhiteSpace(settings.EmailAddress))
                {
                    result.Message = "Email address is required";
                    return Json(result);
                }

                if (string.IsNullOrWhiteSpace(settings.Password))
                {
                    result.Message = "Password is required";
                    return Json(result);
                }

                if (string.IsNullOrWhiteSpace(settings.ImapServer))
                {
                    result.Message = "IMAP server is required";
                    return Json(result);
                }

                if (string.IsNullOrWhiteSpace(settings.SmtpServer))
                {
                    result.Message = "SMTP server is required";
                    return Json(result);
                }

                // Test real IMAP connection
                try
                {
                    using var client = new ImapClient();
                    await client.ConnectAsync(settings.ImapServer, settings.ImapPort, settings.UseSsl);
                    await client.AuthenticateAsync(settings.EmailAddress, settings.Password);
                    
                    // Get inbox info
                    var inbox = client.Inbox;
                    await inbox.OpenAsync(FolderAccess.ReadOnly);
                    
                    result.IsSuccessful = true;
                    result.Message = "Email server connection successful!";
                    result.Details = new Dictionary<string, string>
                    {
                        { "IMAP Server", $"{settings.ImapServer}:{settings.ImapPort}" },
                        { "SMTP Server", $"{settings.SmtpServer}:{settings.SmtpPort}" },
                        { "Email", settings.EmailAddress },
                        { "SSL", settings.UseSsl ? "Enabled" : "Disabled" },
                        { "Inbox Messages", inbox.Count.ToString() },
                        { "Unread Messages", inbox.Unread.ToString() }
                    };
                    
                    await client.DisconnectAsync(true);
                }
                catch (Exception ex)
                {
                    result.Message = $"Connection failed: {ex.Message}";
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new TestConnectionViewModel
                {
                    IntegrationType = "Email",
                    IsSuccessful = false,
                    Message = $"Connection test failed: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> CheckUnreadEmailsToday([FromBody] EmailSettings settings)
        {
            try
            {
                Console.WriteLine("=== CheckUnreadEmailsToday Called ===");
                
                if (settings == null)
                {
                    return Json(new { success = false, message = "Invalid settings provided" });
                }

                if (string.IsNullOrWhiteSpace(settings.EmailAddress) || string.IsNullOrWhiteSpace(settings.Password))
                {
                    return Json(new { success = false, message = "Email address and password are required" });
                }

                var emails = new List<object>();
                
                using (var client = new ImapClient())
                {
                    // Connect to IMAP server
                    await client.ConnectAsync(settings.ImapServer, settings.ImapPort, settings.UseSsl);
                    
                    // Authenticate
                    await client.AuthenticateAsync(settings.EmailAddress, settings.Password);
                    
                    // Open INBOX
                    var inbox = client.Inbox;
                    await inbox.OpenAsync(FolderAccess.ReadOnly);
                    
                    // Search for unread emails from today
                    var today = DateTime.Today;
                    var query = SearchQuery.And(
                        SearchQuery.NotSeen,
                        SearchQuery.DeliveredAfter(today)
                    );
                    
                    var uids = await inbox.SearchAsync(query);
                    
                    Console.WriteLine($"Found {uids.Count} unread emails from today");
                    
                    // Get details of first 10 emails
                    var count = 0;
                    foreach (var uid in uids.Take(10))
                    {
                        var message = await inbox.GetMessageAsync(uid);
                        emails.Add(new
                        {
                            from = message.From.ToString(),
                            subject = message.Subject,
                            date = message.Date.ToString("yyyy-MM-dd HH:mm:ss")
                        });
                        count++;
                    }
                    
                    await client.DisconnectAsync(true);
                    
                    return Json(new
                    {
                        success = true,
                        count = uids.Count,
                        emails = emails,
                        message = $"Successfully checked inbox. Found {uids.Count} unread email(s) from today."
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking emails: {ex.Message}");
                return Json(new
                {
                    success = false,
                    message = $"Failed to check emails: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public IActionResult GenerateVerifyToken()
        {
            var token = Guid.NewGuid().ToString("N");
            return Json(new { token });
        }
    }
}
