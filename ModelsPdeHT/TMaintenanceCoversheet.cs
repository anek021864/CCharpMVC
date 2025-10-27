using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TMaintenanceCoversheet
{
    public string No { get; set; } = null!;

    public string? DateProblem { get; set; }

    public string? Model { get; set; }

    public string? JigCode { get; set; }

    public string? JigName { get; set; }

    public string? RankJig { get; set; }

    public string? Trouble { get; set; }

    public string? Cause { get; set; }

    public string? TempAction { get; set; }

    public string? PermanentAction { get; set; }

    public string? Schedule { get; set; }

    public string? Empno { get; set; }

    public string? LinkFile { get; set; }

    public string? Place { get; set; }

    public string? Noise { get; set; }

    public string? StockId { get; set; }

    public string? ToolForSearchName { get; set; }

    public string? TroubleForSearchName { get; set; }

    public string? NoFk { get; set; }

    public string? J3Comment { get; set; }

    public string? Form { get; set; }

    public string? CauseDetail { get; set; }

    public string? Cooperated { get; set; }

    public string? TimeUse { get; set; }

    public string? Barcode { get; set; }

    public string? Category { get; set; }

    public string? WiCheck { get; set; }

    public string? DesignCheck { get; set; }

    public string? M1Comment { get; set; }

    public string? DateM1Comment { get; set; }

    public string? DatePrepare { get; set; }

    public string? TimeStartEnd { get; set; }
}
