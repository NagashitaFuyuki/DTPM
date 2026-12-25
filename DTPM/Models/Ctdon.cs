using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Ctdon
{
    public int Id { get; set; }

    public int Soluong { get; set; }

    public decimal Gia { get; set; }

    public int IdDon { get; set; }

    public int? IdSp { get; set; }

    public int? IdPccauhinh { get; set; }

    public virtual Don IdDonNavigation { get; set; } = null!;

    public virtual Pccauhinh? IdPccauhinhNavigation { get; set; }

    public virtual Sp? IdSpNavigation { get; set; }
}
