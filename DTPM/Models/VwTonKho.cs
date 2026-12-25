using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class VwTonKho
{
    public int Id { get; set; }

    public string? MaSp { get; set; }

    public string Name { get; set; } = null!;

    public int SoLuongTon { get; set; }

    public int? SoSerialTon { get; set; }

    public int? SoSerialDaBan { get; set; }

    public int? SoSerialBaoHanh { get; set; }

    public int? SoSerialLoi { get; set; }

    public int? SoSerialMat { get; set; }
}
