namespace SkillSwap.Models;

// A meeting created from one accepted swap request
public class Session
{
    public int Id { get; set; }

    // Unique: one request gives at most one session
    public int SwapRequestId { get; set; }
    public SwapRequest SwapRequest { get; set; } = null!;

    public DateTime ScheduledAt { get; set; }

    public SessionMode Mode { get; set; }

    public SessionStatus Status { get; set; } = SessionStatus.Scheduled;

    // Up to two ratings, one from each partner
    public List<Rating> Ratings { get; set; } = new();
}
