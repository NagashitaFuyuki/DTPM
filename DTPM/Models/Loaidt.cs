using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Loaidt
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Datrung> Datrungs { get; set; } = new List<Datrung>();
}
