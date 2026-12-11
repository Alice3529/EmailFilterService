using System.ComponentModel.DataAnnotations;

namespace EmailSenderService.Models;

public class Email
{
    [Required, EmailAddress]
    public string From { get; set; } = "";

    [Required, MinLength(1)]
    public HashSet<string> To { get; set; } = new();

    [Required]
    public HashSet<string> Copy { get; set; } = new();

    [Required]
    public HashSet<string> BlindCopy { get; set; } = new();

    [Required]
    public string Title { get; set; } = "";

    [Required]
    public string Body { get; set; } = "";
}
