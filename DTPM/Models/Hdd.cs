using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Hdd
{
    public int Id { get; set; }

    public int DungLuong { get; set; }

    public int TocDoQuay { get; set; }

    public string PhienBan { get; set; } = null!;

    public virtual Linhkien IdNavigation { get; set; } = null!;

    public virtual ICollection<Pccauhinh> Pccauhinhs { get; set; } = new List<Pccauhinh>();
}
