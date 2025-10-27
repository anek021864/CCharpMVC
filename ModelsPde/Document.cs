using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class Document
{
    public string DocCategoryId { get; set; } = null!;

    public string JigCode { get; set; } = null!;

    public string? Model { get; set; }

    public string? FileOriginal { get; set; }

    public string? FileApprove { get; set; }

    public string? Remark { get; set; }

    public string? Revise { get; set; }

    public string? CurrentStatus { get; set; }

    public string? Dept { get; set; }

    public string? ResultTraining { get; set; }

    public string? FormatNo { get; set; }
}
