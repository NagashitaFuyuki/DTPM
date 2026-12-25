using DTPM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace DTPM.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(DtpmContext context) : Controller
{
    public async Task<IActionResult> Index() => View(new AdminDashboardViewModel { ProductCount = await context.Sps.CountAsync(), PendingOrders = await context.Dons.CountAsync(x => x.TrangThai == "Chờ xác nhận"), CustomerCount = await context.Tkhoans.CountAsync(x => x.LoaiTk == "KhachHang"), RecentProducts = await context.Sps.Include(x => x.IdLoaiSpNavigation).OrderByDescending(x => x.Id).Take(6).ToListAsync() });
    public async Task<IActionResult> Products() => View(await context.Sps.Include(x => x.IdLoaiSpNavigation).Include(x => x.IdBrandNavigation).OrderByDescending(x => x.Id).ToListAsync());
    public async Task<IActionResult> Orders() => View(await context.Dons.Include(x => x.IdTkhoanNavigation).Include(x => x.Ctdons).Include(x => x.Hd).OrderByDescending(x => x.NgayGio).Take(100).ToListAsync());
    public async Task<IActionResult> Accounts() => View(await context.Tkhoans.OrderBy(x => x.LoaiTk).ThenBy(x => x.Username).ToListAsync());
    [HttpGet] public IActionResult CreateAccount() => View(new AccountEditorViewModel());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> CreateAccount(AccountEditorViewModel model)
    {
        if (model.Role is not ("KhachHang" or "NhanVien")) ModelState.AddModelError(nameof(model.Role), "Vai trò không hợp lệ.");
        if (await context.Tkhoans.AnyAsync(x => x.Username == model.Username.Trim())) ModelState.AddModelError(nameof(model.Username), "Tên đăng nhập đã tồn tại.");
        if (!ModelState.IsValid) return View(model);
        context.Tkhoans.Add(new Tkhoan { Username = model.Username.Trim(), Password = Hash(model.Password), LoaiTk = model.Role });
        await context.SaveChangesAsync(); TempData["Success"] = "Đã tạo tài khoản."; return RedirectToAction(nameof(Accounts));
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> ChangeAccountRole(int id, string role)
    {
        if (role is not ("KhachHang" or "NhanVien")) return RedirectToAction(nameof(Accounts));
        var account = await context.Tkhoans.FindAsync(id);
        if (account is null) return NotFound();
        if (account.LoaiTk == "Admin") { TempData["Error"] = "Không thể thay đổi vai trò tài khoản Admin."; return RedirectToAction(nameof(Accounts)); }
        account.LoaiTk = role; await context.SaveChangesAsync(); TempData["Success"] = "Đã cập nhật vai trò tài khoản."; return RedirectToAction(nameof(Accounts));
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> DeleteAccount(int id)
    {
        var account = await context.Tkhoans.FindAsync(id);
        if (account is null) return NotFound();
        if (account.LoaiTk == "Admin") { TempData["Error"] = "Không thể xóa tài khoản Admin."; return RedirectToAction(nameof(Accounts)); }
        var referenced = await context.Dons.AnyAsync(x => x.IdTkhoan == id) || await context.Hds.AnyAsync(x => x.IdTkhoan == id) || await context.Reviews.AnyAsync(x => x.IdTkhoan == id);
        if (referenced) { TempData["Error"] = "Không thể xóa tài khoản đã phát sinh đơn hàng, hóa đơn hoặc đánh giá."; return RedirectToAction(nameof(Accounts)); }
        context.Tkhoans.Remove(account); await context.SaveChangesAsync(); TempData["Success"] = "Đã xóa tài khoản."; return RedirectToAction(nameof(Accounts));
    }
    public async Task<IActionResult> OrderDetails(int id)
    {
        var order = await context.Dons
            .Include(x => x.IdTkhoanNavigation)
            .Include(x => x.Ctdons).ThenInclude(x => x.IdSpNavigation)
            .Include(x => x.Hd!).ThenInclude(x => x.IdTkhoanNavigation)
            .Include(x => x.Hd!).ThenInclude(x => x.Cthds).ThenInclude(x => x.IdSpNavigation)
            .FirstOrDefaultAsync(x => x.Id == id);
        return order is null ? NotFound() : View(order);
    }
    [HttpGet] public async Task<IActionResult> CreateProduct() => View(await Editor());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> CreateProduct(ProductEditorViewModel model)
    {
        await Populate(model);
        // Xóa lỗi validation của các spec field (chúng được validate trong ApplyAsync theo danh mục)
        var specFields = new[] { nameof(model.ChipBrand), nameof(model.Series), nameof(model.Suffix), nameof(model.ModelNumber), nameof(model.Socket), nameof(model.MemoryType), nameof(model.FormFactor), nameof(model.RamType), nameof(model.Certification), nameof(model.Color), nameof(model.Version), nameof(model.ImageUrl) };
        foreach (var f in specFields) ModelState.Remove(f);
        var serials = Parse(model.Serials);
        if (serials.Count != model.Quantity) ModelState.AddModelError(nameof(model.Serials), "Số serial phải đúng bằng số lượng nhập.");
        if (await context.Spcuthes.AnyAsync(x => serials.Contains(x.SerialN))) ModelState.AddModelError(nameof(model.Serials), "Có serial đã tồn tại.");
        if (!ModelState.IsValid) { TempData["Debug"] = string.Join(" | ", ModelState.Where(x => x.Value!.Errors.Any()).Select(x => $"{x.Key}: {string.Join(", ", x.Value!.Errors.Select(e => e.ErrorMessage))}")); return View(model); }
        var product = new Sp { Name = model.Name.Trim(), Note = model.Note, GiaBan = model.Price, Soluong = model.Quantity, TgBh = model.WarrantyMonths, IdLoaiSp = model.CategoryId, IdBrand = model.BrandId, MaSp = $"SP-{Guid.NewGuid():N}"[..18], Url = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim() };
        // Kiểm tra trùng tên và URL trước khi insert
        if (await context.Sps.AnyAsync(x => x.Name == product.Name)) { ModelState.AddModelError(nameof(model.Name), "Tên sản phẩm đã tồn tại."); return View(model); }
        if (!string.IsNullOrEmpty(product.Url) && await context.Sps.AnyAsync(x => x.Url == product.Url)) { ModelState.AddModelError(nameof(model.ImageUrl), "Tên ảnh đã được dùng bởi sản phẩm khác."); return View(model); }
        context.Sps.Add(product);
        try { await context.SaveChangesAsync(); }
        catch (Exception ex) { ModelState.AddModelError("", ex.GetBaseException().Message); return View(model); }
        try { await ProductComponentService.ApplyAsync(context, product, model); }
        catch (Exception ex)
        {
            foreach (var entry in context.ChangeTracker.Entries().Where(e => e.State == Microsoft.EntityFrameworkCore.EntityState.Added && e.Entity != product).ToList()) entry.State = Microsoft.EntityFrameworkCore.EntityState.Detached;
            var lk = await context.Linhkiens.FindAsync(product.Id);
            if (lk is not null) { context.Linhkiens.Remove(lk); await context.SaveChangesAsync(); }
            context.Sps.Remove(product); await context.SaveChangesAsync();
            ModelState.AddModelError("", ex.GetBaseException().Message); return View(model);
        }
        context.Spcuthes.AddRange(serials.Select(s => new Spcuthe { IdSp = product.Id, SerialN = s, TrangThai = "TonKho" }));
        await context.SaveChangesAsync(); TempData["Success"] = "Đã thêm sản phẩm, thông số và serial."; return RedirectToAction(nameof(Products));
    }
    [HttpGet] public async Task<IActionResult> EditProduct(int id) { var p = await context.Sps.Include(x => x.Spcuthes).FirstOrDefaultAsync(x => x.Id == id); if (p is null) return NotFound(); var model = new ProductEditorViewModel { Id=p.Id, Name=p.Name, Note=p.Note, Price=p.GiaBan, WarrantyMonths=p.TgBh, CategoryId=p.IdLoaiSp, BrandId=p.IdBrand, Quantity=p.Soluong, ImageUrl=p.Url, Serials=string.Join(Environment.NewLine,p.Spcuthes.Where(x=>x.TrangThai=="TonKho").Select(x=>x.SerialN)) }; await ProductComponentService.HydrateAsync(context, model); return View(await Editor(model)); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> EditProduct(ProductEditorViewModel model) { await Populate(model); var p = await context.Sps.Include(x => x.Spcuthes).FirstOrDefaultAsync(x => x.Id == model.Id); if (p is null) return NotFound(); var serials = Parse(model.Serials); if (serials.Count != model.Quantity) ModelState.AddModelError(nameof(model.Serials), "Số serial tồn kho phải đúng bằng số lượng."); if (await context.Spcuthes.AnyAsync(x => x.IdSp != p.Id && serials.Contains(x.SerialN))) ModelState.AddModelError(nameof(model.Serials), "Có serial đã tồn tại ở sản phẩm khác."); if (!ModelState.IsValid) return View(model); p.Name=model.Name.Trim(); p.Note=model.Note; p.GiaBan=model.Price; p.TgBh=model.WarrantyMonths; p.IdLoaiSp=model.CategoryId; p.IdBrand=model.BrandId; p.Soluong=model.Quantity; p.Url=string.IsNullOrWhiteSpace(model.ImageUrl)?null:model.ImageUrl.Trim(); try { await ProductComponentService.ApplyAsync(context, p, model); } catch (Exception ex) { ModelState.AddModelError("", ex.GetBaseException().Message); return View(model); } context.Spcuthes.RemoveRange(p.Spcuthes.Where(x=>x.TrangThai=="TonKho")); context.Spcuthes.AddRange(serials.Select(s=>new Spcuthe{IdSp=p.Id,SerialN=s,TrangThai="TonKho"})); await context.SaveChangesAsync(); TempData["Success"]="Đã cập nhật sản phẩm, thông số và serial tồn kho."; return RedirectToAction(nameof(Products)); }
    public async Task<IActionResult> Serials(int id) { var p=await context.Sps.Include(x=>x.Spcuthes).FirstOrDefaultAsync(x=>x.Id==id); return p is null ? NotFound() : View(p); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> DeleteProduct(int id)
    {
        var p = await context.Sps.Include(x => x.Spcuthes).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();
        if (p.Spcuthes.Any(x => x.TrangThai != "TonKho")) { TempData["Error"] = "Không thể xóa sản phẩm đã bán/bảo hành."; return RedirectToAction(nameof(Products)); }
        // Xóa bảng spec trước (FK → Linhkien), rồi Linhkien (FK → Sp), rồi Spcuthe, rồi Sp
        var lk = await context.Linhkiens.FindAsync(id);
        if (lk is not null)
        {
            var cpu = await context.Cpus.FindAsync(id); if (cpu is not null) context.Cpus.Remove(cpu);
            var gpu = await context.Gpus.FindAsync(id); if (gpu is not null) context.Gpus.Remove(gpu);
            var ram = await context.Rams.FindAsync(id); if (ram is not null) context.Rams.Remove(ram);
            var main = await context.Mains.FindAsync(id); if (main is not null) context.Mains.Remove(main);
            var ssd = await context.Ssds.FindAsync(id); if (ssd is not null) context.Ssds.Remove(ssd);
            var hdd = await context.Hdds.FindAsync(id); if (hdd is not null) context.Hdds.Remove(hdd);
            var psu = await context.Psus.FindAsync(id); if (psu is not null) context.Psus.Remove(psu);
            var cooler = await context.Coolers.FindAsync(id); if (cooler is not null) context.Coolers.Remove(cooler);
            var @case = await context.Cases.FindAsync(id); if (@case is not null) context.Cases.Remove(@case);
            var fan = await context.Fans.FindAsync(id); if (fan is not null) context.Fans.Remove(fan);
            await context.SaveChangesAsync();
            context.Linhkiens.Remove(lk);
            await context.SaveChangesAsync();
        }
        context.Spcuthes.RemoveRange(p.Spcuthes);
        context.Sps.Remove(p);
        await context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa sản phẩm và serial.";
        return RedirectToAction(nameof(Products));
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> UpdateOrderStatus(int id, string status)
    {
        var allowed = new[] { "Chờ xác nhận", "Đã xác nhận", "Đang giao", "Hoàn thành", "Đã hủy" };
        var order = await context.Dons.Include(x => x.Ctdons).Include(x => x.Hd).FirstOrDefaultAsync(x => x.Id == id);
        if (order is null || !allowed.Contains(status)) return RedirectToAction(nameof(Orders));
        try
        {
        if (status == "Đã xác nhận" && (order.Hd is null || !await context.Cthds.AnyAsync(x => x.IdHd == order.Hd.Id)))
        {
            if (order.Hd is not null)
            {
                context.Hds.Remove(order.Hd);
                await context.SaveChangesAsync();
            }
            var employee = await context.Tkhoans.Where(x => x.LoaiTk == "NhanVien").OrderBy(x => Guid.NewGuid()).FirstOrDefaultAsync();
            if (employee is null) { TempData["Error"] = "Chưa có tài khoản nhân viên để xử lý đơn."; return RedirectToAction(nameof(Orders)); }
            var ids = order.Ctdons.Where(x => x.IdSp is not null).Select(x => x.IdSp!.Value).ToList();
            var stocks = await context.Spcuthes.Where(x => ids.Contains(x.IdSp) && x.TrangThai == "TonKho").OrderBy(x => x.SerialN).ToListAsync();
            if (order.Ctdons.Any(line => line.IdSp is not null && stocks.Count(x => x.IdSp == line.IdSp) < line.Soluong)) { TempData["Error"] = "Không đủ serial tồn kho để xác nhận đơn."; return RedirectToAction(nameof(Orders)); }
            var invoice = new Hd { SoHd = $"HD{DateTime.UtcNow:yyyyMMddHHmmss}", NgayLap = DateTime.Now, IdDon = order.Id, IdTkhoan = employee.Id, TongTien = 0 };
            context.Hds.Add(invoice); await context.SaveChangesAsync();
            foreach (var line in order.Ctdons.Where(x => x.IdSp is not null)) foreach (var stock in stocks.Where(x => x.IdSp == line.IdSp).Take(line.Soluong)) context.Cthds.Add(new Cthd { IdHd = invoice.Id, IdSp = line.IdSp, SerialN = stock.SerialN, Soluong = 1, Gia = line.Gia });
            invoice.TongTien = order.Ctdons.Sum(x => x.Gia * x.Soluong);
        }
        order.TrangThai = status; await context.SaveChangesAsync(); TempData["Success"] = status == "Đã xác nhận" ? "Đã phân công nhân viên và cấp serial." : "Đã cập nhật trạng thái.";
        }
        catch (DbUpdateException ex)
        {
            TempData["Error"] = $"Không thể xác nhận đơn: {ex.GetBaseException().Message}";
        }
        return RedirectToAction(nameof(Orders));
    }
    private async Task<ProductEditorViewModel> Editor(ProductEditorViewModel? model=null){model??=new();await Populate(model);return model;} private async Task Populate(ProductEditorViewModel model){model.Categories=await context.Loaisps.OrderBy(x=>x.Name).ToListAsync();model.Brands=await context.Thieus.OrderBy(x=>x.Name).ToListAsync();} private static List<string> Parse(string value)=>value.Split(['\r','\n',',',';'],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
}
