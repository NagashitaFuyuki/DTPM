using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Cthd
{
    public int Id { get; set; }

    public string? SerialN { get; set; }

    public int Soluong { get; set; }

    public decimal Gia { get; set; }

    public int IdHd { get; set; }

    public int? IdSp { get; set; }

    public int? IdPccauhinh { get; set; }

    public virtual ICollection<CthdSpcuthe> CthdSpcuthes { get; set; } = new List<CthdSpcuthe>();

    public virtual Hd IdHdNavigation { get; set; } = null!;

    public virtual Pccauhinh? IdPccauhinhNavigation { get; set; }

    public virtual Sp? IdSpNavigation { get; set; }

    public virtual Spcuthe? SerialNNavigation { get; set; }
}
