using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Cpu
{
    public int Id { get; set; }

    public string DongChip { get; set; } = null!;

    public string HauTo { get; set; } = null!;

    public int Gen { get; set; }

    public string Socket { get; set; } = null!;

    public string ModelSo { get; set; } = null!;

    public int SoNhan { get; set; }

    public int SoThread { get; set; }

    public int Tdp { get; set; }

    public virtual Linhkien IdNavigation { get; set; } = null!;

    public virtual ICollection<Pccauhinh> Pccauhinhs { get; set; } = new List<Pccauhinh>();
}
