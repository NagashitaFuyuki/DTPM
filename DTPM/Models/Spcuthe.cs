using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Spcuthe
{
    public int Id { get; set; }

    public string SerialN { get; set; } = null!;

    public string TrangThai { get; set; } = null!;

    public DateOnly? NgayMua { get; set; }

    public int IdSp { get; set; }

    public int? IdCtpnk { get; set; }

    public virtual Cthd? Cthd { get; set; }

    public virtual CthdSpcuthe? CthdSpcuthe { get; set; }

    public virtual Ctpnk? IdCtpnkNavigation { get; set; }

    public virtual Sp IdSpNavigation { get; set; } = null!;
}
