using System.Security.Claims;
using System.Text.Json;
using DTPM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DTPM.Controllers;

public class CartController(DtpmContext context) : Controller
{
    private const string CartKey = "fuyuki-cart";
    [HttpGet] public IActionResult Index() => View(ReadCart());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProduct(int productId, string? returnUrl = null)
    {
        var product = await context.Sps.FindAsync(productId);
        if (product is null || product.Soluong <= 0) { TempData["Error"] = "Sản phẩm hiện đã hết hàng."; return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl) ? "/Products" : returnUrl); }
        var cart = ReadCart();
        var existing = cart.FindIndex(x => x.ProductIds is not null && x.ProductIds.Count == 1 && x.ProductIds[0] == productId);
        if (existing >= 0) cart[existing] = cart[existing] with { Quantity = cart[existing].Quantity + 1 };
        else cart.Add(new CartLine(product.Name, product.GiaBan, 1, product.IdLoaiSpNavigation?.Name ?? "Sản phẩm", [productId]));
        SaveCart(cart); TempData["Success"] = "Đã thêm sản phẩm vào giỏ hàng.";
        return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl) ? "/Products" : returnUrl);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddBuild(int[] productIds)
    {
        if (productIds.Length == 0)
        { TempData["Error"] = "Cấu hình trống."; return RedirectToAction("Index", "Build"); }
        var products = await context.Sps.Where(x => productIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id);
        // đảm bảo đủ 4 linh kiện cốt lõi (cpu/gpu/main/ram là 4 phần tử đầu)
        var orderedParts = productIds.Select(id => products.TryGetValue(id, out var p) ? p : null)
            .Where(p => p is not null).Cast<Sp>().ToList();
        if (orderedParts.Count < 4)
        { TempData["Error"] = "Cấu hình không đủ linh kiện cốt lõi."; return RedirectToAction("Index", "Build"); }
        var total = orderedParts.Sum(x => x.GiaBan);
        var spec = string.Join(" | ", orderedParts.Select(x => x.Name));
        var cart = ReadCart();
        cart.Add(new CartLine(spec, total, 1, "PC tự chọn", orderedParts.Select(x => x.Id).ToList()));
        SaveCart(cart);
        TempData["Success"] = "Đã thêm cấu hình vào giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int index) { var cart = ReadCart(); if (index >= 0 && index < cart.Count) cart.RemoveAt(index); SaveCart(cart); return RedirectToAction(nameof(Index)); }

    [Authorize, HttpGet] public IActionResult Checkout() => View(new CheckoutViewModel { Lines = ReadCart() });

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckoutConfirm(CheckoutViewModel model)
    {
        var cart = ReadCart(); if (cart.Count == 0) return RedirectToAction(nameof(Index));
        if (!ModelState.IsValid) { model.Lines = cart; return View("Checkout", model); }
        var accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var order = new Don { MaDon = $"FY{DateTime.UtcNow:yyyyMMddHHmmss}", NgayGio = DateTime.Now, TrangThai = "Chờ xác nhận", PhuongThucTt = "COD", IdTkhoan = accountId, DiaChiGiaoHang = model.ShippingAddress.Trim() };
        context.Dons.Add(order); await context.SaveChangesAsync();
        var productIds = cart.SelectMany(x => x.ProductIds ?? []).Distinct().ToList();
        var products = await context.Sps.Where(x => productIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id);
        foreach (var line in cart)
            foreach (var productId in line.ProductIds ?? [])
                if (products.TryGetValue(productId, out var product)) context.Ctdons.Add(new Ctdon { IdDon = order.Id, IdSp = productId, Soluong = line.Quantity, Gia = product.GiaBan });
        await context.SaveChangesAsync();
        TempData["Success"] = $"Đặt đơn {order.MaDon} thành công. Fuyuki sẽ xác nhận đơn COD sớm nhất."; SaveCart([]); return RedirectToAction("Index", "Home");
    }

    private List<CartLine> ReadCart() => JsonSerializer.Deserialize<List<CartLine>>(HttpContext.Session.GetString(CartKey) ?? "[]") ?? [];
    private void SaveCart(List<CartLine> cart) => HttpContext.Session.SetString(CartKey, JsonSerializer.Serialize(cart));
}
