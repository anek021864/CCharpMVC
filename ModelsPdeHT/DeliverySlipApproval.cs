using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class DeliverySlipApproval
{
    public string IssueNo { get; set; } = null!;

    public string StatusId { get; set; } = null!;

    public string? UserId { get; set; }

    public string? ApproveDate { get; set; }

    public string? Remark { get; set; }
}
