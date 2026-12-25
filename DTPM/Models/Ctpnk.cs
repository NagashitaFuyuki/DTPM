using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Ctpnk
{
    public int Id { get; set; }

    public int Soluong { get; set; }

    public string SerialN { get; set; } = null!;

    public decimal Gia { get; set; }

    public int IdPnk { get; set; }

    public int IdSp { get; set; }

    public virtual Pnk IdPnkNavigation { get; set; } = null!;

    public virtual Sp IdSpNavigation { get; set; } = null!;

    public virtual ICollection<Spcuthe> Spcuthes { get; set; } = new List<Spcuthe>();
}
