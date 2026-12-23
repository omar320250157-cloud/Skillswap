using System.ComponentModel.DataAnnotations;
using SkillSwap.Models;

namespace SkillSwap.ViewModels;

public class ProfileViewModel
{
    public User User { get; set; } = null!;
    public bool IsMine { get; set; }
    public bool IsLoggedIn { get; set; }
    public double AverageRating { get; set; }
    public int CompletedSessions { get; set; }
    public List<UserSkill> Teaches { get; set; } = new();
    public List<UserSkill> Wants { get; set; } = new();
    public List<ReviewViewModel> Reviews { get; set; } = new();

    // Number of ratings per star: index 1 to 5
    public int[] StarCounts { get; set; } = new int[6];

    public int Percent(int stars) =>
        Reviews.Count == 0 ? 0 : (int)Math.Round(100.0 * StarCounts[stars] / Reviews.Count);

    public EditProfileViewModel EditForm { get; set; } = new();
    public ReportFormViewModel ReportForm { get; set; } = new();
}

public class ReviewViewModel
{
    public User Rater { get; set; } = null!;
    public int Stars { get; set; }
    public string? Text { get; set; }
    public string Swap { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class EditProfileViewModel
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Your name must be 3 to 80 characters.")]
    [RegularExpression(Patterns.FullName, ErrorMessage = "Your name can only contain letters, spaces and . ' -")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please choose your city.")]
    public string City { get; set; } = "";

    [StringLength(80, ErrorMessage = "The headline can have up to 80 characters.")]
    public string? Headline { get; set; }

    [StringLength(80, ErrorMessage = "The languages can have up to 80 characters.")]
    public string? Languages { get; set; }

    [StringLength(600, ErrorMessage = "The bio can have up to 600 characters.")]
    public string? Bio { get; set; }
}

public class ReportFormViewModel
{
    public static readonly string[] Reasons =
    {
        "No-show", "Spam messages", "Fake profile", "Rude behaviour", "Other"
    };

    public int UserId { get; set; }

    [Required(ErrorMessage = "Choose a reason for the report.")]
    public string Reason { get; set; } = "";

    [Required(ErrorMessage = "Please describe what happened.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "The description must be 10 to 500 characters.")]
    public string Details { get; set; } = "";
}
