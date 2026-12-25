using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Ctgiohang
{
    public int Id { get; set; }

    public int IdGiohang { get; set; }

    public int? IdSp { get; set; }

    public int? IdPccauhinh { get; set; }

    public int Soluong { get; set; }

    public virtual Giohang IdGiohangNavigation { get; set; } = null!;

    public virtual Pccauhinh? IdPccauhinhNavigation { get; set; }

    public virtual Sp? IdSpNavigation { get; set; }
}
