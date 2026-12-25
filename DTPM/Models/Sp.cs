using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Sp
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Note { get; set; }

    public decimal GiaBan { get; set; }

    public int Soluong { get; set; }

    public int TgBh { get; set; }

    public string? Url { get; set; }

    public string? MaSp { get; set; }

    public int IdLoaiSp { get; set; }

    public int IdBrand { get; set; }

    public virtual ICollection<Ctdon> Ctdons { get; set; } = new List<Ctdon>();

    public virtual ICollection<Ctgiohang> Ctgiohangs { get; set; } = new List<Ctgiohang>();

    public virtual ICollection<Cthd> Cthds { get; set; } = new List<Cthd>();

    public virtual ICollection<Ctpnk> Ctpnks { get; set; } = new List<Ctpnk>();

    public virtual Thieu IdBrandNavigation { get; set; } = null!;

    public virtual Loaisp IdLoaiSpNavigation { get; set; } = null!;

    public virtual Linhkien? Linhkien { get; set; }

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<Spcuthe> Spcuthes { get; set; } = new List<Spcuthe>();

    public virtual ICollection<Spdt> Spdts { get; set; } = new List<Spdt>();

    public virtual ICollection<Yeuthich> Yeuthiches { get; set; } = new List<Yeuthich>();
}
