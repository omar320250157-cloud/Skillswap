using SkillSwap.Models;

namespace SkillSwap.ViewModels;

public class HomeViewModel
{
    public List<SkillCardViewModel> PopularSkills { get; set; } = new();
    public int Members { get; set; }
    public int SkillsListed { get; set; }
    public int SessionsHeld { get; set; }
    public double AverageRating { get; set; }
}

public class DashboardViewModel
{
    public string FirstName { get; set; } = "";
    public int SkillsOffered { get; set; }
    public int NewRequests { get; set; }
    public int UpcomingSessions { get; set; }
    public string RatingText { get; set; } = "";
    public SessionItemViewModel? NextSession { get; set; }
    public List<PartnerViewModel> Partners { get; set; } = new();
}

// A suggested partner with the calculated match
public class PartnerViewModel
{
    public User User { get; set; } = null!;
    public int Match { get; set; }
    public string Teaches { get; set; } = "";
    public string WantsToLearn { get; set; } = "";
    public int UserSkillId { get; set; }
}
