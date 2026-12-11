using System.Security.Claims;
using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMgmtRegn.Controllers;

[Route("admin")]
public class AdminAccountController : Controller
{
    private readonly IAdminService _admin;
    public AdminAccountController(IAdminService admin) => _admin = admin;

    [HttpGet("login"), AllowAnonymous]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        // Admin cookie ko alag se check karte hain (User me organization wala cookie hota hai)
        var existing = await HttpContext.AuthenticateAsync(AdminAuth.Scheme);
        if (existing.Succeeded) return Redirect("/admin");

        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost("login"), AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _admin.LoginAsync(model.Email, model.Password);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.Id.ToString()),
            new(ClaimTypes.Name, result.Name),
            new(ClaimTypes.Email, result.Email),
            new(ClaimTypes.Role, "Admin")
        };
        var identity = new ClaimsIdentity(claims, AdminAuth.Scheme);
        await HttpContext.SignInAsync(AdminAuth.Scheme, new ClaimsPrincipal(identity));

        return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? Redirect(returnUrl)
            : Redirect("/admin");
    }

    [HttpPost("logout"), Authorize(AuthenticationSchemes = AdminAuth.Scheme, Roles = "Admin")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(AdminAuth.Scheme);
        return Redirect("/admin/login");
    }
}