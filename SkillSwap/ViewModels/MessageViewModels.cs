using System.ComponentModel.DataAnnotations;
using SkillSwap.Models;

namespace SkillSwap.ViewModels;

public class ConversationViewModel
{
    public User Partner { get; set; } = null!;
    public string LastMessage { get; set; } = "";
}

public class MessagesViewModel
{
    public int MyId { get; set; }
    public List<ConversationViewModel> Conversations { get; set; } = new();
    public User? Partner { get; set; }
    public string Subject { get; set; } = "";
    public List<Message> Messages { get; set; } = new();

    // The newest message received so far; the chat asks for later ones
    public int LastReceivedId { get; set; }
}

// Sent by main.js as a JSON body
public class SendMessageViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a conversation first.")]
    public int PartnerId { get; set; }

    [Required(ErrorMessage = "Please type a message.")]
    [StringLength(1000, ErrorMessage = "A message can have up to 1000 characters.")]
    public string Body { get; set; } = "";
}
