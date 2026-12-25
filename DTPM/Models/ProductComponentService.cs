using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DTPM.Models;

public static class ProductComponentService
{
    public static async Task ApplyAsync(DtpmContext context, Sp product, ProductEditorViewModel model)
    {
        var category = (await context.Loaisps.FindAsync(product.IdLoaiSp))?.Name ?? "";
        var type = GetType(category);
        if (type is null) return;
        var component = await context.Linhkiens.FindAsync(product.Id);
        if (component is null) { component = new Linhkien { Id = product.Id, MaLk = $"LK-{product.Id:D8}", HangSx = (await context.Thieus.FindAsync(product.IdBrand))?.Name ?? "Khác" }; context.Linhkiens.Add(component); }
        else component.HangSx = (await context.Thieus.FindAsync(product.IdBrand))?.Name ?? component.HangSx;
        await context.SaveChangesAsync();

        switch (type)
        {
            case "CPU": await Upsert(context.Cpus, new Cpu { Id = product.Id, DongChip = Need(model.ChipBrand, "Dòng chip"), Gen = Positive(model.Generation, "Thế hệ"), ModelSo = Need(model.ModelNumber, "Mã CPU"), HauTo = Need(model.Suffix, "Hậu tố CPU"), Socket = Need(model.Socket, "Socket"), SoNhan = Positive(model.Cores, "Số nhân"), SoThread = Positive(model.Threads, "Số luồng"), Tdp = Positive(model.Tdp, "TDP") }); break;
            case "GPU": await Upsert(context.Gpus, new Gpu { Id = product.Id, HangChip = Need(model.ChipBrand, "Hãng chip"), Series = Need(model.Series, "Series GPU"), HauTo = Need(model.Suffix, "Hậu tố GPU"), Vram = Positive(model.Capacity, "VRAM"), ChuanBoNho = Need(model.MemoryType, "Chuẩn bộ nhớ"), CongSuatTdp = Positive(model.Tdp, "TDP"), ChieuDai = Positive(model.GpuLength, "Chiều dài GPU"), PhienBan = Need(model.Version, "Phiên bản") }); break;
            case "RAM": await Upsert(context.Rams, new Ram { Id = product.Id, DungLuong = Positive(model.Capacity, "Dung lượng RAM"), Loai = Need(model.MemoryType, "Loại RAM"), Bus = Positive(model.Bus, "Bus RAM"), SoThanh = Positive(model.StickCount, "Số thanh RAM"), PhienBan = Need(model.Version, "Phiên bản") }); break;
            case "MAIN": await Upsert(context.Mains, new Main { Id = product.Id, Chipset = Need(model.Series, "Chipset"), Socket = Need(model.Socket, "Socket"), KichThuoc = Need(model.FormFactor, "Kích thước main"), LoaiRam = Need(model.RamType, "Loại RAM hỗ trợ"), PhienBan = Need(model.Version, "Phiên bản") }); break;
            case "STORAGE" when model.StorageKind == "HDD": await Upsert(context.Hdds, new Hdd { Id = product.Id, DungLuong = Positive(model.Capacity, "Dung lượng HDD"), TocDoQuay = Positive(model.Rpm, "Tốc độ quay"), PhienBan = Need(model.Version, "Phiên bản") }); break;
            case "STORAGE": await Upsert(context.Ssds, new Ssd { Id = product.Id, DungLuong = Positive(model.Capacity, "Dung lượng SSD"), Loai = Need(model.MemoryType, "Loại SSD"), TocDoDoc = Positive(model.ReadSpeed, "Tốc độ đọc"), PhienBan = Need(model.Version, "Phiên bản") }); break;
            case "PSU": await Upsert(context.Psus, new Psu { Id = product.Id, CongSuat = Positive(model.Wattage, "Công suất nguồn"), ChungNhan = Need(model.Certification, "Chứng nhận nguồn"), Modular = model.Modular, PhienBan = Need(model.Version, "Phiên bản") }); break;
            case "COOLER": await Upsert(context.Coolers, new Cooler { Id = product.Id, Loai = Need(model.MemoryType, "Loại tản nhiệt"), KichThuoc = Positive(model.Size, "Kích thước tản nhiệt"), SocketHoTro = Need(model.Socket, "Socket hỗ trợ"), PhienBan = Need(model.Version, "Phiên bản") }); break;
            case "CASE": await Upsert(context.Cases, new Case { Id = product.Id, KichThuoc = Need(model.FormFactor, "Kích thước case"), MauSac = Need(model.Color, "Màu sắc"), GputoiDa = Positive(model.MaxGpuLength, "GPU tối đa"), PhienBan = Need(model.Version, "Phiên bản") }); break;
            case "FAN": await Upsert(context.Fans, new Fan { Id = product.Id, KichThuoc = Positive(model.Size, "Kích thước quạt"), SoLuong = Positive(model.FanCount, "Số lượng quạt"), CoLed = model.HasLed, PhienBan = Need(model.Version, "Phiên bản") }); break;
        }
        await context.SaveChangesAsync();
    }

