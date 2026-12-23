using System.Xml.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Models;
using SkillSwap.ViewModels;

namespace SkillSwap.Controllers;

public class SkillsController : BaseController
{
    private readonly AppDbContext _db;

    public SkillsController(AppDbContext db) => _db = db;

    // GET /Skills?q=&category=&level=&mode=&rating=
    public async Task<IActionResult> Index(SkillFilter filter)
    {
        var skills = await _db.SearchSkillsAsync(filter);
        return View(new BrowseViewModel { Filter = filter, Skills = skills });
    }

    // GET /Skills/Search?q=&category=&level=&mode=&rating=   (JSON)
    public async Task<IActionResult> Search(SkillFilter filter)
    {
        var skills = await _db.SearchSkillsAsync(filter);
        return Json(new
        {
            count = skills.Count,
            skills = skills.Select(s => new
            {
                s.Id, s.Name, s.Teacher, s.Initials, s.Color, s.City, s.Summary, s.Level, s.Mode,
                s.Wants, s.Stars, s.RatingText, s.ReviewCount,
                Url = Url.Action("Details", new { id = s.Id })
            })
        });
    }

    // GET /Skills/Catalog   (XML)
    public async Task<IActionResult> Catalog()
    {
        var skills = await _db.Skills.AsNoTracking().OrderBy(s => s.Name)
            .Select(s => new
            {
                s.Id, s.Name, s.Category,
                Teachers = s.UserSkills.Count(us =>
                    us.Type == UserSkillType.Offer && us.User.Status == UserStatus.Active)
            }).ToListAsync();

        // XElement escapes special characters by itself
        var root = new XElement("skills", new XAttribute("count", skills.Count),
            skills.Select(s => new XElement("skill",
                new XAttribute("id", s.Id),
                new XAttribute("category", s.Category),
                new XElement("name", s.Name),
                new XElement("teachers", s.Teachers))));

        return Content("<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" + root, "application/xml; charset=utf-8");
    }

    // GET /Skills/Details/5
    public async Task<IActionResult> Details(int id)
    {
        // Identity resolution: the teacher's own skill list contains this offer again
        var offer = await _db.UserSkills.AsNoTrackingWithIdentityResolution()
            .Include(us => us.Skill)
            .Include(us => us.User).ThenInclude(u => u.UserSkills).ThenInclude(us => us.Skill)
            .Include(us => us.User).ThenInclude(u => u.RatingsReceived)
            .AsSplitQuery()
            .FirstOrDefaultAsync(us => us.Id == id && us.Type == UserSkillType.Offer
                && us.User.Status == UserStatus.Active);
        if (offer == null) return NotFound();

        var teacher = offer.User;
        return View(new SkillDetailsViewModel
        {
            Id = offer.Id,
            Name = offer.Skill.Name,
            Category = offer.Skill.Category,
            Level = offer.Level,
            Mode = offer.Mode,
            Description = offer.Description ?? offer.Summary ?? "The teacher has not written a description yet.",
            Lessons = DisplayText.Lines(offer.Lessons),
            AvailableTimes = DisplayText.Lines(offer.AvailableTimes),
            Teacher = teacher,
            TeacherWants = teacher.UserSkills.Where(us => us.Type == UserSkillType.Want)
                .Select(us => us.Skill.Name).ToList(),
            Rating = teacher.RatingsReceived.Count > 0 ? teacher.RatingsReceived.Average(r => r.Stars) : 0,
            ReviewCount = teacher.RatingsReceived.Count,
            CompletedSessions = await _db.CompletedSessionsAsync(teacher.Id),
            IsMine = teacher.Id == CurrentUserId
        });
    }

    // GET /Skills/Mine
    [Authorize]
    public async Task<IActionResult> Mine()
    {
        var skills = await _db.UserSkills.AsNoTracking().Include(us => us.Skill)
            .Where(us => us.UserId == CurrentUserId).OrderBy(us => us.Id).ToListAsync();

        return View(new MySkillsViewModel
        {
            Offered = skills.Where(us => us.Type == UserSkillType.Offer).ToList(),
            Wanted = skills.Where(us => us.Type == UserSkillType.Want).ToList()
        });
    }

    // POST /Skills/Add   (JSON)
    [Authorize, HttpPost]
    public async Task<IActionResult> Add(AddSkillViewModel form)
    {
        if (!ModelState.IsValid) return JsonError(FirstError());

        // Use the skill of the catalogue, or add a new one
        var name = form.Name.Trim();
        var skill = (await _db.Skills.ToListAsync())
            .FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (skill == null)
        {
            skill = new Skill { Name = name, Category = form.Category!.Value };
            _db.Skills.Add(skill);
        }
        else if (await _db.UserSkills.AnyAsync(us => us.UserId == CurrentUserId && us.SkillId == skill.Id))
        {
            return JsonError($"\"{skill.Name}\" is already in one of your lists.");
        }

        var item = new UserSkill
        {
            UserId = CurrentUserId,
            Skill = skill,
            Type = form.Type!.Value,
            Level = form.Level!.Value
        };
        if (item.Type == UserSkillType.Offer)
        {
            item.Mode = form.Mode!.Value;
            item.Summary = Clean(form.Summary);
            item.Description = Clean(form.Description);
            item.Lessons = Clean(form.Lessons);
            item.AvailableTimes = Clean(form.AvailableTimes);
        }
        _db.UserSkills.Add(item);
        await _db.SaveChangesAsync();

        return Json(new
        {
            item.Id,
            skill.Name,
            Type = item.Type.ToString(),
            Level = item.Level.ToString(),
            message = $"\"{skill.Name}\" was added."
        });
    }

    // POST /Skills/Remove/5   (JSON)
    [Authorize, HttpPost]
    public async Task<IActionResult> Remove(int id)
    {
        // The user id in the condition stops members from removing other people's skills
        var item = await _db.UserSkills.Include(us => us.Skill)
            .FirstOrDefaultAsync(us => us.Id == id && us.UserId == CurrentUserId);
        if (item == null) return JsonError("This skill was not found.", StatusCodes.Status404NotFound);

        _db.UserSkills.Remove(item);
        await _db.SaveChangesAsync();
        return Json(new { message = $"\"{item.Skill.Name}\" was removed." });
    }

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
