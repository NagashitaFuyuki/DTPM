using System.Security.Claims;
using DTPM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DTPM.Controllers;

[Authorize(Roles = "NhanVien")]
public class EmployeeController(DtpmContext context) : Controller
{
    public async Task<IActionResult> Index() => View(new AdminDashboardViewModel
    {
        ProductCount = await context.Sps.CountAsync(),
        PendingOrders = await context.Dons.CountAsync(x => x.TrangThai == "Chờ xác nhận"),
        CustomerCount = await context.Tkhoans.CountAsync(x => x.LoaiTk == "KhachHang"),
        RecentProducts = await context.Sps.OrderByDescending(x => x.Id).Take(6).ToListAsync()
    });

    public async Task<IActionResult> Orders() => View("~/Views/Admin/Orders.cshtml", await context.Dons.Include(x => x.IdTkhoanNavigation).Include(x => x.Ctdons).Include(x => x.Hd).OrderByDescending(x => x.NgayGio).Take(100).ToListAsync());
    public async Task<IActionResult> Products() => View("~/Views/Admin/Products.cshtml", await context.Sps.Include(x => x.IdLoaiSpNavigation).Include(x => x.IdBrandNavigation).OrderByDescending(x => x.Id).ToListAsync());
    public async Task<IActionResult> OrderDetails(int id)
    {
        var order = await context.Dons.Include(x => x.IdTkhoanNavigation).Include(x => x.Ctdons).ThenInclude(x => x.IdSpNavigation).Include(x => x.Hd!).ThenInclude(x => x.IdTkhoanNavigation).Include(x => x.Hd!).ThenInclude(x => x.Cthds).ThenInclude(x => x.IdSpNavigation).FirstOrDefaultAsync(x => x.Id == id);
        var employeeId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (order is not null && order.TrangThai != "Chờ xác nhận" && order.Hd?.IdTkhoan != employeeId) return Forbid();
        return order is null ? NotFound() : View("~/Views/Admin/OrderDetails.cshtml", order);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(int id, string status)
    {
        var employeeId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var order = await context.Dons.Include(x => x.Ctdons).Include(x => x.Hd).FirstOrDefaultAsync(x => x.Id == id);
        if (order is null) return NotFound();
        if (status == "Đã xác nhận" && order.TrangThai == "Chờ xác nhận")
        {
            var ids = order.Ctdons.Where(x => x.IdSp is not null).Select(x => x.IdSp!.Value).ToList();
            var stocks = await context.Spcuthes.Where(x => ids.Contains(x.IdSp) && x.TrangThai == "TonKho").OrderBy(x => x.SerialN).ToListAsync();
            if (order.Ctdons.Any(line => line.IdSp is not null && stocks.Count(x => x.IdSp == line.IdSp) < line.Soluong)) { TempData["Error"] = "Không đủ serial tồn kho để xác nhận đơn."; return RedirectToAction(nameof(Orders)); }
            var invoice = new Hd { SoHd = $"HD{DateTime.UtcNow:yyyyMMddHHmmss}", NgayLap = DateTime.Now, IdDon = order.Id, IdTkhoan = employeeId, TongTien = order.Ctdons.Sum(x => x.Gia * x.Soluong) };
            context.Hds.Add(invoice); await context.SaveChangesAsync();
            foreach (var line in order.Ctdons.Where(x => x.IdSp is not null)) foreach (var stock in stocks.Where(x => x.IdSp == line.IdSp).Take(line.Soluong)) context.Cthds.Add(new Cthd { IdHd = invoice.Id, IdSp = line.IdSp, SerialN = stock.SerialN, Soluong = 1, Gia = line.Gia });
            order.TrangThai = status; await context.SaveChangesAsync(); TempData["Success"] = "Đã xác nhận đơn và phân công bạn xử lý."; return RedirectToAction(nameof(Orders));
        }
        if (order.Hd?.IdTkhoan != employeeId || status is not ("Đang giao" or "Hoàn thành")) { TempData["Error"] = "Bạn chỉ có thể cập nhật đơn đã được phân công cho mình."; return RedirectToAction(nameof(Orders)); }
        order.TrangThai = status; await context.SaveChangesAsync(); TempData["Success"] = "Đã cập nhật trạng thái đơn hàng."; return RedirectToAction(nameof(Orders));
    }

    public async Task<IActionResult> Serials(int id) { var p = await context.Sps.Include(x => x.Spcuthes).FirstOrDefaultAsync(x => x.Id == id); return p is null ? NotFound() : View("~/Views/Admin/Serials.cshtml", p); }

    [HttpGet] public async Task<IActionResult> CreateProduct() => View("~/Views/Admin/CreateProduct.cshtml", await Editor());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(ProductEditorViewModel model)
    {
        await Populate(model); var serials = Parse(model.Serials);
        if (serials.Count != model.Quantity) ModelState.AddModelError(nameof(model.Serials), "Số serial phải đúng bằng số lượng nhập.");
        if (await context.Spcuthes.AnyAsync(x => serials.Contains(x.SerialN))) ModelState.AddModelError(nameof(model.Serials), "Có serial đã tồn tại.");
        if (!ModelState.IsValid) return View("~/Views/Admin/CreateProduct.cshtml", model);
        var product = new Sp { Name = model.Name.Trim(), Note = model.Note, GiaBan = model.Price, Soluong = model.Quantity, TgBh = model.WarrantyMonths, IdLoaiSp = model.CategoryId, IdBrand = model.BrandId, MaSp = $"SP-{Guid.NewGuid():N}"[..18], Url = model.ImageUrl.Trim() };
        context.Sps.Add(product); await context.SaveChangesAsync(); try { await ProductComponentService.ApplyAsync(context, product, model); } catch (Exception ex) { context.Sps.Remove(product); await context.SaveChangesAsync(); ModelState.AddModelError("", ex.Message); return View("~/Views/Admin/CreateProduct.cshtml", model); } context.Spcuthes.AddRange(serials.Select(s => new Spcuthe { IdSp = product.Id, SerialN = s, TrangThai = "TonKho" })); await context.SaveChangesAsync(); TempData["Success"] = "Đã thêm sản phẩm, thông số và serial."; return RedirectToAction(nameof(Products));
    }

    [HttpGet] public async Task<IActionResult> EditProduct(int id)
    {
        var p = await context.Sps.Include(x => x.Spcuthes).FirstOrDefaultAsync(x => x.Id == id); if (p is null) return NotFound();
        var model = new ProductEditorViewModel { Id = p.Id, Name = p.Name, Note = p.Note, Price = p.GiaBan, WarrantyMonths = p.TgBh, CategoryId = p.IdLoaiSp, BrandId = p.IdBrand, Quantity = p.Soluong, ImageUrl = p.Url, Serials = string.Join(Environment.NewLine, p.Spcuthes.Where(x => x.TrangThai == "TonKho").Select(x => x.SerialN)) }; await ProductComponentService.HydrateAsync(context, model); return View("~/Views/Admin/EditProduct.cshtml", await Editor(model));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(ProductEditorViewModel model)
    {
        await Populate(model); var product = await context.Sps.Include(x => x.Spcuthes).FirstOrDefaultAsync(x => x.Id == model.Id); if (product is null) return NotFound(); var serials = Parse(model.Serials);
        if (serials.Count != model.Quantity) ModelState.AddModelError(nameof(model.Serials), "Số serial tồn kho phải đúng bằng số lượng.");
        if (await context.Spcuthes.AnyAsync(x => x.IdSp != product.Id && serials.Contains(x.SerialN))) ModelState.AddModelError(nameof(model.Serials), "Có serial đã tồn tại ở sản phẩm khác.");
        if (!ModelState.IsValid) return View("~/Views/Admin/EditProduct.cshtml", model);
        product.Name = model.Name.Trim(); product.Note = model.Note; product.GiaBan = model.Price; product.TgBh = model.WarrantyMonths; product.IdLoaiSp = model.CategoryId; product.IdBrand = model.BrandId; product.Soluong = model.Quantity; product.Url = model.ImageUrl.Trim();
        try { await ProductComponentService.ApplyAsync(context, product, model); } catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View("~/Views/Admin/EditProduct.cshtml", model); } context.Spcuthes.RemoveRange(product.Spcuthes.Where(x => x.TrangThai == "TonKho")); context.Spcuthes.AddRange(serials.Select(s => new Spcuthe { IdSp = product.Id, SerialN = s, TrangThai = "TonKho" })); await context.SaveChangesAsync(); TempData["Success"] = "Đã cập nhật sản phẩm, thông số và serial."; return RedirectToAction(nameof(Products));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await context.Sps.Include(x => x.Spcuthes).FirstOrDefaultAsync(x => x.Id == id); if (product is null) return NotFound();
        if (product.Spcuthes.Any(x => x.TrangThai != "TonKho")) { TempData["Error"] = "Không thể xóa sản phẩm đã bán/bảo hành."; return RedirectToAction(nameof(Products)); }
        context.Spcuthes.RemoveRange(product.Spcuthes); context.Sps.Remove(product); await context.SaveChangesAsync(); TempData["Success"] = "Đã xóa sản phẩm và serial."; return RedirectToAction(nameof(Products));
    }
    private async Task<ProductEditorViewModel> Editor(ProductEditorViewModel? model = null) { model ??= new(); await Populate(model); return model; }
    private async Task Populate(ProductEditorViewModel model) { model.Categories = await context.Loaisps.OrderBy(x => x.Name).ToListAsync(); model.Brands = await context.Thieus.OrderBy(x => x.Name).ToListAsync(); }
    private static List<string> Parse(string value) => value.Split(['\r', '\n', ',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
}
