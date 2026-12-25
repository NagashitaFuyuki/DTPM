using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Loaisp
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Sp> Sps { get; set; } = new List<Sp>();
}
