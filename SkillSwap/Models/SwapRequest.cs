using System.ComponentModel.DataAnnotations;

namespace SkillSwap.Models;

// The sender asks the receiver to teach SkillWanted and gives SkillOffered back
public class SwapRequest
{
    public int Id { get; set; }

    public int SenderId { get; set; }
    public User Sender { get; set; } = null!;

    public int ReceiverId { get; set; }
    public User Receiver { get; set; } = null!;

    public int SkillWantedId { get; set; }
    public Skill SkillWanted { get; set; } = null!;

    public int SkillOfferedId { get; set; }
    public Skill SkillOffered { get; set; } = null!;

    public SessionMode Mode { get; set; }

    public DateTime ProposedAt { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public DateTime CreatedAt { get; set; }

    // Created when the request is accepted
    public Session? Session { get; set; }
}
