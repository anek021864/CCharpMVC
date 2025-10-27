using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TPmScheduleCover
{
    public string ScheduleId { get; set; } = null!;

    public string? Year { get; set; }

    public string? Model { get; set; }

    public string? UserDept { get; set; }

    public string? PrepareBy { get; set; }

    public string? PrepareDate { get; set; }

    public string? CheckBy { get; set; }

    public string? CheckDate { get; set; }

    public string? ApproveBy { get; set; }

    public string? ApproveDate { get; set; }

    public string? Status { get; set; }
}
