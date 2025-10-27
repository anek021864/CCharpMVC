using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TPmRecord
{
    public string Times { get; set; } = null!;

    public string StockId { get; set; } = null!;

    public string JigCode { get; set; } = null!;

    public string CriteriaId { get; set; } = null!;

    public string? Remark { get; set; }

    public string? Result { get; set; }

    public string? Status { get; set; }

    public string? DateCheck { get; set; }

    public string? TimeCheck { get; set; }

    public string? Value { get; set; }

    public string? RecordBy { get; set; }

    public string? Prepare2processBy { get; set; }

    public string? Check2processBy { get; set; }

    public string? Approve2processBy { get; set; }

    public string? Status2process { get; set; }

    public string? Attach2processFile { get; set; }

    public string? Prepare2processDate { get; set; }

    public string? Check2processDate { get; set; }

    public string? Approve2processDate { get; set; }

    public string? AbDefPoin { get; set; }

    public string? Solution { get; set; }

    public string? LatestUpdate { get; set; }
}
