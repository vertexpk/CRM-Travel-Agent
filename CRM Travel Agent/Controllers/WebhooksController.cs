using Microsoft.AspNetCore.Mvc;
using CRM_Travel_Agent.Services;

namespace CRM_Travel_Agent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebhooksController : ControllerBase
    {
        private readonly IWhatsAppService _whatsAppService;
        private readonly IEmailService _emailService;

        public WebhooksController(
            IWhatsAppService whatsAppService,
            IEmailService emailService)
        {
            _whatsAppService = whatsAppService;
            _emailService = emailService;
        }

        [HttpPost("whatsapp")]
        public async Task<IActionResult> WhatsApp([FromBody] object webhookData)
        {
            try
            {
                await _whatsAppService.ProcessWebhookAsync(webhookData);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("email")]
        public async Task<IActionResult> Email([FromBody] EmailWebhook emailData)
        {
            try
            {
                await _emailService.ProcessIncomingEmailAsync(
                    emailData.From, 
                    emailData.Subject, 
                    emailData.Body);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }

    public class EmailWebhook
    {
        public string From { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}
