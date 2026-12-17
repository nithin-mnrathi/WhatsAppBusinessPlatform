/* 47
using Microsoft.AspNetCore.Mvc;
using WhatsAppBusinessPlatform.Data;
using WhatsAppBusinessPlatform.Models;

namespace WhatsAppBusinessPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FormSubmissionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FormSubmissionController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Submit(
            [FromBody] FormSubmission submission)
        {
            if (!submission.Consent)
            {
                return BadRequest(new
                {
                    message = "WhatsApp notification consent is required."
                });
            }

            submission.Id = 0;
            submission.CreatedAt = DateTime.UtcNow;

            _context.FormSubmissions.Add(submission);

            await _context.SaveChangesAsync();

            return StatusCode(201, new
            {
                message = "Form submitted successfully.",
                submissionId = submission.Id,
                createdAt = submission.CreatedAt
            });
        }
    }
}
 1 */


using Microsoft.AspNetCore.Mvc;
using WhatsAppBusinessPlatform.Data;
using WhatsAppBusinessPlatform.Models;
using WhatsAppBusinessPlatform.Services;

namespace WhatsAppBusinessPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FormSubmissionController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly WhatsAppService _whatsAppService;
        private readonly IConfiguration _configuration;

        public FormSubmissionController(
            AppDbContext context,
            WhatsAppService whatsAppService,
            IConfiguration configuration)
        {
            _context = context;
            _whatsAppService = whatsAppService;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> Submit(
            [FromBody] FormSubmission submission)
        {
            if (!submission.Consent)
            {
                return BadRequest(new
                {
                    message = "WhatsApp notification consent is required."
                });
            }

            submission.Id = 0;
            submission.CreatedAt = DateTime.UtcNow;

            _context.FormSubmissions.Add(submission);

            await _context.SaveChangesAsync();

            string businessStatus;
            string customerStatus;

            string language =
                _configuration["WhatsApp:TemplateLanguage"] ?? "en_US";

            // Business WhatsApp notification
            try
            {
                string businessRecipient =
                    _configuration["WhatsApp:BusinessRecipient"]
                    ?? throw new InvalidOperationException(
                        "Business recipient is missing.");

                string businessTemplate =
                    _configuration["WhatsApp:BusinessTemplateName"]
                    ?? "hello_world";

                await _whatsAppService.SendTemplateAsync(
                    businessRecipient,
                    businessTemplate,
                    language
                );

                businessStatus = "AcceptedByMeta";
            }
            catch (Exception ex)
            {
                businessStatus = "Failed";
                Console.WriteLine("Business WhatsApp error: " + ex.Message);
            }

            // Customer WhatsApp confirmation
            try
            {
                string customerTemplate =
                    _configuration["WhatsApp:CustomerTemplateName"]
                    ?? "hello_world";

                string customerRecipient =
                    new string(submission.PhoneNumber
                        .Where(char.IsDigit)
                        .ToArray());

                await _whatsAppService.SendTemplateAsync(
                    customerRecipient,
                    customerTemplate,
                    language
                );

                customerStatus = "AcceptedByMeta";
            }
            catch (Exception ex)
            {
                customerStatus = "Failed";
                Console.WriteLine("Customer WhatsApp error: " + ex.Message);
            }

            return StatusCode(201, new
            {
                message = "Form submitted successfully.",
                submissionId = submission.Id,
                businessNotification = businessStatus,
                customerNotification = customerStatus
            });
        }
    }
}
