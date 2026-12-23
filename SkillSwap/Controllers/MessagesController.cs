using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Models;
using SkillSwap.ViewModels;

namespace SkillSwap.Controllers;

[Authorize]
public class MessagesController : BaseController
{
    private readonly AppDbContext _db;

    public MessagesController(AppDbContext db) => _db = db;

    // GET /Messages?with=3   (with = the partner of the open chat)
    public async Task<IActionResult> Index([FromQuery(Name = "with")] int? partnerId)
    {
        var messages = await _db.Messages.AsNoTracking()
            .Include(m => m.Sender).Include(m => m.Receiver)
            .Where(m => m.SenderId == CurrentUserId || m.ReceiverId == CurrentUserId)
            .OrderBy(m => m.Id).ToListAsync();

        // One conversation per partner, the latest one first
        var conversations = messages
            .GroupBy(m => m.SenderId == CurrentUserId ? m.ReceiverId : m.SenderId)
            .OrderByDescending(g => g.Max(m => m.Id))
            .Select(g => new ConversationViewModel
            {
                Partner = g.First().SenderId == CurrentUserId ? g.First().Receiver : g.First().Sender,
                LastMessage = g.Last().Body
            }).ToList();

        // Open the requested chat, which can be new and still empty
        User? partner;
        if (partnerId == null)
        {
            partner = conversations.FirstOrDefault()?.Partner;
        }
        else
        {
            partner = conversations.FirstOrDefault(c => c.Partner.Id == partnerId)?.Partner
                ?? await FindPartnerAsync(partnerId.Value);
            if (partner == null) return NotFound();
            if (conversations.All(c => c.Partner.Id != partner.Id))
                conversations.Insert(0, new ConversationViewModel { Partner = partner });
        }

        var chat = messages.Where(m => partner != null &&
            (m.SenderId == partner.Id || m.ReceiverId == partner.Id)).ToList();

        return View(new MessagesViewModel
        {
            MyId = CurrentUserId,
            Conversations = conversations,
            Partner = partner,
            Subject = partner == null ? "" : await SubjectAsync(partner.Id),
            Messages = chat,
            LastReceivedId = chat.LastOrDefault(m => m.SenderId != CurrentUserId)?.Id ?? 0
        });
    }

    // POST /Messages/Send   (JSON in, JSON out)
    [HttpPost]
    public async Task<IActionResult> Send([FromBody] SendMessageViewModel form)
    {
        if (!ModelState.IsValid) return JsonError(FirstError());

        var partner = await FindPartnerAsync(form.PartnerId);
        if (partner == null) return JsonError("This member is not available.", StatusCodes.Status404NotFound);

        var message = new Message
        {
            SenderId = CurrentUserId,
            ReceiverId = partner.Id,
            Body = form.Body.Trim(),
            SentAt = DateTime.Now
        };
        _db.Messages.Add(message);
        await _db.SaveChangesAsync();
        return Json(ToJson(message));
    }

    // GET /Messages/New?partnerId=3&afterId=12   (JSON)
    public async Task<IActionResult> New(int partnerId, int afterId)
    {
        var messages = await _db.Messages.AsNoTracking()
            .Where(m => m.SenderId == partnerId && m.ReceiverId == CurrentUserId && m.Id > afterId)
            .OrderBy(m => m.Id).ToListAsync();
        return Json(messages.Select(ToJson));
    }

    private static object ToJson(Message m) => new { m.Id, m.Body, Time = DisplayText.ChatTime(m.SentAt) };

    // Any other active member can be a chat partner
    private Task<User?> FindPartnerAsync(int id) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(u =>
            u.Id == id && u.Id != CurrentUserId && u.Status == UserStatus.Active);

    // Line under the partner's name: the latest swap of the two
    private async Task<string> SubjectAsync(int partnerId)
    {
        var request = await _db.SwapRequests.AsNoTracking()
            .Include(r => r.SkillWanted).Include(r => r.SkillOffered)
            .Where(r => (r.SenderId == CurrentUserId && r.ReceiverId == partnerId) ||
                        (r.SenderId == partnerId && r.ReceiverId == CurrentUserId))
            .OrderByDescending(r => r.ProposedAt).FirstOrDefaultAsync();
        return request == null ? "No swap yet" : $"{request.SkillWanted.Name} \u21C4 {request.SkillOffered.Name}";
    }
}
