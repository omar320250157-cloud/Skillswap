using System.ComponentModel.DataAnnotations;
using SkillSwap.Models;

namespace SkillSwap.ViewModels;

// A session as one of the two partners sees it
public class SessionItemViewModel
{
    public int Id { get; set; }
    public User Partner { get; set; } = null!;
    public string Learns { get; set; } = "";
    public string Teaches { get; set; } = "";
    public DateTime ScheduledAt { get; set; }
    public SessionMode Mode { get; set; }
    public SessionStatus Status { get; set; }
    public bool RatedByMe { get; set; }

    public bool HasStarted => ScheduledAt <= DateTime.Now;
    public bool CanRate => Status == SessionStatus.Completed && !RatedByMe;
}

public class SessionsViewModel
{
    public List<SessionItemViewModel> Upcoming { get; set; } = new();
    public List<SessionItemViewModel> Past { get; set; } = new();

    // The session shown in the rating card, if one is waiting
    public SessionItemViewModel? ToRate { get; set; }
    public RatingFormViewModel Form { get; set; } = new();
}

public class RatingFormViewModel
{
    public int SessionId { get; set; }

    [Required(ErrorMessage = "Please choose a star rating.")]
    [Range(1, 5, ErrorMessage = "Please choose 1 to 5 stars.")]
    public int? Stars { get; set; }

    [StringLength(600, ErrorMessage = "The review can have up to 600 characters.")]
    public string? Review { get; set; }
}
