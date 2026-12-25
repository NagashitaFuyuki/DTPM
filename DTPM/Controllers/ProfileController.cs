using System.Security.Claims;
using DTPM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DTPM.Controllers;

[Authorize]
public class ProfileController(DtpmContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return View(await context.Dons.Include(x => x.Ctdons).Include(x => x.Hd).Where(x => x.IdTkhoan == id).OrderByDescending(x => x.NgayGio).ToListAsync());
    }
}
