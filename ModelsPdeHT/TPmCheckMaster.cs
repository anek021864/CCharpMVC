using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TPmCheckMaster
{
    public string JigCode { get; set; } = null!;

    public string CriteriaId { get; set; } = null!;

    public string? WorkingTime { get; set; }

    public string Rev { get; set; } = null!;

    public string? CriteriaNameRef { get; set; }

    public string? CriteriaSpecRef { get; set; }

    public string? Picture { get; set; }

    public string? ReqAttachFile { get; set; }

    public string? SpecSheetFile { get; set; }
}
