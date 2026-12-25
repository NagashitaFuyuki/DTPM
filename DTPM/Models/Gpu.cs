using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Gpu
{
    public int Id { get; set; }

    public string HangChip { get; set; } = null!;

    public string Series { get; set; } = null!;

    public string HauTo { get; set; } = null!;

    public int Vram { get; set; }

    public string ChuanBoNho { get; set; } = null!;

    public int CongSuatTdp { get; set; }

    public int ChieuDai { get; set; }

    public string PhienBan { get; set; } = null!;

    public virtual Linhkien IdNavigation { get; set; } = null!;

    public virtual ICollection<Pccauhinh> Pccauhinhs { get; set; } = new List<Pccauhinh>();
}
