using System.ComponentModel.DataAnnotations;
using EmailSenderService.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmailSenderService.Controllers;

[ApiController]
[Route("[controller]")]
public class EmailController(EmailFactory emailFactory) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok("API works!");

    [HttpPost]
    public ActionResult<Email> Post([FromBody] Email email)
    {
        var validator = new EmailAddressAttribute();
        foreach (var address in email.To.Concat(email.Copy).Concat(email.BlindCopy))
        {
            if (string.IsNullOrWhiteSpace(address) || !validator.IsValid(address))
                ModelState.AddModelError("recipients", "Every recipient must be a valid email address.");
        }

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        return Ok(emailFactory.ProcessEmail(email));
    }
}
