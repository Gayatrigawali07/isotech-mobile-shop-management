using System.Security.Claims;
using IsoTech.Web.Data;
using IsoTech.Web.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsoTech.Web.Controllers;

public class AuthController : Controller
{
    private readonly ApplicationDbContext _context;

    public AuthController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectByRole(User.FindFirstValue(ClaimTypes.Role));
        }
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var input = model.UsernameOrEmail.Trim().ToLower();
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u =>
                (u.Username.ToLower() == input || u.Email.ToLower() == input) && u.IsActive);

        if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
        {
            ModelState.AddModelError(string.Empty, "Invalid username/email or password.");
            return View(model);
        }

        string roleName = user.Role?.RoleName ?? "BillingStaff";

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("Username", user.Username),
            new Claim(ClaimTypes.Role, roleName)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            });

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectByRole(roleName);
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var uname = model.Username.Trim();
        var email = model.Email.Trim().ToLower();
        if (await _context.Users.AnyAsync(u => u.Username.ToLower() == uname.ToLower() || u.Email.ToLower() == email))
        {
            ModelState.AddModelError(string.Empty, "Username or Email is already registered.");
            return View(model);
        }

        var custRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Customer");
        if (custRole == null)
        {
            custRole = new Models.Role { RoleName = "Customer", Description = "Registered storefront customer" };
            _context.Roles.Add(custRole);
            await _context.SaveChangesAsync();
        }

        var user = new Models.User
        {
            Username = uname,
            Email = email,
            FullName = model.FullName.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
            RoleId = custRole.RoleId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        _context.Users.Add(user);

        if (!await _context.Customers.AnyAsync(c => c.Phone == model.Phone.Trim()))
        {
            _context.Customers.Add(new Models.Customer
            {
                FullName = model.FullName.Trim(),
                Phone = model.Phone.Trim(),
                Email = email,
                State = "Maharashtra",
                CreatedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("Username", user.Username),
            new Claim(ClaimTypes.Role, "Customer")
        };
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));

        TempData["Success"] = $"Welcome to IsoTech, {user.FullName}!";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private IActionResult RedirectByRole(string? role)
    {
        return role switch
        {
            "Admin" => RedirectToAction("Index", "Admin"),
            "InventoryManager" => RedirectToAction("Index", "Inventory"),
            "BillingStaff" => RedirectToAction("Index", "Billing"),
            _ => RedirectToAction("Index", "Home")
        };
    }
}
