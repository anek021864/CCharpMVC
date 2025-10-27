using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class DocumentApproval
{
    public string JigCode { get; set; } = null!;

    public string FlowId { get; set; } = null!;

    public string? ApproveBy { get; set; }

    public string? ApproveDate { get; set; }

    public string? Remark { get; set; }

    public string DocCategoryId { get; set; } = null!;
}
