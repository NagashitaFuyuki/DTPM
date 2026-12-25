using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Pccauhinh
{
    public int Id { get; set; }

    public string MaPc { get; set; } = null!;

    public string Name { get; set; } = null!;

    public DateTime NgayTao { get; set; }

    public decimal TongTien { get; set; }

    public int? IdTkhoan { get; set; }

    public int? IdThieu { get; set; }

    public int IdCpu { get; set; }

    public int IdGpu { get; set; }

    public int IdMain { get; set; }

    public int IdRam { get; set; }

    public int IdSsd { get; set; }

    public int? IdHdd { get; set; }

    public int IdPsu { get; set; }

    public int IdCooler { get; set; }

    public int IdCase { get; set; }

    public int IdFan { get; set; }

    public virtual ICollection<Ctdon> Ctdons { get; set; } = new List<Ctdon>();

    public virtual ICollection<Ctgiohang> Ctgiohangs { get; set; } = new List<Ctgiohang>();

    public virtual ICollection<Cthd> Cthds { get; set; } = new List<Cthd>();

    public virtual Case IdCaseNavigation { get; set; } = null!;

    public virtual Cooler IdCoolerNavigation { get; set; } = null!;

    public virtual Cpu IdCpuNavigation { get; set; } = null!;

    public virtual Fan IdFanNavigation { get; set; } = null!;

    public virtual Gpu IdGpuNavigation { get; set; } = null!;

    public virtual Hdd? IdHddNavigation { get; set; }

    public virtual Main IdMainNavigation { get; set; } = null!;

    public virtual Psu IdPsuNavigation { get; set; } = null!;

    public virtual Ram IdRamNavigation { get; set; } = null!;

    public virtual Ssd IdSsdNavigation { get; set; } = null!;

    public virtual Thieu? IdThieuNavigation { get; set; }

    public virtual Tkhoan? IdTkhoanNavigation { get; set; }
}
