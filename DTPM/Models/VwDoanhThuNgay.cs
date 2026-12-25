using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class VwDoanhThuNgay
{
    public DateOnly? Ngay { get; set; }

    public int? SoHoaDon { get; set; }

    public decimal? DoanhThu { get; set; }
}
