using System.ComponentModel.DataAnnotations;

namespace RomanPortfolio.Models;

public class ContactMessage
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 80 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please add a subject.")]
    [StringLength(120, ErrorMessage = "Subject can be at most 120 characters.")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please write a message.")]
    [StringLength(2000, MinimumLength = 5, ErrorMessage = "Message must be between 5 and 2000 characters.")]
    [DataType(DataType.MultilineText)]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }
}
