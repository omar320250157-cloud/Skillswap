using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Data;
using SkillSwap.Models;
using SkillSwap.ViewModels;

namespace SkillSwap.Controllers;

public class AccountController : BaseController
{
    private static readonly string[] AvatarColors = { "blue", "orange", "green", "purple", "red" };

    private readonly AppDbContext _db;

    public AccountController(AppDbContext db) => _db = db;

    // GET /Account/Register
    public IActionResult Register(string? returnUrl) =>
        View(new RegisterViewModel { ReturnUrl = returnUrl });

    // POST /Account/Register
    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel form)
    {
        var email = form.Email?.Trim().ToLowerInvariant() ?? "";

        // Checks that need the server
        if (!string.IsNullOrEmpty(form.City) && !Cities.All.Contains(form.City))
            ModelState.AddModelError(nameof(form.City), "Please choose a city from the list.");
        if (await _db.Users.AnyAsync(u => u.Email == email))
            ModelState.AddModelError(nameof(form.Email), "An account with this email already exists.");

        if (!ModelState.IsValid) return View(form);

        var user = new User
        {
            FullName = form.FullName.Trim(),
            Email = email,
            PasswordHash = PasswordHasher.Hash(form.Password),
            City = form.City,
            AvatarColor = AvatarColors[Random.Shared.Next(AvatarColors.Length)],
            CreatedAt = DateTime.Now
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        await SignInAsync(user, remember: false);

        ShowSuccess("Account created! Start by adding the skills you can teach.");
        return Url.IsLocalUrl(form.ReturnUrl)
            ? Redirect(form.ReturnUrl)
            : RedirectToAction("Mine", "Skills");
    }

    // GET /Account/Login
    public IActionResult Login(string? returnUrl) =>
        View(new LoginViewModel { ReturnUrl = returnUrl });

    // POST /Account/Login
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel form)
    {
        if (!ModelState.IsValid) return View(form);

        var email = form.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        // One message for both cases, so nobody can test which emails exist
        if (user == null || !PasswordHasher.Verify(form.Password, user.PasswordHash))
        {
            ModelState.AddModelError("", "Wrong email or password.");
            return View(form);
        }
        if (user.Status == UserStatus.Suspended)
        {
            ModelState.AddModelError("", "This account is suspended. Please contact an administrator.");
            return View(form);
        }

        await SignInAsync(user, form.Remember);

        // Only go back to pages of this site (no open redirect)
        return Url.IsLocalUrl(form.ReturnUrl)
            ? Redirect(form.ReturnUrl)
            : RedirectToAction("Dashboard", "Home");
    }

    // POST /Account/Logout
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // GET /Account/AccessDenied
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        ViewData["Code"] = StatusCodes.Status403Forbidden;
        return View("~/Views/Home/Error.cshtml");
    }

    // Writes the login cookie with the id, name and role of the user
    private Task SignInAsync(User user, bool remember)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role.ToString())
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        // "Remember me" keeps the cookie after the browser is closed
        return HttpContext.SignInAsync(new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = remember });
    }
}
