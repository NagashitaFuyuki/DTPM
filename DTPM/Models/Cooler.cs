using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Cooler
{
    public int Id { get; set; }

    public string Loai { get; set; } = null!;

    public int KichThuoc { get; set; }

    public string SocketHoTro { get; set; } = null!;

    public string PhienBan { get; set; } = null!;

    public virtual Linhkien IdNavigation { get; set; } = null!;

    public virtual ICollection<Pccauhinh> Pccauhinhs { get; set; } = new List<Pccauhinh>();
}
