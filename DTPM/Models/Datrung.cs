using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Datrung
{
    public int Id { get; set; }

    public int IdLdt { get; set; }

    public int Stt { get; set; }

    public string Name { get; set; } = null!;

    public string? GiaTri { get; set; }

    public virtual Loaidt IdLdtNavigation { get; set; } = null!;

    public virtual ICollection<Spdt> Spdts { get; set; } = new List<Spdt>();
}
