using System;
using System.Collections.Generic;

namespace DTPM.Models;

public partial class CthdSpcuthe
{
    public int IdCthd { get; set; }

    public string SerialN { get; set; } = null!;

    public virtual Cthd IdCthdNavigation { get; set; } = null!;

    public virtual Spcuthe SerialNNavigation { get; set; } = null!;
}
