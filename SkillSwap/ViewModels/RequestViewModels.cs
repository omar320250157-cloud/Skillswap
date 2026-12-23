using System.ComponentModel.DataAnnotations;
using SkillSwap.Models;

namespace SkillSwap.ViewModels;

public class RequestsViewModel
{
    public List<SwapRequest> Incoming { get; set; } = new();
    public List<SwapRequest> Outgoing { get; set; } = new();
}

// Form "Request a swap"
public class SwapFormViewModel
{
    // The offered skill (UserSkill) the member wants to learn
    public int UserSkillId { get; set; }

    [Required(ErrorMessage = "Choose a skill you will teach in return.")]
    public int? SkillOfferedId { get; set; }

    [Required(ErrorMessage = "Choose a session type.")]
    public SessionMode? Mode { get; set; }

    [Required(ErrorMessage = "Pick a proposed date.")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "Pick a proposed time.")]
    public TimeOnly? Time { get; set; }

    [StringLength(500, ErrorMessage = "The message can have up to 500 characters.")]
    public string? Note { get; set; }

    // Filled by the controller to draw the page, never read from the form
    public string SkillName { get; set; } = "";
    public string TeacherName { get; set; } = "";
    public string TeacherFirstName { get; set; } = "";
    public SessionMode TeacherMode { get; set; }
    public List<UserSkill> MySkills { get; set; } = new();
}
