using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Review
{
    public int Id { get; set; }

    public byte Diem { get; set; }

    public string? Danhgia { get; set; }

    public DateTime Ngay { get; set; }

    public int IdTkhoan { get; set; }

    public int IdSp { get; set; }

    public virtual Sp IdSpNavigation { get; set; } = null!;

    public virtual Tkhoan IdTkhoanNavigation { get; set; } = null!;
}
