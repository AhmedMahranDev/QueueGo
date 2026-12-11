using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using QueueGo.BLL.Services;
using QueueGo.ViewModels;

namespace QueueGo.Controllers;

public class AccountController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly DemoIdentityStore _identityStore;

    public AccountController(IConfiguration configuration, DemoIdentityStore identityStore)
    {
        _configuration = configuration;
        _identityStore = identityStore;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password)
    {
        if (!IsDemoMode())
            return NotFound();

        var account = _identityStore.Authenticate(email, password);
        if (account is null)
        {
            ModelState.AddModelError(string.Empty, "The demo email or password is not correct.");
            return View();
        }

        await SignInAsync(account);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!IsDemoMode())
            return NotFound();

        if (model.Password != model.ConfirmPassword)
            ModelState.AddModelError(nameof(model.ConfirmPassword), "Passwords do not match.");

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var account = _identityStore.RegisterCustomer(model.FullName, model.Email, model.Password);
            await SignInAsync(account);
            return RedirectToAction("Index", "Home");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.Email), ex.Message);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        if (IsDemoMode())
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    private bool IsDemoMode() => _configuration.GetValue<bool>("DemoMode:Enabled");

    private async Task SignInAsync(DemoAccount account)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, account.UserId.ToString()),
            new(ClaimTypes.Name, account.FullName),
            new(ClaimTypes.Email, account.Email),
            new(ClaimTypes.Role, account.Role)
        };
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
    }
}
