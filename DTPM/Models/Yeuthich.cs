using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Yeuthich
{
    public int Id { get; set; }

    public int IdTkhoan { get; set; }

    public int IdSp { get; set; }

    public DateTime NgayThem { get; set; }

    public virtual Sp IdSpNavigation { get; set; } = null!;

    public virtual Tkhoan IdTkhoanNavigation { get; set; } = null!;
}
