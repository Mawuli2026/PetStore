using System.ComponentModel.DataAnnotations;

namespace PetStore.Models;

public class PetInterestApplication
{
    public string? PetId { get; set; }

    [Required(ErrorMessage = "Please enter the pet's name.")]
    public string PetName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please choose whether you'd like to adopt, foster, or sponsor.")]
    public string InterestType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your first name.")]
    [MinLength(2, ErrorMessage = "Your first name must be at least 2 characters.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your last name.")]
    [MinLength(2, ErrorMessage = "Your last name must be at least 2 characters.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your country.")]
    [MinLength(2, ErrorMessage = "Please enter a valid country.")]
    public string Country { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a country code.")]
    public string CountryCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your phone number.")]
    [RegularExpression(@"^[0-9\s\-()]{6,20}$", ErrorMessage = "Please enter a valid phone number.")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Please tell us why you're interested.")]
    [MinLength(10, ErrorMessage = "Please share at least a short note.")]
    [MaxLength(500, ErrorMessage = "Please keep your message under 500 characters.")]
    public string Message { get; set; } = string.Empty;
}
