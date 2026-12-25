using DTPM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DTPM.Controllers
{
    public class HomeController : Controller
    {
        private readonly DtpmContext _context;

        public HomeController(DtpmContext context) => _context = context;

        public IActionResult Index()
        {
            try
            {
                var products = _context.Sps.AsNoTracking()
                    .Include(product => product.IdLoaiSpNavigation).Include(product => product.IdBrandNavigation)
                    .Where(product => product.Soluong > 0)
                    .OrderByDescending(product => product.Id).Take(8).ToList();
                var builds = _context.VwPccauHinhs.AsNoTracking().Where(build => build.ConHang == true)
                    .OrderByDescending(build => build.Id).ToList().Where(IsAllowedCpuGpuPair).Take(4).ToList();
                var categories = _context.Loaisps.AsNoTracking().OrderBy(category => category.Name).ToList();
                return View(new HomeViewModel { FeaturedProducts = products, FeaturedBuilds = builds, Categories = categories });
            }
            catch (Exception)
            {
                return View(new HomeViewModel { IsUsingDemoData = true });
            }
        }

        private static bool IsAllowedCpuGpuPair(VwPccauHinh build)
        {
            var cpuIsIntel = build.Cpu.Contains("Intel", StringComparison.OrdinalIgnoreCase);
            var cpuIsAmd = build.Cpu.Contains("AMD", StringComparison.OrdinalIgnoreCase) || build.Cpu.Contains("Ryzen", StringComparison.OrdinalIgnoreCase);
            var gpuIsNvidia = build.Gpu.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase) || build.Gpu.Contains("GeForce", StringComparison.OrdinalIgnoreCase) || build.Gpu.Contains("RTX", StringComparison.OrdinalIgnoreCase);
            var gpuIsAmd = build.Gpu.Contains("AMD", StringComparison.OrdinalIgnoreCase) || build.Gpu.Contains("Radeon", StringComparison.OrdinalIgnoreCase) || build.Gpu.Contains("RX", StringComparison.OrdinalIgnoreCase);
            return (cpuIsIntel || cpuIsAmd) && (gpuIsNvidia || gpuIsAmd);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AccessDenied()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
