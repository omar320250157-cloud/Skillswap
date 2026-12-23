using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Models;
using SkillSwap.ViewModels;

namespace SkillSwap.Controllers;

[Authorize]
public class RequestsController : BaseController
{
    private readonly AppDbContext _db;

    public RequestsController(AppDbContext db) => _db = db;

    // GET /Requests
    public async Task<IActionResult> Index()
    {
        var requests = await _db.SwapRequests.AsNoTracking()
            .Include(r => r.Sender).Include(r => r.Receiver)
            .Include(r => r.SkillWanted).Include(r => r.SkillOffered)
            .Where(r => r.SenderId == CurrentUserId || r.ReceiverId == CurrentUserId)
            .ToListAsync();

        // Pending requests first, then the newest
        var sorted = requests.OrderBy(r => r.Status == RequestStatus.Pending ? 0 : 1)
            .ThenByDescending(r => r.ProposedAt).ToList();

        return View(new RequestsViewModel
        {
            Incoming = sorted.Where(r => r.ReceiverId == CurrentUserId).ToList(),
            Outgoing = sorted.Where(r => r.SenderId == CurrentUserId).ToList()
        });
    }

    // GET /Requests/Create/5   (5 = the offered skill)
    public async Task<IActionResult> Create(int id)
    {
        var offer = await FindOfferAsync(id);
        if (offer == null) return NotFound();
        if (offer.UserId == CurrentUserId) return RedirectToAction("Mine", "Skills");

        var form = new SwapFormViewModel
        {
            UserSkillId = id,
            Mode = offer.Mode == SessionMode.InPerson ? SessionMode.InPerson : SessionMode.Online
        };
        await FillPageAsync(form, offer);
        return View(form);
    }

    // POST /Requests/Create
    [HttpPost]
    public async Task<IActionResult> Create(SwapFormViewModel form)
    {
        var offer = await FindOfferAsync(form.UserSkillId);
        if (offer == null) return NotFound();
        if (offer.UserId == CurrentUserId) return RedirectToAction("Mine", "Skills");

        // The names shown on the page come from the database, not from the form
        foreach (var name in new[] { "SkillName", "TeacherName", "TeacherFirstName", "TeacherMode", "MySkills" })
            ModelState.Remove(name);
        await FillPageAsync(form, offer);

        // Rules that need the database or the clock
        if (form.SkillOfferedId != null && form.MySkills.All(s => s.SkillId != form.SkillOfferedId))
            ModelState.AddModelError(nameof(form.SkillOfferedId), "Choose one of the skills you teach.");

        if (form.Mode == SessionMode.Both || (offer.Mode != SessionMode.Both && form.Mode != null && form.Mode != offer.Mode))
            ModelState.AddModelError(nameof(form.Mode),
                $"{form.TeacherFirstName} teaches this skill {DisplayText.For(offer.Mode).ToLower()} only.");

        if (form.Date != null && form.Time != null && form.Date.Value.ToDateTime(form.Time.Value) <= DateTime.Now)
            ModelState.AddModelError(nameof(form.Date), "Pick a date and time in the future.");

        if (await _db.SwapRequests.AnyAsync(r => r.SenderId == CurrentUserId && r.ReceiverId == offer.UserId
                && r.SkillWantedId == offer.SkillId && r.Status == RequestStatus.Pending))
            ModelState.AddModelError("", $"You already have a pending request for this skill with {form.TeacherFirstName}.");

        if (!ModelState.IsValid) return View(form);

        _db.SwapRequests.Add(new SwapRequest
        {
            SenderId = CurrentUserId,
            ReceiverId = offer.UserId,
            SkillWantedId = offer.SkillId,
            SkillOfferedId = form.SkillOfferedId!.Value,
            Mode = form.Mode!.Value,
            ProposedAt = form.Date!.Value.ToDateTime(form.Time!.Value),
            Note = string.IsNullOrWhiteSpace(form.Note) ? null : form.Note.Trim(),
            CreatedAt = DateTime.Now
        });
        await _db.SaveChangesAsync();

        ShowSuccess($"Request sent to {form.TeacherName}! You can follow it here.");
        return RedirectToAction("Index", new { tab = "outgoing" });
    }

    // POST /Requests/Accept/5   (JSON)
    [HttpPost]
    public async Task<IActionResult> Accept(int id)
    {
        var request = await _db.SwapRequests
            .FirstOrDefaultAsync(r => r.Id == id && r.ReceiverId == CurrentUserId);
        if (request == null) return JsonError("This request was not found.", StatusCodes.Status404NotFound);
        if (request.Status != RequestStatus.Pending) return JsonError("This request was already answered.");
        if (request.ProposedAt <= DateTime.Now)
            return JsonError("The proposed time has passed. Decline it and agree on a new time in Messages.");

        // An accepted request creates exactly one session
        request.Status = RequestStatus.Accepted;
        request.Session = new Session { ScheduledAt = request.ProposedAt, Mode = request.Mode };
        await _db.SaveChangesAsync();
        return Answer(request, "Request accepted. The session is now in your Sessions page.");
    }

    // POST /Requests/Decline/5   (JSON)
    [HttpPost]
    public async Task<IActionResult> Decline(int id)
    {
        var request = await _db.SwapRequests
            .FirstOrDefaultAsync(r => r.Id == id && r.ReceiverId == CurrentUserId);
        return await CloseAsync(request, RequestStatus.Declined, "Request declined.");
    }

    // POST /Requests/Cancel/5   (JSON)
    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var request = await _db.SwapRequests
            .FirstOrDefaultAsync(r => r.Id == id && r.SenderId == CurrentUserId);
        return await CloseAsync(request, RequestStatus.Cancelled, "Request cancelled.");
    }

    private async Task<IActionResult> CloseAsync(SwapRequest? request, RequestStatus status, string message)
    {
        if (request == null) return JsonError("This request was not found.", StatusCodes.Status404NotFound);
        if (request.Status != RequestStatus.Pending) return JsonError("This request was already answered.");

        request.Status = status;
        await _db.SaveChangesAsync();
        return Answer(request, message);
    }

    private JsonResult Answer(SwapRequest request, string message) =>
        Json(new { request.Id, Status = request.Status.ToString(), message });

    private Task<UserSkill?> FindOfferAsync(int id) =>
        _db.UserSkills.AsNoTracking().Include(us => us.Skill).Include(us => us.User)
            .FirstOrDefaultAsync(us => us.Id == id && us.Type == UserSkillType.Offer
                && us.User.Status == UserStatus.Active);

    // Names and lists the page needs besides the form fields
    private async Task FillPageAsync(SwapFormViewModel form, UserSkill offer)
    {
        form.SkillName = offer.Skill.Name;
        form.TeacherName = offer.User.FullName;
        form.TeacherFirstName = offer.User.FirstName;
        form.TeacherMode = offer.Mode;
        form.MySkills = await _db.UserSkills.AsNoTracking().Include(us => us.Skill)
            .Where(us => us.UserId == CurrentUserId && us.Type == UserSkillType.Offer)
            .OrderBy(us => us.Skill.Name).ToListAsync();
    }
}
