using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Ram
{
    public int Id { get; set; }

    public int DungLuong { get; set; }

    public string Loai { get; set; } = null!;

    public int Bus { get; set; }

    public int SoThanh { get; set; }

    public string PhienBan { get; set; } = null!;

    public virtual Linhkien IdNavigation { get; set; } = null!;

    public virtual ICollection<Pccauhinh> Pccauhinhs { get; set; } = new List<Pccauhinh>();
}
