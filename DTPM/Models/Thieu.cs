using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Thieu
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string LoaiTh { get; set; } = null!;

    public virtual ICollection<Pccauhinh> Pccauhinhs { get; set; } = new List<Pccauhinh>();

    public virtual ICollection<Sp> Sps { get; set; } = new List<Sp>();
}
