using System.ComponentModel.DataAnnotations;

namespace SkillSwap.ViewModels;

// The same patterns are used by the client-side checks in main.js
public static class Patterns
{
    public const string Email = @"^[^\s@]+@[^\s@]+\.[^\s@]+$";
    public const string FullName = @"^\p{L}[\p{L} .'\-]*$";
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Your name must be 3 to 80 characters.")]
    [RegularExpression(Patterns.FullName, ErrorMessage = "Your name can only contain letters, spaces and . ' -")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(120, ErrorMessage = "The email address is too long.")]
    [RegularExpression(Patterns.Email, ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Password must be at least 8 characters.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Please repeat the password.")]
    [Compare(nameof(Password), ErrorMessage = "The two passwords do not match.")]
    public string Confirm { get; set; } = "";

    [Required(ErrorMessage = "Please choose your city.")]
    public string City { get; set; } = "";

    [Range(typeof(bool), "true", "true", ErrorMessage = "Please accept the community guidelines.")]
    public bool Terms { get; set; }

    public string? ReturnUrl { get; set; }
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Please enter a valid email address.")]
    [RegularExpression(Patterns.Email, ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Password must be at least 8 characters.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
    public string Password { get; set; } = "";

    public bool Remember { get; set; }

    public string? ReturnUrl { get; set; }
}
