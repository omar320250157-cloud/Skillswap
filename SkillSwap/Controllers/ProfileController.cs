using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Models;
using SkillSwap.ViewModels;

namespace SkillSwap.Controllers;

public class ProfileController : BaseController
{
    private readonly AppDbContext _db;

    public ProfileController(AppDbContext db) => _db = db;

    // GET /Profile (my own) or /Profile/Index/3
    public async Task<IActionResult> Index(int? id)
    {
        if (id == null && CurrentUserId == 0) return Challenge();

        var page = await BuildPageAsync(id ?? CurrentUserId);
        return page == null ? NotFound() : View(page);
    }

    // POST /Profile/Edit
    [Authorize, HttpPost]
    public async Task<IActionResult> Edit([Bind(Prefix = "EditForm")] EditProfileViewModel form)
    {
        if (!string.IsNullOrEmpty(form.City) && !Cities.All.Contains(form.City))
            ModelState.AddModelError("EditForm.City", "Please choose a city from the list.");

        if (!ModelState.IsValid)
        {
            var page = await BuildPageAsync(CurrentUserId);
            page!.EditForm = form;
            return View("Index", page);
        }

        var user = await _db.Users.FirstAsync(u => u.Id == CurrentUserId);
        user.FullName = form.FullName.Trim();
        user.City = form.City;
        user.Headline = form.Headline?.Trim();
        user.Languages = form.Languages?.Trim();
        user.Bio = form.Bio?.Trim();
        await _db.SaveChangesAsync();

        ShowSuccess("Your profile was saved.");
        return RedirectToAction("Index");
    }

    // POST /Profile/Report
    [Authorize, HttpPost]
    public async Task<IActionResult> Report([Bind(Prefix = "ReportForm")] ReportFormViewModel form)
    {
        var page = await BuildPageAsync(form.UserId);
        if (page == null || page.IsMine) return NotFound();

        if (!string.IsNullOrEmpty(form.Reason) && !ReportFormViewModel.Reasons.Contains(form.Reason))
            ModelState.AddModelError("ReportForm.Reason", "Choose a reason from the list.");

        if (!ModelState.IsValid)
        {
            page.ReportForm = form;
            return View("Index", page);
        }

        _db.Reports.Add(new Report
        {
            ReporterId = CurrentUserId,
            ReportedUserId = form.UserId,
            Reason = form.Reason,
            Details = form.Details.Trim(),
            CreatedAt = DateTime.Now
        });
        await _db.SaveChangesAsync();

        ShowSuccess("Thank you. An administrator will review your report.");
        return RedirectToAction("Index", new { id = form.UserId });
    }

    private async Task<ProfileViewModel?> BuildPageAsync(int id)
    {
        var user = await _db.Users.AsNoTracking()
            .Include(u => u.UserSkills).ThenInclude(us => us.Skill)
            .FirstOrDefaultAsync(u => u.Id == id && u.Status == UserStatus.Active);
        if (user == null) return null;

        var ratings = await _db.Ratings.AsNoTracking()
            .Include(r => r.Rater)
            .Include(r => r.Session).ThenInclude(s => s.SwapRequest).ThenInclude(q => q.SkillWanted)
            .Include(r => r.Session).ThenInclude(s => s.SwapRequest).ThenInclude(q => q.SkillOffered)
            .Where(r => r.RatedUserId == id)
            .OrderByDescending(r => r.CreatedAt).ToListAsync();

        var page = new ProfileViewModel
        {
            User = user,
            IsMine = id == CurrentUserId,
            IsLoggedIn = CurrentUserId != 0,
            AverageRating = ratings.Count > 0 ? ratings.Average(r => r.Stars) : 0,
            CompletedSessions = await _db.CompletedSessionsAsync(id),
            Teaches = user.UserSkills.Where(us => us.Type == UserSkillType.Offer).ToList(),
            Wants = user.UserSkills.Where(us => us.Type == UserSkillType.Want).ToList(),
            Reviews = ratings.Select(r =>
            {
                // What this user taught, and what the reviewer taught
                var request = r.Session.SwapRequest;
                var userIsReceiver = request.ReceiverId == id;
                var taught = userIsReceiver ? request.SkillWanted.Name : request.SkillOffered.Name;
                var received = userIsReceiver ? request.SkillOffered.Name : request.SkillWanted.Name;
                return new ReviewViewModel
                {
                    Rater = r.Rater,
                    Stars = r.Stars,
                    Text = r.Review,
                    Swap = $"Swapped {taught} for {received}",
                    CreatedAt = r.CreatedAt
                };
            }).ToList(),
            EditForm = new EditProfileViewModel
            {
                FullName = user.FullName,
                City = user.City,
                Headline = user.Headline,
                Languages = user.Languages,
                Bio = user.Bio
            },
            ReportForm = new ReportFormViewModel { UserId = id }
        };
        foreach (var rating in ratings) page.StarCounts[rating.Stars]++;
        return page;
    }
}
