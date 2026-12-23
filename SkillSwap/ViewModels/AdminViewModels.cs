using SkillSwap.Models;

namespace SkillSwap.ViewModels;

public class AdminViewModel
{
    public int Members { get; set; }
    public int SkillsListed { get; set; }
    public int SessionsToday { get; set; }
    public int OpenReports { get; set; }
    public List<AdminUserViewModel> Users { get; set; } = new();
    public List<Report> Reports { get; set; } = new();
}

// One row of the users table; also sent as JSON
public class AdminUserViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Joined { get; set; } = "";
    public int Sessions { get; set; }
    public string Status { get; set; } = "";
}
