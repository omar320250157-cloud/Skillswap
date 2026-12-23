using System.ComponentModel.DataAnnotations;

namespace SkillSwap.Models;

// One entry of the shared skill catalogue
public class Skill
{
    public int Id { get; set; }

    [Required, StringLength(60, MinimumLength = 2)]
    public string Name { get; set; } = "";

    public SkillCategory Category { get; set; }

    public List<UserSkill> UserSkills { get; set; } = new();
}
