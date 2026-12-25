using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class VwPccauHinh
{
    public int Id { get; set; }

    public string MaPc { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? ThuongHieu { get; set; }

    public decimal TongTien { get; set; }

    public bool? ConHang { get; set; }

    public string Cpu { get; set; } = null!;

    public string Gpu { get; set; } = null!;

    public string Mainboard { get; set; } = null!;

    public string Ram { get; set; } = null!;

    public string Ssd { get; set; } = null!;

    public string? Hdd { get; set; }

    public string Nguon { get; set; } = null!;

    public string TanNhiet { get; set; } = null!;

    public string VoCase { get; set; } = null!;

    public string Quat { get; set; } = null!;
}
