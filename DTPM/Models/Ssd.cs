using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Ssd
{
    public int Id { get; set; }

    public int DungLuong { get; set; }

    public string Loai { get; set; } = null!;

    public int TocDoDoc { get; set; }

    public string PhienBan { get; set; } = null!;

    public virtual Linhkien IdNavigation { get; set; } = null!;

    public virtual ICollection<Pccauhinh> Pccauhinhs { get; set; } = new List<Pccauhinh>();
}
