using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Don
{
    public int Id { get; set; }

    public string MaDon { get; set; } = null!;

    public DateTime NgayGio { get; set; }

    public string TrangThai { get; set; } = null!;

    public string PhuongThucTt { get; set; } = null!;

    public string? DiaChiGiaoHang { get; set; }

    public int IdTkhoan { get; set; }

    public virtual ICollection<Ctdon> Ctdons { get; set; } = new List<Ctdon>();

    public virtual Hd? Hd { get; set; }

    public virtual Tkhoan IdTkhoanNavigation { get; set; } = null!;
}
