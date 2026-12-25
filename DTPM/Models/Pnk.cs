using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Pnk
{
    public int Id { get; set; }

    public string MaPnk { get; set; } = null!;

    public DateOnly NgayNhap { get; set; }

    public int IdTkhoan { get; set; }

    public virtual ICollection<Ctpnk> Ctpnks { get; set; } = new List<Ctpnk>();

    public virtual Tkhoan IdTkhoanNavigation { get; set; } = null!;
}
