using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class T1problemCoversheet
{
    public string No { get; set; } = null!;

    public string? DateProblem { get; set; }

    public string? Model { get; set; }

    public string? PhaseMtMp { get; set; }

    public string? RankJig { get; set; }

    public string? Problem { get; set; }

    public string? JigToolCode { get; set; }

    public string? ProblemType { get; set; }

    public string? Cause { get; set; }

    public string? PermanentAction { get; set; }

    public string? Schedule { get; set; }

    public string EmpNo { get; set; } = null!;

    public string? LinkFile { get; set; }

    public string? ToolKeyName { get; set; }

    public string? ProblemKeyName { get; set; }

    public string? Place { get; set; }

    public string? JigToolName { get; set; }

    public string? TempAction { get; set; }

    public string? Noise { get; set; }

    public string? StockId { get; set; }

    public virtual T1problemUser EmpNoNavigation { get; set; } = null!;
}
