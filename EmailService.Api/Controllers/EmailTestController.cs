using EmailService.Application.Features.Emails.Dtos;
using EmailService.Application.Features.Emails.Services;
using EmailService.Domain.enums;
using Microsoft.AspNetCore.Mvc;

namespace EmailService.Api.Controllers;

[ApiController]
[Route("api/email-test")]
public class EmailTestController(
    IEmailService emailService) : ControllerBase
{
    [HttpGet("welcome")]
    public async Task<IActionResult> SendWelcome()
    {
        var request = new EmailRequest
        {
            To = "sara.aljawabreh0@gmail.com",
            Template = EmailTemplate.Welcome,
            Language = EmailLanguage.English,
            Data =
            {
                ["UserName"] = "Sara",
                ["ButtonUrl"] = "https://example.com"
            }
        };


        await emailService.SendAsync(request);

        return Ok("Email sent");
    }
}
