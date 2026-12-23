using Microsoft.EntityFrameworkCore;
using SkillSwap.Models;
using SkillSwap.ViewModels;

namespace SkillSwap.Data;

// Queries used by more than one controller
public static class SkillQueries
{
    // Skill cards for Home and Browse, best rated first
    public static async Task<List<SkillCardViewModel>> SearchSkillsAsync(this AppDbContext db, SkillFilter filter)
    {
        var query = db.UserSkills.AsNoTracking()
            .Where(us => us.Type == UserSkillType.Offer && us.User.Status == UserStatus.Active);

        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            // EF Core sends the text as a parameter, so SQL injection is not possible
            var text = filter.Q.Trim().ToLower();
            query = query.Where(us =>
                us.Skill.Name.ToLower().Contains(text) ||
                us.User.FullName.ToLower().Contains(text) ||
                us.User.City.ToLower().Contains(text) ||
                (us.Summary ?? "").ToLower().Contains(text));
        }

        if (Enum.TryParse<SkillCategory>(filter.Category, true, out var category))
            query = query.Where(us => us.Skill.Category == category);

        if (Enum.TryParse<SkillLevel>(filter.Level, true, out var level))
            query = query.Where(us => us.Level == level);

        // A teacher who accepts both types matches either choice
        var mode = DisplayText.ParseMode(filter.Mode);
        if (mode != null)
            query = query.Where(us => us.Mode == mode || us.Mode == SessionMode.Both);

        var cards = await query.Select(us => new SkillCardViewModel
        {
            Id = us.Id,
            Name = us.Skill.Name,
            Teacher = us.User.FullName,
            City = us.User.City,
            Color = us.User.AvatarColor,
            Summary = us.Summary ?? "",
            LevelValue = us.Level,
            ModeValue = us.Mode,
            WantedSkills = us.User.UserSkills
                .Where(w => w.Type == UserSkillType.Want).OrderBy(w => w.Id)
                .Select(w => w.Skill.Name).ToList(),
            Rating = us.User.RatingsReceived.Average(r => (double?)r.Stars) ?? 0,
            ReviewCount = us.User.RatingsReceived.Count
        }).ToListAsync();

        // Compare the rounded number, because that is what the card shows
        return cards
            .Where(c => Math.Round(c.Rating, 1) >= filter.Rating)
            .OrderByDescending(c => c.Rating).ThenByDescending(c => c.ReviewCount)
            .ThenByDescending(c => c.LevelValue).ThenBy(c => c.Name)
            .ToList();
    }

    // Sessions of one member, written from that member's side
    public static async Task<List<SessionItemViewModel>> SessionsOfAsync(this AppDbContext db, int userId)
    {
        var sessions = await db.Sessions.AsNoTracking()
            .Include(s => s.Ratings)
            .Include(s => s.SwapRequest).ThenInclude(r => r.Sender)
            .Include(s => s.SwapRequest).ThenInclude(r => r.Receiver)
            .Include(s => s.SwapRequest).ThenInclude(r => r.SkillWanted)
            .Include(s => s.SwapRequest).ThenInclude(r => r.SkillOffered)
            .Where(s => s.SwapRequest.SenderId == userId || s.SwapRequest.ReceiverId == userId)
            .ToListAsync();

        return sessions.Select(s =>
        {
            var request = s.SwapRequest;
            var iAmSender = request.SenderId == userId;
            return new SessionItemViewModel
            {
                Id = s.Id,
                Partner = iAmSender ? request.Receiver : request.Sender,
                Learns = iAmSender ? request.SkillWanted.Name : request.SkillOffered.Name,
                Teaches = iAmSender ? request.SkillOffered.Name : request.SkillWanted.Name,
                ScheduledAt = s.ScheduledAt,
                Mode = s.Mode,
                Status = s.Status,
                RatedByMe = s.Ratings.Any(r => r.RaterId == userId)
            };
        }).ToList();
    }

    // Number of completed sessions of one member
    public static Task<int> CompletedSessionsAsync(this AppDbContext db, int userId) =>
        db.Sessions.CountAsync(s => s.Status == SessionStatus.Completed &&
            (s.SwapRequest.SenderId == userId || s.SwapRequest.ReceiverId == userId));
}
