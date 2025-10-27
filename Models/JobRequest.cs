using System;
using System.Collections.Generic;

namespace JobRequestTDM.Models;

public partial class JobRequest
{
    public string JobNumber { get; set; } = null!;

    public string? OrderId { get; set; }

    public string? JobType { get; set; }

    public string? Classify { get; set; }

    public string? Wcrequest { get; set; }

    public string? AccountCode { get; set; }

    public string? Subledger { get; set; }

    public string? BudgetCode { get; set; }

    public string? ChargeWc { get; set; }

    public string? Place { get; set; }

    public string? ContactPers { get; set; }

    public string? Tel { get; set; }

    public string? UseFor { get; set; }

    public string? Objective { get; set; }

    public string? Model { get; set; }

    public string? PartName { get; set; }

    public string? PartNo { get; set; }

    public string? Qty { get; set; }

    public string? Unit { get; set; }

    public string? UnitPrice { get; set; }

    public string? Amount { get; set; }

    public string? PriceOf { get; set; }

    public string? Model3D { get; set; }

    public string? DeliveryDate { get; set; }

    public string? DeliveryDateRemark { get; set; }

    public string? Memo { get; set; }

    public string? ProductType { get; set; }

    public string? ProductDetail { get; set; }

    public string? ProductFunction { get; set; }

    public string? ProductFunctionStep { get; set; }

    public string? Urgent { get; set; }

    public string? UrgentRemark { get; set; }

    public string? AbilityAdjustment { get; set; }

    public string? AbilityAdjustmentRemark { get; set; }

    public string? TargetCost { get; set; }

    public string? VariableCost { get; set; }

    public string? ProcessCost { get; set; }

    public string? TotalCost { get; set; }

    public string? Vstarget { get; set; }

    public string? Ratio { get; set; }

    public string? Result { get; set; }

    public string? JigType { get; set; }

    public string? RequesterAccept { get; set; }

    public string? OrderNo { get; set; }

    public string? IssueDate { get; set; }

    public string? CompleteDate { get; set; }

    public string? CurrentStatusId { get; set; }

    public string? EstDueDate { get; set; }

    public string? Deliverydatetdm { get; set; }

    public string? Status { get; set; }

    public string? Remarkdue { get; set; }

    public string? JigTypeRemark { get; set; }

    public string? RemarkReturn { get; set; }

    public string? Psrecheck { get; set; }

    public string? DueOn { get; set; }

    public string? RequesterAcceptReason { get; set; }

    public string? DesignCost { get; set; }

    public string? ApproveNext { get; set; }

    public string? PhoneFrom { get; set; }

    public string? PhoneTo { get; set; }

    public string? PhoneDate { get; set; }

    public string? EvidencePhone { get; set; }
}
