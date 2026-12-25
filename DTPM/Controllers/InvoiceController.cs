using System.Security.Claims;
using System.Text;
using System.Globalization;
using DTPM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DTPM.Controllers;

[Authorize]
public class InvoiceController(DtpmContext context) : Controller
{
    public async Task<IActionResult> View(int orderId)
    {
        var order = await Load(orderId);
        if (order?.Hd is null) return NotFound();
        var accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var canView = User.IsInRole("Admin") || order.IdTkhoan == accountId ||
                      (User.IsInRole("NhanVien") && order.Hd.IdTkhoan == accountId);
        if (!canView) return Forbid();
        return View(order);
    }

    public async Task<IActionResult> Pdf(int orderId)
    {
        var order = await Load(orderId);
        if (order?.Hd is null) return NotFound();
        var accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var canView = User.IsInRole("Admin") || order.IdTkhoan == accountId ||
                      (User.IsInRole("NhanVien") && order.Hd.IdTkhoan == accountId);
        if (!canView) return Forbid();
        var lines = new List<string> { "FUYUKI INVOICE", $"Invoice: {order.Hd.SoHd}", $"Order: {order.MaDon}", $"Customer: #{order.IdTkhoan} {order.IdTkhoanNavigation.Username}", $"Address: {order.DiaChiGiaoHang}", $"Staff: #{order.Hd.IdTkhoan} {order.Hd.IdTkhoanNavigation.Username}", "" };
        lines.AddRange(order.Hd.Cthds.Select(x => $"{x.IdSpNavigation?.Name} | Serial: {x.SerialN} | {x.Gia:N0} VND"));
        lines.Add($"TOTAL: {order.Hd.TongTien:N0} VND");
        return File(SimplePdf(lines), "application/pdf", $"hoa-don-{order.Hd.SoHd}.pdf");
    }
    private Task<Don?> Load(int orderId) => context.Dons.Include(x => x.IdTkhoanNavigation).Include(x => x.Ctdons).ThenInclude(x => x.IdSpNavigation).Include(x => x.Hd!).ThenInclude(x => x.IdTkhoanNavigation).Include(x => x.Hd!).ThenInclude(x => x.Cthds).ThenInclude(x => x.IdSpNavigation).FirstOrDefaultAsync(x => x.Id == orderId);
    private static byte[] SimplePdf(IEnumerable<string> source)
    {
        var rows = source.Select(ToAscii).ToList(); var content = new StringBuilder("BT /F1 11 Tf 50 790 Td 15 TL ");
        foreach (var row in rows) content.Append('(').Append(Escape(row)).Append(") Tj T* "); content.Append("ET");
        var objects = new[] { "<< /Type /Catalog /Pages 2 0 R >>", "<< /Type /Pages /Kids [3 0 R] /Count 1 >>", "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 5 0 R >> >> /Contents 4 0 R >>", $"<< /Length {Encoding.ASCII.GetByteCount(content.ToString())} >>\nstream\n{content}\nendstream", "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>" };
        using var stream = new MemoryStream(); using var writer = new StreamWriter(stream, Encoding.ASCII, 1024, true); writer.Write("%PDF-1.4\n"); var offsets = new List<long> { 0 }; for (var i=0;i<objects.Length;i++){offsets.Add(stream.Position);writer.Write($"{i+1} 0 obj\n{objects[i]}\nendobj\n");writer.Flush();} var start=stream.Position; writer.Write($"xref\n0 {objects.Length+1}\n0000000000 65535 f \n"); foreach(var offset in offsets.Skip(1)) writer.Write($"{offset:0000000000} 00000 n \n"); writer.Write($"trailer << /Size {objects.Length+1} /Root 1 0 R >>\nstartxref\n{start}\n%%EOF");writer.Flush();return stream.ToArray();
    }
    private static string ToAscii(string? value) => new string((value ?? "").Normalize(NormalizationForm.FormD).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && c < 128).ToArray());
    private static string Escape(string value) => value.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
}
