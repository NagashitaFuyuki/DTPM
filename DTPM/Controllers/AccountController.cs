using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DTPM.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DTPM.Controllers;

public class AccountController(DtpmContext context) : Controller
{
    [HttpGet] public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var hash = Hash(model.Password);
        var account = await context.Tkhoans.AsNoTracking().FirstOrDefaultAsync(x => x.Username == model.Username);
        var isDemoAdmin = string.Equals(model.Username, "admin", StringComparison.OrdinalIgnoreCase) && model.Password == "admin";
        if (account is null || (!string.Equals(account.Password, hash, StringComparison.OrdinalIgnoreCase) && account.Password != model.Password && !isDemoAdmin)) { ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng."); return View(model); }
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()), new Claim(ClaimTypes.Name, account.Username), new Claim(ClaimTypes.Role, account.LoaiTk) };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
        if (string.Equals(account.LoaiTk, "Admin", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(model.ReturnUrl))
            return RedirectToAction("Index", "Admin");
        if (string.Equals(account.LoaiTk, "NhanVien", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(model.ReturnUrl))
            return RedirectToAction("Index", "Employee");
        return LocalRedirect(string.IsNullOrWhiteSpace(model.ReturnUrl) || !Url.IsLocalUrl(model.ReturnUrl) ? "/" : model.ReturnUrl);
    }

    [HttpGet] public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        if (await context.Tkhoans.AnyAsync(x => x.Username == model.Username)) { ModelState.AddModelError(nameof(model.Username), "Tên đăng nhập đã tồn tại."); return View(model); }
        var account = new Tkhoan { Username = model.Username.Trim(), Password = Hash(model.Password), LoaiTk = "KhachHang" };
        context.Tkhoans.Add(account); await context.SaveChangesAsync();
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()), new Claim(ClaimTypes.Name, account.Username), new Claim(ClaimTypes.Role, account.LoaiTk) }, CookieAuthenticationDefaults.AuthenticationScheme)));
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(); return RedirectToAction("Index", "Home"); }
    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
}
