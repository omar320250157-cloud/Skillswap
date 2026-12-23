using System.ComponentModel.DataAnnotations;
using SkillSwap.Models;

namespace SkillSwap.ViewModels;

// Values of the filter form, read from the query string
public class SkillFilter
{
    public string? Q { get; set; }
    public string? Category { get; set; }
    public string? Level { get; set; }
    public string? Mode { get; set; }
    public double Rating { get; set; }
}

// One card on the Home and Browse pages; also sent as JSON
public class SkillCardViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Teacher { get; set; } = "";
    public string City { get; set; } = "";
    public string Color { get; set; } = "";
    public string Summary { get; set; } = "";
    public SkillLevel LevelValue { get; set; }
    public SessionMode ModeValue { get; set; }
    public List<string> WantedSkills { get; set; } = new();
    public double Rating { get; set; }
    public int ReviewCount { get; set; }

    // Ready-made text, so Razor and JavaScript show the same thing
    public string Initials => DisplayText.Initials(Teacher);
    public string Level => LevelValue.ToString();
    public string Mode => DisplayText.For(ModeValue);
    public string Wants => WantedSkills.Count > 0 ? string.Join(", ", WantedSkills.Take(2)) : "Open to offers";
    public string Stars => DisplayText.Stars(Rating);
    public string RatingText => ReviewCount > 0 ? DisplayText.Number(Rating) : "New";
}

public class BrowseViewModel
{
    public SkillFilter Filter { get; set; } = new();
    public List<SkillCardViewModel> Skills { get; set; } = new();
}

public class SkillDetailsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public SkillCategory Category { get; set; }
    public SkillLevel Level { get; set; }
    public SessionMode Mode { get; set; }
    public string Description { get; set; } = "";
    public List<string> Lessons { get; set; } = new();
    public List<string> AvailableTimes { get; set; } = new();

    public User Teacher { get; set; } = null!;
    public List<string> TeacherWants { get; set; } = new();
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public int CompletedSessions { get; set; }
    public bool IsMine { get; set; }
}

public class MySkillsViewModel
{
    public List<UserSkill> Offered { get; set; } = new();
    public List<UserSkill> Wanted { get; set; } = new();
}

// Form "Add a skill"
public class AddSkillViewModel
{
    [Required(ErrorMessage = "Please type the name of the skill.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "The skill name must be 2 to 60 characters.")]
    [RegularExpression(@"^[\p{L}\p{N}][\p{L}\p{N} .+#&'/\-]*$",
        ErrorMessage = "Use only letters, numbers, spaces and . + # & ' / - in the skill name.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Choose if you want to teach or learn this skill.")]
    public UserSkillType? Type { get; set; }

    [Required(ErrorMessage = "Choose your level.")]
    public SkillLevel? Level { get; set; }

    [Required(ErrorMessage = "Choose a category.")]
    public SkillCategory? Category { get; set; }

    [Required(ErrorMessage = "Choose a session type.")]
    public SessionMode? Mode { get; set; }

    [StringLength(160, ErrorMessage = "The short summary can have up to 160 characters.")]
    public string? Summary { get; set; }

    [StringLength(1000, ErrorMessage = "The description can have up to 1000 characters.")]
    public string? Description { get; set; }

    [StringLength(600, ErrorMessage = "The lessons can have up to 600 characters.")]
    public string? Lessons { get; set; }

    [StringLength(300, ErrorMessage = "The available times can have up to 300 characters.")]
    public string? AvailableTimes { get; set; }
}
