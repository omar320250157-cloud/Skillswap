using System.ComponentModel.DataAnnotations;

namespace SkillSwap.Models;

// Links a user to a skill they offer (teach) or want (learn)
public class UserSkill
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;

    public UserSkillType Type { get; set; }

    public SkillLevel Level { get; set; }

    // The fields below are only used by offered skills
    public SessionMode Mode { get; set; } = SessionMode.Both;

    // One line shown on the skill card
    [StringLength(160)]
    public string? Summary { get; set; }

    // Longer text shown on the details page
    [StringLength(1000)]
    public string? Description { get; set; }

    // One lesson per line
    [StringLength(600)]
    public string? Lessons { get; set; }

    // One time slot per line
    [StringLength(300)]
    public string? AvailableTimes { get; set; }
}
