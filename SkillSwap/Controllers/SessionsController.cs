using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Models;
using SkillSwap.ViewModels;

namespace SkillSwap.Controllers;

[Authorize]
public class SessionsController : BaseController
{
    private readonly AppDbContext _db;

    public SessionsController(AppDbContext db) => _db = db;

    // GET /Sessions?rate=5   (rate = the session to show in the rating card)
    public async Task<IActionResult> Index(int? rate) => View(await BuildPageAsync(rate));

    // POST /Sessions/Close/5?status=Completed or NoShow
    [HttpPost]
    public async Task<IActionResult> Close(int id, SessionStatus status)
    {
        var session = await FindMySessionAsync(id);
        if (session == null) return NotFound();

        // Only a session that has started can be closed, and only once
        if (session.Status == SessionStatus.Scheduled && session.ScheduledAt <= DateTime.Now
            && status != SessionStatus.Scheduled)
        {
            session.Status = status;
            await _db.SaveChangesAsync();
            ShowSuccess(status == SessionStatus.Completed
                ? "Session completed. You can rate your partner now."
                : "The session was marked as a no-show.");
        }
        return RedirectToAction("Index", new { rate = id });
    }

    // POST /Sessions/Rate
    [HttpPost]
    public async Task<IActionResult> Rate(RatingFormViewModel form)
    {
        var session = await FindMySessionAsync(form.SessionId);
        if (session == null) return NotFound();

        if (session.Status != SessionStatus.Completed)
            ModelState.AddModelError("", "Only a completed session can be rated.");
        if (session.Ratings.Any(r => r.RaterId == CurrentUserId))
            ModelState.AddModelError("", "You have already rated this session.");

        if (!ModelState.IsValid)
        {
            var page = await BuildPageAsync(form.SessionId);
            page.Form = form;
            return View("Index", page);
        }

        var request = session.SwapRequest;
        _db.Ratings.Add(new Rating
        {
            SessionId = session.Id,
            RaterId = CurrentUserId,
            RatedUserId = request.SenderId == CurrentUserId ? request.ReceiverId : request.SenderId,
            Stars = form.Stars!.Value,
            Review = string.IsNullOrWhiteSpace(form.Review) ? null : form.Review.Trim(),
            CreatedAt = DateTime.Now
        });
        await _db.SaveChangesAsync();

        ShowSuccess($"Thank you! You gave {form.Stars} {(form.Stars == 1 ? "star" : "stars")}.");
        return RedirectToAction("Index");
    }

    // A session is only found by its two partners
    private Task<Session?> FindMySessionAsync(int id) =>
        _db.Sessions.Include(s => s.SwapRequest).Include(s => s.Ratings)
            .FirstOrDefaultAsync(s => s.Id == id &&
                (s.SwapRequest.SenderId == CurrentUserId || s.SwapRequest.ReceiverId == CurrentUserId));

    private async Task<SessionsViewModel> BuildPageAsync(int? rate)
    {
        var sessions = await _db.SessionsOfAsync(CurrentUserId);
        var past = sessions.Where(s => s.Status != SessionStatus.Scheduled)
            .OrderByDescending(s => s.ScheduledAt).ToList();

        // The chosen session, or the newest one without a rating
        var toRate = past.FirstOrDefault(s => s.Id == rate && s.CanRate) ?? past.FirstOrDefault(s => s.CanRate);

        return new SessionsViewModel
        {
            Upcoming = sessions.Where(s => s.Status == SessionStatus.Scheduled)
                .OrderBy(s => s.ScheduledAt).ToList(),
            Past = past,
            ToRate = toRate,
            Form = new RatingFormViewModel { SessionId = toRate?.Id ?? 0 }
        };
    }
}
