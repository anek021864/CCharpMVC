using System;
using System.Collections.Generic;

namespace JobRequestTDM.Models;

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

    public string? CostDifStatus { get; set; }

    public string? TotalAmount { get; set; }

    public string? PayWc { get; set; }

    public string? AccountCode { get; set; }

    public string? BudgetCode { get; set; }

    public string? Subledger { get; set; }
}
