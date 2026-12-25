using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class Spdt
{
    public int Id { get; set; }

    public int IdSp { get; set; }

    public int IdDt { get; set; }

    public string? Note { get; set; }

    public virtual Datrung IdDtNavigation { get; set; } = null!;

    public virtual Sp IdSpNavigation { get; set; } = null!;
}