    public static string? GetType(string category) => category switch { var n when n.Contains("CPU", StringComparison.OrdinalIgnoreCase) => "CPU", var n when n.Contains("VGA", StringComparison.OrdinalIgnoreCase) => "GPU", var n when n == "RAM" => "RAM", var n when n.Contains("Mainboard", StringComparison.OrdinalIgnoreCase) => "MAIN", var n when n.Contains("Ổ cứng", StringComparison.OrdinalIgnoreCase) => "STORAGE", var n when n == "Nguồn" => "PSU", var n when n.Contains("Tản nhiệt", StringComparison.OrdinalIgnoreCase) => "COOLER", var n when n.Contains("Vỏ máy", StringComparison.OrdinalIgnoreCase) => "CASE", var n when n.Contains("Quạt", StringComparison.OrdinalIgnoreCase) => "FAN", _ => null };
    public static async Task HydrateAsync(DtpmContext context, ProductEditorViewModel model)
    {
        if (model.Id is null) return;
        var category = (await context.Loaisps.FindAsync(model.CategoryId))?.Name ?? "";
        switch (GetType(category))
        {
            case "CPU": var cpu = await context.Cpus.FindAsync(model.Id.Value); if (cpu is not null) { model.ChipBrand=cpu.DongChip; model.Generation=cpu.Gen; model.ModelNumber=cpu.ModelSo; model.Suffix=cpu.HauTo; model.Socket=cpu.Socket; model.Cores=cpu.SoNhan; model.Threads=cpu.SoThread; model.Tdp=cpu.Tdp; } break;
            case "GPU": var gpu = await context.Gpus.FindAsync(model.Id.Value); if (gpu is not null) { model.ChipBrand=gpu.HangChip; model.Series=gpu.Series; model.Suffix=gpu.HauTo; model.Capacity=gpu.Vram; model.MemoryType=gpu.ChuanBoNho; model.Tdp=gpu.CongSuatTdp; model.GpuLength=gpu.ChieuDai; model.Version=gpu.PhienBan; } break;
            case "RAM": var ram = await context.Rams.FindAsync(model.Id.Value); if (ram is not null) { model.Capacity=ram.DungLuong; model.MemoryType=ram.Loai; model.Bus=ram.Bus; model.StickCount=ram.SoThanh; model.Version=ram.PhienBan; } break;
            case "MAIN": var main = await context.Mains.FindAsync(model.Id.Value); if (main is not null) { model.Series=main.Chipset; model.Socket=main.Socket; model.FormFactor=main.KichThuoc; model.RamType=main.LoaiRam; model.Version=main.PhienBan; } break;
            case "STORAGE": var ssd = await context.Ssds.FindAsync(model.Id.Value); if (ssd is not null) { model.StorageKind="SSD"; model.Capacity=ssd.DungLuong; model.MemoryType=ssd.Loai; model.ReadSpeed=ssd.TocDoDoc; model.Version=ssd.PhienBan; } else { var hdd=await context.Hdds.FindAsync(model.Id.Value); if(hdd is not null){model.StorageKind="HDD";model.Capacity=hdd.DungLuong;model.Rpm=hdd.TocDoQuay;model.Version=hdd.PhienBan;} } break;
            case "PSU": var psu=await context.Psus.FindAsync(model.Id.Value);if(psu is not null){model.Wattage=psu.CongSuat;model.Certification=psu.ChungNhan;model.Modular=psu.Modular;model.Version=psu.PhienBan;} break;
            case "COOLER": var cooler=await context.Coolers.FindAsync(model.Id.Value);if(cooler is not null){model.MemoryType=cooler.Loai;model.Size=cooler.KichThuoc;model.Socket=cooler.SocketHoTro;model.Version=cooler.PhienBan;} break;
            case "CASE": var @case=await context.Cases.FindAsync(model.Id.Value);if(@case is not null){model.FormFactor=@case.KichThuoc;model.Color=@case.MauSac;model.MaxGpuLength=@case.GputoiDa;model.Version=@case.PhienBan;} break;
            case "FAN": var fan=await context.Fans.FindAsync(model.Id.Value);if(fan is not null){model.Size=fan.KichThuoc;model.FanCount=fan.SoLuong;model.HasLed=fan.CoLed;model.Version=fan.PhienBan;} break;
        }
    }
    private static string Need(string? value, string label) => string.IsNullOrWhiteSpace(value) ? throw new ValidationException($"Nhập {label}.") : value.Trim();
    private static int Positive(int value, string label) => value <= 0 ? throw new ValidationException($"{label} phải lớn hơn 0.") : value;
    private static async Task Upsert<T>(DbSet<T> set, T entity) where T : class
    {
        var id = (int)typeof(T).GetProperty("Id")!.GetValue(entity)!;
        if (await set.FindAsync(id) is null) set.Add(entity); else set.Update(entity);
    }
}
