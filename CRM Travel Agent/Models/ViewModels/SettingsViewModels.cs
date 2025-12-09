using System.ComponentModel.DataAnnotations;

namespace CRM_Travel_Agent.Models.ViewModels
{
    public class IntegrationSettingsViewModel
    {
        public WhatsAppSettings WhatsApp { get; set; } = new();
        public EmailSettings Email { get; set; } = new();
        public string WebhookBaseUrl { get; set; } = string.Empty;
        public bool IsConfigured { get; set; }
    }

    public class WhatsAppSettings
    {
        [Display(Name = "Enable WhatsApp Integration")]
        public bool IsEnabled { get; set; }

        [Display(Name = "WhatsApp Business API URL")]
        public string ApiUrl { get; set; } = string.Empty;

        [Display(Name = "Access Token")]
        public string AccessToken { get; set; } = string.Empty;

        [Display(Name = "Phone Number ID")]
        public string PhoneNumberId { get; set; } = string.Empty;

        [Display(Name = "Verify Token")]
        public string VerifyToken { get; set; } = string.Empty;

        [Display(Name = "Webhook URL")]
        public string WebhookUrl { get; set; } = string.Empty;

        [Display(Name = "Auto-Create Tickets")]
        public bool AutoCreateTickets { get; set; } = true;

        [Display(Name = "Default Department")]
        public int? DefaultDepartmentId { get; set; }

        [Display(Name = "Default Priority")]
        public int DefaultPriority { get; set; } = 2;

        public DateTime? LastSyncedAt { get; set; }
        public string ConnectionStatus { get; set; } = "Not Connected";
    }

    public class EmailSettings
    {
        [Display(Name = "Enable Email Integration")]
        public bool IsEnabled { get; set; }

        [Display(Name = "Email Provider")]
        public EmailProvider Provider { get; set; } = EmailProvider.Gmail;

        [Display(Name = "IMAP Server")]
        public string ImapServer { get; set; } = string.Empty;

        [Display(Name = "IMAP Port")]
        public int ImapPort { get; set; } = 993;

        [Display(Name = "SMTP Server")]
        public string SmtpServer { get; set; } = string.Empty;

        [Display(Name = "SMTP Port")]
        public int SmtpPort { get; set; } = 587;

        [Display(Name = "Email Address")]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Use SSL")]
        public bool UseSsl { get; set; } = true;

        [Display(Name = "Auto-Create Tickets")]
        public bool AutoCreateTickets { get; set; } = true;

        [Display(Name = "Default Department")]
        public int? DefaultDepartmentId { get; set; }

        [Display(Name = "Default Priority")]
        public int DefaultPriority { get; set; } = 2;

        [Display(Name = "Check Interval (minutes)")]
        public int CheckIntervalMinutes { get; set; } = 5;

        public DateTime? LastCheckedAt { get; set; }
        public string ConnectionStatus { get; set; } = "Not Connected";
    }

    public enum EmailProvider
    {
        Gmail,
        Outlook,
        Yahoo,
        Custom
    }

    public class TestConnectionViewModel
    {
        public string IntegrationType { get; set; } = string.Empty;
        public bool IsSuccessful { get; set; }
        public string Message { get; set; } = string.Empty;
        public Dictionary<string, string> Details { get; set; } = new();
    }
}
