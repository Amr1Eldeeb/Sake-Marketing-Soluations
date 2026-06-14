using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sake_Marketing_Soluations.Models;
using Sake_Marketing_Soluations.Services;

namespace Sake_Marketing_Soluations.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultationController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _env;

        // Define the admin email address here
        private const string AdminEmail = "Shadyagag@gmail.com";

        public ConsultationController(IEmailService emailService, IWebHostEnvironment env)
        {
            _emailService = emailService;
            _env = env;
        }

        [HttpPost("request")]
        public async Task<IActionResult> RequestConsultation([FromBody] ConsultationRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var templatePath = Path.Combine(_env.ContentRootPath, "TemplateEmails", "ConsultationEmail.html");

                if (!System.IO.File.Exists(templatePath))
                    return StatusCode(500, new { message = "Internal Server Error: Email template not found." });

                var emailBody = await System.IO.File.ReadAllTextAsync(templatePath);

                emailBody = emailBody.Replace("{{Name}}", dto.Name)
                                     .Replace("{{PhoneNumber}}", dto.PhoneNumber)
                                     .Replace("{{Email}}", dto.Email)
                                     .Replace("{{CompanyName}}", dto.CompanyName ?? "N/A")
                                     .Replace("{{EstimatedBudget}}", dto.EstimatedBudget ?? "N/A")
                                     .Replace("{{Message}}", dto.Message);

                string subject = $"New Consultation Request from {dto.Name}";
                await _emailService.SendEmailAsync(AdminEmail, subject, emailBody);

                return Ok(new { message = "Your consultation request has been sent successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request. Please try again later." });
            }
        }
    }
}