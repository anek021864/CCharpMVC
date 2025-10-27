using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TSoftwareChecker
{
    public string CheckerId { get; set; } = null!;

    public string? CheckerName { get; set; }

    public DateTime? DateAdd { get; set; }

    public string? Remark { get; set; }
}
