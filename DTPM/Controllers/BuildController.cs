using DTPM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DTPM.Controllers;

public class BuildController(DtpmContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string cpuBrand = "Intel", int? cpuGen = null,
        string gpuBrand = "NVIDIA", string? gpuFamily = null,
        int? cpuId = null, int? gpuId = null,
        int? mainId = null, int? ramId = null,
        int? ssdId = null, int? hddId = null)
    {
        cpuBrand = cpuBrand.Equals("AMD", StringComparison.OrdinalIgnoreCase) ? "AMD" : "Intel";
        gpuBrand = gpuBrand.Equals("AMD", StringComparison.OrdinalIgnoreCase) ? "AMD" : "NVIDIA";

        // ── CPU ──
        var allCpus = await context.Cpus
            .Include(x => x.IdNavigation).ThenInclude(x => x.IdNavigation)
            .Where(x => x.IdNavigation.HangSx == cpuBrand && x.IdNavigation.IdNavigation.Soluong > 0)
            .ToListAsync();
        var generations = allCpus.Select(x => x.Gen).Distinct().OrderDescending().ToList();
        var selectedGen = cpuGen is not null && generations.Contains(cpuGen.Value) ? cpuGen.Value : generations.FirstOrDefault();
        var cpus = allCpus.Where(x => x.Gen == selectedGen).OrderBy(x => x.DongChip).ThenBy(x => x.ModelSo).ToList();
        var selectedCpu = cpus.FirstOrDefault(x => x.Id == cpuId) ?? cpus.FirstOrDefault();

        // ── GPU ──
        var allGpus = await context.Gpus
            .Include(x => x.IdNavigation).ThenInclude(x => x.IdNavigation)
            .Where(x => x.HangChip == gpuBrand && x.IdNavigation.IdNavigation.Soluong > 0)
            .ToListAsync();
        var families = allGpus.Select(GpuFamily).Distinct().OrderByDescending(x => x).ToList();
        var selectedFamily = !string.IsNullOrWhiteSpace(gpuFamily) && families.Contains(gpuFamily) ? gpuFamily : families.FirstOrDefault();
        var gpus = allGpus.Where(x => GpuFamily(x) == selectedFamily).OrderBy(x => x.Series).ThenBy(x => x.HauTo).ToList();
        var selectedGpu = gpus.FirstOrDefault(x => x.Id == gpuId) ?? gpus.FirstOrDefault();

        // ── Mainboard (theo socket CPU) ──
        var mains = selectedCpu is null ? [] : await context.Mains
            .Include(x => x.IdNavigation).ThenInclude(x => x.IdNavigation)
            .Where(x => x.Socket == selectedCpu.Socket && x.IdNavigation.IdNavigation.Soluong > 0
                && (x.Chipset.StartsWith("B") || x.Chipset.StartsWith("H") || x.Chipset.StartsWith("Z")))
            .OrderBy(x => x.Chipset).ToListAsync();
        var selectedMain = mains.FirstOrDefault(x => x.Id == mainId) ?? mains.FirstOrDefault();

        // ── RAM (theo loại RAM của main) ──
        var rams = selectedMain is null ? [] : await context.Rams
            .Include(x => x.IdNavigation).ThenInclude(x => x.IdNavigation)
            .Where(x => x.Loai == selectedMain.LoaiRam && x.IdNavigation.IdNavigation.Soluong > 0)
            .OrderBy(x => x.DungLuong).ThenBy(x => x.Bus).ToListAsync();
        var selectedRam = rams.FirstOrDefault(x => x.Id == ramId) ?? rams.FirstOrDefault();

        // ── SSD (bắt buộc) ──
        var ssds = await context.Ssds
            .Include(x => x.IdNavigation).ThenInclude(x => x.IdNavigation)
            .Where(x => x.IdNavigation.IdNavigation.Soluong > 0)
            .OrderBy(x => x.DungLuong).ToListAsync();
        var selectedSsd = ssds.FirstOrDefault(x => x.Id == ssdId) ?? ssds.FirstOrDefault();

        // ── HDD (tùy chọn) ──
        var hdds = await context.Hdds
            .Include(x => x.IdNavigation).ThenInclude(x => x.IdNavigation)
            .Where(x => x.IdNavigation.IdNavigation.Soluong > 0)
            .OrderBy(x => x.DungLuong).ToListAsync();
        var selectedHdd = hdds.FirstOrDefault(x => x.Id == hddId);

        // ── Auto-pick: PSU / Cooler / Case / Fan theo cấu hình ──
        var autoIds = new List<int>(); // Sp.Id của các món auto
        if (selectedCpu is not null && selectedGpu is not null)
        {
            // PSU: wattage >= CPU_TDP + GPU_TDP + 100W buffer, lấy nhỏ nhất thỏa
            int minWatt = selectedCpu.Tdp + selectedGpu.CongSuatTdp + 100;
            var allPsus = await context.Psus
                .Include(x => x.IdNavigation).ThenInclude(x => x.IdNavigation)
                .Where(x => x.IdNavigation.IdNavigation.Soluong > 0)
                .OrderBy(x => x.CongSuat).ToListAsync();
            var psu = allPsus.FirstOrDefault(x => x.CongSuat >= minWatt) ?? allPsus.LastOrDefault();
            if (psu is not null) autoIds.Add(psu.IdNavigation.Id);

            // Cooler: hỗ trợ socket CPU, tản nước nếu TDP >= 125W
            var allCoolers = await context.Coolers
                .Include(x => x.IdNavigation).ThenInclude(x => x.IdNavigation)
                .Where(x => x.IdNavigation.IdNavigation.Soluong > 0 && x.SocketHoTro.Contains(selectedCpu.Socket))
                .OrderBy(x => x.KichThuoc).ToListAsync();
            if (allCoolers.Count == 0)
                allCoolers = await context.Coolers
                    .Include(x => x.IdNavigation).ThenInclude(x => x.IdNavigation)
                    .Where(x => x.IdNavigation.IdNavigation.Soluong > 0)
                    .OrderBy(x => x.KichThuoc).ToListAsync();
            var cooler = selectedCpu.Tdp >= 125
                ? allCoolers.FirstOrDefault(x => x.Loai.Contains("nước", StringComparison.OrdinalIgnoreCase))
                    ?? allCoolers.OrderByDescending(x => x.KichThuoc).FirstOrDefault()
                : allCoolers.FirstOrDefault(x => !x.Loai.Contains("nước", StringComparison.OrdinalIgnoreCase))
                    ?? allCoolers.FirstOrDefault();
            if (cooler is not null) autoIds.Add(cooler.IdNavigation.Id);

            // Case: chứa được GPU (GputoiDa >= GpuLength), ưu tiên ATX
            var allCases = await context.Cases
                .Include(x => x.IdNavigation).ThenInclude(x => x.IdNavigation)
                .Where(x => x.IdNavigation.IdNavigation.Soluong > 0 && x.GputoiDa >= selectedGpu.ChieuDai)
                .OrderBy(x => x.IdNavigation.IdNavigation.GiaBan).ToListAsync();
            if (allCases.Count == 0)
                allCases = await context.Cases
                    .Include(x => x.IdNavigation).ThenInclude(x => x.IdNavigation)
                    .Where(x => x.IdNavigation.IdNavigation.Soluong > 0)
                    .OrderBy(x => x.IdNavigation.IdNavigation.GiaBan).ToListAsync();
            var pickedCase = allCases.FirstOrDefault(x => x.KichThuoc.Contains("ATX", StringComparison.OrdinalIgnoreCase))
                ?? allCases.FirstOrDefault();
            if (pickedCase is not null) autoIds.Add(pickedCase.IdNavigation.Id);

            // Fan: rẻ nhất còn hàng
            var fan = await context.Fans
                .Include(x => x.IdNavigation).ThenInclude(x => x.IdNavigation)
                .Where(x => x.IdNavigation.IdNavigation.Soluong > 0)
                .OrderBy(x => x.IdNavigation.IdNavigation.GiaBan)
                .FirstOrDefaultAsync();
            if (fan is not null) autoIds.Add(fan.IdNavigation.Id);
        }

        // Load lại AutoParts với Include IdLoaiSpNavigation để hiển thị tên loại
        var autoParts = autoIds.Count == 0 ? [] :
            await context.Sps.Include(x => x.IdLoaiSpNavigation)
                .Where(x => autoIds.Contains(x.Id)).ToListAsync();
        // giữ đúng thứ tự PSU → Cooler → Case → Fan
        autoParts = [.. autoIds.Select(id => autoParts.FirstOrDefault(x => x.Id == id)).Where(x => x is not null).Cast<Sp>()];

        // ── Tổng tiền ──
        var userSpIds = new[] { selectedCpu?.IdNavigation.Id, selectedGpu?.IdNavigation.Id,
                selectedMain?.IdNavigation.Id, selectedRam?.IdNavigation.Id,
                selectedSsd?.IdNavigation.Id, selectedHdd?.IdNavigation.Id }
            .Where(id => id is not null).Select(id => id!.Value).ToList();
        var userTotal = userSpIds.Count == 0 ? 0m :
            await context.Sps.Where(x => userSpIds.Contains(x.Id)).SumAsync(x => x.GiaBan);
        var total = userTotal + autoParts.Sum(x => x.GiaBan);

        bool hasPreview = selectedCpu is not null && selectedGpu is not null
            && selectedMain is not null && selectedRam is not null;

        return View(new PcBuilderViewModel
        {
            CpuBrand = cpuBrand, GpuBrand = gpuBrand, CpuGen = selectedGen, GpuFamily = selectedFamily,
            CpuId = selectedCpu?.Id, GpuId = selectedGpu?.Id, MainId = selectedMain?.Id, RamId = selectedRam?.Id,
            SsdId = selectedSsd?.Id, HddId = selectedHdd?.Id,
            Cpus = cpus, Gpus = gpus, Mains = mains, Rams = rams, Ssds = ssds, Hdds = hdds,
            CpuGenerations = generations, GpuFamilies = families,
            AutoParts = autoParts, Total = total, HasPreview = hasPreview
        });
    }

    private static string GpuFamily(Gpu gpu) =>
        string.Join(" ", gpu.Series.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2));
}
