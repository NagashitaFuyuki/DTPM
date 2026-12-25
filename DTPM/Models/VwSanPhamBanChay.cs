using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class VwSanPhamBanChay
{
    public int Id { get; set; }

    public string? MaSp { get; set; }

    public string Name { get; set; } = null!;

    public int? SoLuongBan { get; set; }

    public decimal? DoanhThuQuyDoi { get; set; }
}
