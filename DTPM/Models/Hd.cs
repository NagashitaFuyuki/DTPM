using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Hd
{
    public int Id { get; set; }

    public string SoHd { get; set; } = null!;

    public DateTime NgayLap { get; set; }

    public decimal TongTien { get; set; }

    public int IdTkhoan { get; set; }

    public int? IdDon { get; set; }

    public virtual ICollection<Cthd> Cthds { get; set; } = new List<Cthd>();

    public virtual Don? IdDonNavigation { get; set; }

    public virtual Tkhoan IdTkhoanNavigation { get; set; } = null!;
}
