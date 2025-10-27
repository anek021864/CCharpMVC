using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsTdm;

public partial class DeliverySlip
{
    public string IssueNo { get; set; } = null!;

    public string? IssueDate { get; set; }

    public string? Division { get; set; }

    public string? DivContactName { get; set; }

    public string? Attention { get; set; }

    public string? AttentionContactName { get; set; }

    public string? JobNumber { get; set; }

    public string? OrderNumber { get; set; }

    public string? InspectionResult { get; set; }

    public string? Remark { get; set; }

    public string? CurrentStatusId { get; set; }

    public string? IssueDelivery { get; set; }

    public string? UnitPriceTdm { get; set; }

    public string? AmountTdm { get; set; }

    public string? ReasonCostDif { get; set; }
}
