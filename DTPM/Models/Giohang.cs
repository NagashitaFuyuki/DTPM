using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Giohang
{
    public int Id { get; set; }

    public int IdTkhoan { get; set; }

    public DateTime NgayCapNhat { get; set; }

    public virtual ICollection<Ctgiohang> Ctgiohangs { get; set; } = new List<Ctgiohang>();

    public virtual Tkhoan IdTkhoanNavigation { get; set; } = null!;
}
