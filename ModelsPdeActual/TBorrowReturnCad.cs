using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TBorrowReturnCad
{
    public string BrId { get; set; } = null!;

    public string? InputDate { get; set; }

    public string? BrReason { get; set; }

    public string? Itasset { get; set; }

    public string? BrName { get; set; }

    public string? Dept { get; set; }

    public string? CodeDelete { get; set; }

    public string? BrDate { get; set; }

    public string? BrStartTime { get; set; }

    public string? BrFinishTime { get; set; }

    public string? Tell { get; set; }
}
