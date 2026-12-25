using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Psu
{
    public int Id { get; set; }

    public int CongSuat { get; set; }

    public string ChungNhan { get; set; } = null!;

    public bool Modular { get; set; }

    public string PhienBan { get; set; } = null!;

    public virtual Linhkien IdNavigation { get; set; } = null!;

    public virtual ICollection<Pccauhinh> Pccauhinhs { get; set; } = new List<Pccauhinh>();
}
