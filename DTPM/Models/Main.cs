using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Main
{
    public int Id { get; set; }

    public string Chipset { get; set; } = null!;

    public string Socket { get; set; } = null!;

    public string KichThuoc { get; set; } = null!;

    public string LoaiRam { get; set; } = null!;

    public string PhienBan { get; set; } = null!;

    public virtual Linhkien IdNavigation { get; set; } = null!;

    public virtual ICollection<Pccauhinh> Pccauhinhs { get; set; } = new List<Pccauhinh>();
}
