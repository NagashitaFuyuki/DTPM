using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Linhkien
{
    public int Id { get; set; }

    public string MaLk { get; set; } = null!;

    public string HangSx { get; set; } = null!;

    public virtual Case? Case { get; set; }

    public virtual Cooler? Cooler { get; set; }

    public virtual Cpu? Cpu { get; set; }

    public virtual Fan? Fan { get; set; }

    public virtual Gpu? Gpu { get; set; }

    public virtual Hdd? Hdd { get; set; }

    public virtual Sp IdNavigation { get; set; } = null!;

    public virtual Main? Main { get; set; }

    public virtual Psu? Psu { get; set; }

    public virtual Ram? Ram { get; set; }

    public virtual Ssd? Ssd { get; set; }
}
