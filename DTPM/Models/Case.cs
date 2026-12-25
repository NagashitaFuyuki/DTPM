using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Case
{
    public int Id { get; set; }

    public string KichThuoc { get; set; } = null!;

    public string MauSac { get; set; } = null!;

    public int GputoiDa { get; set; }

    public string PhienBan { get; set; } = null!;

    public virtual Linhkien IdNavigation { get; set; } = null!;

    public virtual ICollection<Pccauhinh> Pccauhinhs { get; set; } = new List<Pccauhinh>();
}
