using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Models;
using SkillSwap.ViewModels;

namespace SkillSwap.Controllers;

// Every action needs the Admin role
[Authorize(Roles = nameof(UserRole.Admin))]
public class AdminController : BaseController
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db) => _db = db;

    // GET /Admin
    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        return View(new AdminViewModel
        {
            Members = await _db.Users.CountAsync(u => u.Role == UserRole.Member),
            SkillsListed = await _db.UserSkills.CountAsync(us => us.Type == UserSkillType.Offer),
            SessionsToday = await _db.Sessions.CountAsync(s => s.ScheduledAt >= today && s.ScheduledAt < tomorrow),
            OpenReports = await CountOpenReportsAsync(),
            Users = await FindUsersAsync(null),
            Reports = await _db.Reports.AsNoTracking()
                .Include(r => r.Reporter).Include(r => r.ReportedUser)
                .OrderBy(r => r.Status).ThenByDescending(r => r.CreatedAt).ToListAsync()
        });
    }

    // GET /Admin/Users?q=sara   (JSON)
    public async Task<IActionResult> Users(string? q) => Json(await FindUsersAsync(q));

    // POST /Admin/ToggleUser/5   (JSON)
    [HttpPost]
    public async Task<IActionResult> ToggleUser(int id)
    {
        // Administrators are not in the list, so they cannot lock each other out
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id && u.Role == UserRole.Member);
        if (user == null) return JsonError("This member was not found.", StatusCodes.Status404NotFound);

        user.Status = user.Status == UserStatus.Active ? UserStatus.Suspended : UserStatus.Active;
        await _db.SaveChangesAsync();
        return Json(new { user.Id, Status = user.Status.ToString() });
    }

    // POST /Admin/ResolveReport/5   (JSON)
    [HttpPost]
    public async Task<IActionResult> ResolveReport(int id)
    {
        var report = await _db.Reports.FindAsync(id);
        if (report == null) return JsonError("This report was not found.", StatusCodes.Status404NotFound);

        report.Status = ReportStatus.Resolved;
        await _db.SaveChangesAsync();
        return Json(new { report.Id, Status = report.Status.ToString(), OpenReports = await CountOpenReportsAsync() });
    }

    private Task<int> CountOpenReportsAsync() => _db.Reports.CountAsync(r => r.Status == ReportStatus.Open);

    private async Task<List<AdminUserViewModel>> FindUsersAsync(string? q)
    {
        var text = (q ?? "").Trim().ToLower();
        var users = await _db.Users.AsNoTracking()
            .Where(u => u.Role == UserRole.Member &&
                (u.FullName.ToLower().Contains(text) || u.Email.Contains(text)))
            .OrderBy(u => u.FullName)
            .Select(u => new
            {
                u.Id, u.FullName, u.Email, u.CreatedAt, u.Status,
                Sessions = _db.Sessions.Count(s => s.Status == SessionStatus.Completed &&
                    (s.SwapRequest.SenderId == u.Id || s.SwapRequest.ReceiverId == u.Id))
            }).ToListAsync();

        return users.Select(u => new AdminUserViewModel
        {
            Id = u.Id,
            Name = u.FullName,
            Email = u.Email,
            Joined = DisplayText.ShortMonthYear(u.CreatedAt),
            Sessions = u.Sessions,
            Status = u.Status.ToString()
        }).ToList();
    }
}
