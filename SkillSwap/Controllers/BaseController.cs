using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace SkillSwap.Controllers;

// Small helpers shared by all controllers
public abstract class BaseController : Controller
{
    // Id of the logged-in user, or 0 for a guest
    protected int CurrentUserId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    // Error answer for fetch(): a status code and { "message": "..." }
    protected JsonResult JsonError(string message, int statusCode = StatusCodes.Status400BadRequest)
    {
        Response.StatusCode = statusCode;
        return Json(new { message });
    }

    // First validation message of the current form
    protected string FirstError() =>
        ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
            .FirstOrDefault(m => !string.IsNullOrEmpty(m)) ?? "Please check the form and try again.";

    // Green message shown once on the next page
    protected void ShowSuccess(string message) => TempData["Success"] = message;
}
