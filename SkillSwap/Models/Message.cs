using System.ComponentModel.DataAnnotations;

namespace SkillSwap.Models;

// One chat message between two users
public class Message
{
    public int Id { get; set; }

    public int SenderId { get; set; }
    public User Sender { get; set; } = null!;

    public int ReceiverId { get; set; }
    public User Receiver { get; set; } = null!;

    [Required, StringLength(1000)]
    public string Body { get; set; } = "";

    public DateTime SentAt { get; set; }
}
