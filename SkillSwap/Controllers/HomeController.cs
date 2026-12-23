using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Models;
using SkillSwap.ViewModels;

namespace SkillSwap.Controllers;

public class HomeController : BaseController
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db) => _db = db;

    // GET /
    public async Task<IActionResult> Index()
    {
        var skills = await _db.SearchSkillsAsync(new SkillFilter());

        var model = new HomeViewModel
        {
            // The best card of three different teachers
            PopularSkills = skills.DistinctBy(s => s.Teacher).Take(3).ToList(),
            Members = await _db.Users.CountAsync(u => u.Role == UserRole.Member && u.Status == UserStatus.Active),
            SkillsListed = skills.Count,
            SessionsHeld = await _db.Sessions.CountAsync(s => s.Status == SessionStatus.Completed),
            AverageRating = await _db.Ratings.AverageAsync(r => (double?)r.Stars) ?? 0
        };
        return View(model);
    }

    // GET /Home/Dashboard
    [Authorize]
    public async Task<IActionResult> Dashboard()
    {
        var me = await _db.Users.AsNoTracking()
            .Include(u => u.UserSkills)
            .Include(u => u.RatingsReceived)
            .FirstAsync(u => u.Id == CurrentUserId);

        var upcoming = (await _db.SessionsOfAsync(me.Id))
            .Where(s => s.Status == SessionStatus.Scheduled && !s.HasStarted)
            .OrderBy(s => s.ScheduledAt).ToList();

        var model = new DashboardViewModel
        {
            FirstName = me.FirstName,
            SkillsOffered = me.UserSkills.Count(us => us.Type == UserSkillType.Offer),
            NewRequests = await _db.SwapRequests.CountAsync(r =>
                r.ReceiverId == me.Id && r.Status == RequestStatus.Pending),
            UpcomingSessions = upcoming.Count,
            RatingText = me.RatingsReceived.Count > 0
                ? DisplayText.Number(me.RatingsReceived.Average(r => r.Stars))
                : "New",
            NextSession = upcoming.FirstOrDefault(),
            Partners = await SuggestPartnersAsync(me)
        };
        return View(model);
    }

    // GET or POST /Home/Error, also used for 404 and other status codes
    [IgnoreAntiforgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Error(int? code)
    {
        ViewData["Code"] = code;
        return View();
    }

    // Matching: 50 points if they teach what I want, 30 if they want what
    // I teach, 10 for the same city and up to 10 for their rating
    private async Task<List<PartnerViewModel>> SuggestPartnersAsync(User me)
    {
        var iWant = me.UserSkills.Where(s => s.Type == UserSkillType.Want).Select(s => s.SkillId).ToList();
        var iOffer = me.UserSkills.Where(s => s.Type == UserSkillType.Offer).Select(s => s.SkillId).ToList();

        var candidates = await _db.Users.AsNoTracking()
            .Include(u => u.UserSkills).ThenInclude(us => us.Skill)
            .Include(u => u.RatingsReceived)
            .Where(u => u.Id != me.Id && u.Status == UserStatus.Active &&
                u.UserSkills.Any(us => us.Type == UserSkillType.Offer && iWant.Contains(us.SkillId)))
            .AsSplitQuery()
            .ToListAsync();

        return candidates.Select(user =>
        {
            var teaches = user.UserSkills.First(s => s.Type == UserSkillType.Offer && iWant.Contains(s.SkillId));
            var wants = user.UserSkills.Where(s => s.Type == UserSkillType.Want).ToList();
            var learns = wants.FirstOrDefault(s => iOffer.Contains(s.SkillId));

            var match = 50.0;
            if (learns != null) match += 30;
            if (user.City == me.City) match += 10;
            if (user.RatingsReceived.Count > 0) match += user.RatingsReceived.Average(r => r.Stars) * 2;

            return new PartnerViewModel
            {
                User = user,
                Match = (int)Math.Round(match),
                Teaches = teaches.Skill.Name,
                WantsToLearn = (learns ?? wants.FirstOrDefault())?.Skill.Name ?? "something new",
                UserSkillId = teaches.Id
            };
        }).OrderByDescending(p => p.Match).Take(3).ToList();
    }
}
