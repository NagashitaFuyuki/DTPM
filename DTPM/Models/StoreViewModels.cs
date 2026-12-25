using System.ComponentModel.DataAnnotations;

namespace DTPM.Models;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Nhập tên đăng nhập.")] public string Username { get; set; } = "";
    [Required(ErrorMessage = "Nhập mật khẩu.")] [DataType(DataType.Password)] public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}

public sealed class RegisterViewModel
{
    [Required, StringLength(50, MinimumLength = 3)] public string Username { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 6)] [DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận chưa khớp.")] [DataType(DataType.Password)] public string ConfirmPassword { get; set; } = "";
}

public sealed class PcBuilderViewModel
{
    public string CpuBrand { get; set; } = "Intel";
    public string GpuBrand { get; set; } = "NVIDIA";
    public int? CpuGen { get; set; }
    public string? GpuFamily { get; set; }
    public int? CpuId { get; set; }
    public int? GpuId { get; set; }
    public int? MainId { get; set; }
    public int? RamId { get; set; }
    public int? SsdId { get; set; }
    public int? HddId { get; set; }
    public string CpuTier { get; set; } = "i5";
    public string CpuSuffix { get; set; } = "F";
    public string GpuTier { get; set; } = "5070";
    public string GpuSuffix { get; set; } = "None";
    public string MainChipset { get; set; } = "B";
    public List<Cpu> Cpus { get; init; } = [];
    public List<Gpu> Gpus { get; init; } = [];
    public List<Main> Mains { get; init; } = [];
    public List<Ram> Rams { get; init; } = [];
    public List<Ssd> Ssds { get; init; } = [];
    public List<Hdd> Hdds { get; init; } = [];
    public List<int> CpuGenerations { get; init; } = [];
    public List<string> GpuFamilies { get; init; } = [];
    // Linh kiện auto-pick: PSU, Cooler, Case, Fan
    public List<Sp> AutoParts { get; init; } = [];
    public decimal Total { get; init; }
    public bool HasPreview { get; init; }
}

public sealed record CartLine(string Name, decimal Price, int Quantity, string Type, List<int>? ProductIds = null);

public sealed class CheckoutViewModel
{
    [Required(ErrorMessage = "Nhập địa chỉ giao hàng.")]
    public string ShippingAddress { get; set; } = "";
    public List<CartLine> Lines { get; set; } = [];
}

public sealed class ProductCatalogViewModel
{
    public List<Sp> Products { get; init; } = [];
    public List<Loaisp> Categories { get; init; } = [];
    public string? SelectedCategory { get; init; }
    public string? Search { get; init; }
    public List<Loaidt> FeatureGroups { get; init; } = [];
    public int[] SelectedFeatureIds { get; init; } = [];
}

public sealed class AccountEditorViewModel
{
    [Required, StringLength(50, MinimumLength = 3)] public string Username { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 6)] [DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required] public string Role { get; set; } = "KhachHang";
}

public sealed class AdminDashboardViewModel
{
    public int ProductCount { get; init; }
    public int PendingOrders { get; init; }
    public int CustomerCount { get; init; }
    public decimal MonthlyRevenue { get; init; }
    public List<Sp> RecentProducts { get; init; } = [];
}

public sealed class ProductEditorViewModel
{
    public int? Id { get; set; }
    [Required] public string Name { get; set; } = "";
    public string? Note { get; set; }
    [Range(0, double.MaxValue)] public decimal Price { get; set; }
    [Range(1, 120)] public int WarrantyMonths { get; set; } = 12;
    [Required] public int CategoryId { get; set; }
    [Required] public int BrandId { get; set; }
    [Range(0, 10000)] public int Quantity { get; set; }
    public string Serials { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string? ChipBrand { get; set; }
    public string? Series { get; set; }
    public string? Suffix { get; set; }
    public int Generation { get; set; }
    public string? ModelNumber { get; set; }
    public string? Socket { get; set; }
    public int Cores { get; set; }
    public int Threads { get; set; }
    public int Tdp { get; set; }
    public int Capacity { get; set; }
    public string? MemoryType { get; set; }
    public int Bus { get; set; }
    public int StickCount { get; set; }
    public string? FormFactor { get; set; }
    public string? RamType { get; set; }
    public int ReadSpeed { get; set; }
    public int Rpm { get; set; }
    public string StorageKind { get; set; } = "SSD";
    public int Wattage { get; set; }
    public string? Certification { get; set; }
    public bool Modular { get; set; }
    public int Size { get; set; }
    public string? Color { get; set; }
    public int MaxGpuLength { get; set; }
    public int GpuLength { get; set; }
    public int FanCount { get; set; }
    public bool HasLed { get; set; }
    public string? Version { get; set; }
    public List<Loaisp> Categories { get; set; } = [];
    public List<Thieu> Brands { get; set; } = [];
}
