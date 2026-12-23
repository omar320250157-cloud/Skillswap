using System.ComponentModel.DataAnnotations;

namespace SkillSwap.Models;

// A complaint about a user, handled by an administrator
public class Report
{
    public int Id { get; set; }

    public int ReporterId { get; set; }
    public User Reporter { get; set; } = null!;

    public int ReportedUserId { get; set; }
    public User ReportedUser { get; set; } = null!;

    [Required, StringLength(40)]
    public string Reason { get; set; } = "";

    [Required, StringLength(500)]
    public string Details { get; set; } = "";

    public ReportStatus Status { get; set; } = ReportStatus.Open;

    public DateTime CreatedAt { get; set; }
}
