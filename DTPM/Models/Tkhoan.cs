using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Tkhoan
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string LoaiTk { get; set; } = null!;

    public virtual ICollection<Don> Dons { get; set; } = new List<Don>();

    public virtual Giohang? Giohang { get; set; }

    public virtual ICollection<Hd> Hds { get; set; } = new List<Hd>();

    public virtual ICollection<Pccauhinh> Pccauhinhs { get; set; } = new List<Pccauhinh>();

    public virtual ICollection<Pnk> Pnks { get; set; } = new List<Pnk>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<Yeuthich> Yeuthiches { get; set; } = new List<Yeuthich>();
}
