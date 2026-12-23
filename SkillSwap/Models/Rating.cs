using System.ComponentModel.DataAnnotations;

namespace SkillSwap.Models;

// One partner rates the other after a completed session
public class Rating
{
    public int Id { get; set; }

    public int SessionId { get; set; }
    public Session Session { get; set; } = null!;

    public int RaterId { get; set; }
    public User Rater { get; set; } = null!;

    public int RatedUserId { get; set; }
    public User RatedUser { get; set; } = null!;

    [Range(1, 5)]
    public int Stars { get; set; }

    [StringLength(600)]
    public string? Review { get; set; }

    public DateTime CreatedAt { get; set; }
}
