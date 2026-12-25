using DTPM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace DTPM.Controllers;

public class ProductsController(DtpmContext context) : Controller
{
    public async Task<IActionResult> Details(int id)
    {
        var product = await context.Sps.AsNoTracking()
            .Include(x => x.IdLoaiSpNavigation).Include(x => x.IdBrandNavigation)
            .Include(x => x.Spdts).ThenInclude(x => x.IdDtNavigation).ThenInclude(x => x.IdLdtNavigation)
            .Include(x => x.Linhkien!).ThenInclude(x => x.Cpu)
            .Include(x => x.Linhkien!).ThenInclude(x => x.Gpu)
            .Include(x => x.Linhkien!).ThenInclude(x => x.Ram)
            .Include(x => x.Linhkien!).ThenInclude(x => x.Main)
            .Include(x => x.Linhkien!).ThenInclude(x => x.Ssd)
            .Include(x => x.Linhkien!).ThenInclude(x => x.Hdd)
            .Include(x => x.Linhkien!).ThenInclude(x => x.Psu)
            .Include(x => x.Linhkien!).ThenInclude(x => x.Cooler)
            .Include(x => x.Linhkien!).ThenInclude(x => x.Case)
            .Include(x => x.Linhkien!).ThenInclude(x => x.Fan)
            .Include(x => x.Reviews).ThenInclude(x => x.IdTkhoanNavigation)
            .FirstOrDefaultAsync(x => x.Id == id);
        return product is null ? NotFound() : View(product);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int productId, byte score, string? content)
    {
        if (score is < 1 or > 5) { TempData["ReviewError"] = "Điểm đánh giá phải từ 1 đến 5 sao."; return RedirectToAction(nameof(Details), new { id = productId }); }
        var accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (await context.Reviews.AnyAsync(x => x.IdSp == productId && x.IdTkhoan == accountId)) { TempData["ReviewError"] = "Bạn đã đánh giá sản phẩm này."; return RedirectToAction(nameof(Details), new { id = productId }); }
        try
        {
            context.Reviews.Add(new Review { IdSp = productId, IdTkhoan = accountId, Diem = score, Danhgia = content?.Trim(), Ngay = DateTime.Now });
            await context.SaveChangesAsync();
            TempData["ReviewSuccess"] = "Cảm ơn bạn đã đánh giá sản phẩm.";
        }
        catch (DbUpdateException ex)
        {
            TempData["ReviewError"] = ex.GetBaseException().Message.Contains("da mua", StringComparison.OrdinalIgnoreCase) ? "Bạn chỉ có thể đánh giá sau khi đã mua và hoàn thành đơn." : "Chưa thể gửi đánh giá. Vui lòng thử lại.";
        }
        return RedirectToAction(nameof(Details), new { id = productId });
    }

    public async Task<IActionResult> Index(string? category = null, string? search = null, int[]? featureIds = null)
    {
        var query = context.Sps.AsNoTracking().Include(x => x.IdLoaiSpNavigation).Include(x => x.IdBrandNavigation).AsQueryable();
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(x => x.IdLoaiSpNavigation.Name == category);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search) || x.IdBrandNavigation.Name.Contains(search));
        var selected = featureIds?.Distinct().ToArray() ?? [];
        foreach (var featureId in selected)
            query = query.Where(x => x.Spdts.Any(link => link.IdDt == featureId));
        return View(new ProductCatalogViewModel
        {
            Products = await query.OrderBy(x => x.IdLoaiSpNavigation.Name).ThenBy(x => x.Name).ToListAsync(),
            Categories = await context.Loaisps.AsNoTracking().OrderBy(x => x.Name).ToListAsync(),
            SelectedCategory = category,
            Search = search,
            SelectedFeatureIds = selected,
            FeatureGroups = await context.Loaidts.AsNoTracking().Include(x => x.Datrungs).OrderBy(x => x.Name).ToListAsync()
        });
    }
}
