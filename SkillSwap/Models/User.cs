using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillSwap.Models;

// A member or an administrator of the site
public class User
{
    public int Id { get; set; }

    [Required, StringLength(80, MinimumLength = 3)]
    public string FullName { get; set; } = "";

    // Always saved in lower case; unique in the database
    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = "";

    // PBKDF2 hash, never the real password
    [Required, StringLength(200)]
    public string PasswordHash { get; set; } = "";

    [Required, StringLength(40)]
    public string City { get; set; } = "";

    // Short line under the name, for example "Graphic designer"
    [StringLength(80)]
    public string? Headline { get; set; }

    [StringLength(600)]
    public string? Bio { get; set; }

    [StringLength(80)]
    public string? Languages { get; set; }

    // Value of the data-color attribute used by style.css
    [Required, StringLength(10)]
    public string AvatarColor { get; set; } = "blue";

    public UserRole Role { get; set; } = UserRole.Member;

    public UserStatus Status { get; set; } = UserStatus.Active;

    public DateTime CreatedAt { get; set; }

    // Relationships
    public List<UserSkill> UserSkills { get; set; } = new();
    public List<SwapRequest> SentRequests { get; set; } = new();
    public List<SwapRequest> ReceivedRequests { get; set; } = new();
    public List<Message> SentMessages { get; set; } = new();
    public List<Message> ReceivedMessages { get; set; } = new();
    public List<Rating> RatingsGiven { get; set; } = new();
    public List<Rating> RatingsReceived { get; set; } = new();
    public List<Report> ReportsFiled { get; set; } = new();
    public List<Report> ReportsReceived { get; set; } = new();

    [NotMapped]
    public string FirstName => FullName.Split(' ')[0];
}
