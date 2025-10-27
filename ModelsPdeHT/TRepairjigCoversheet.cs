using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TRepairjigCoversheet
{
    public string RepairId { get; set; } = null!;

    public string? StatusId { get; set; }

    public string? PmInputBy { get; set; }

    public string? DateCoversheet { get; set; }

    public string? TimeCoversheet { get; set; }

    public string? J3PmCheckBy { get; set; }

    public string? DatePmCheck { get; set; }

    public string? TimePmCheck { get; set; }

    public string? MgrPmApproveBy { get; set; }

    public string? DatePmApprove { get; set; }

    public string? TimePmApprove { get; set; }

    public string? MgrPdeApproveBy { get; set; }

    public string? DatePdeApprove { get; set; }

    public string? TimePdeApprove { get; set; }

    public string? ReceiveJigBy { get; set; }

    public string? DateReceive { get; set; }

    public string? TimeReceive { get; set; }

    public string? J3PdeShareloadTo { get; set; }

    public string? DatePdeShareload { get; set; }

    public string? TimePdeShareload { get; set; }

    public string? J3PdeJustmentBy { get; set; }

    public string? DatePdeJustment { get; set; }

    public string? TimePdeJustment { get; set; }

    public string? MemberPdeSendjigBy { get; set; }

    public string? DatePdeSendjig { get; set; }

    public string? TimePdeSdendjig { get; set; }

    public string? PmReceivejigBy { get; set; }

    public string? DatePmReceivejig { get; set; }

    public string? TimePmReceivejig { get; set; }

    public string? DetailProblemRepair { get; set; }

    public string? Fixedassatenumber { get; set; }

    public string Barcode { get; set; } = null!;

    public string? CaseRepair { get; set; }

    public string? DetailProblemPm { get; set; }

    public string? CommentReject { get; set; }

    public string? CommentMgrPm { get; set; }

    public string? J3PdeShareloadBy { get; set; }

    public string? J3CheckJudgment { get; set; }

    public string Result { get; set; } = null!;

    public string? TotalSapre { get; set; }

    public string? RemainSpare { get; set; }

    public string? ModelRepair { get; set; }

    public string? DatePdeRepair { get; set; }

    public string? TimePdeRepair { get; set; }

    public string? AttachFile { get; set; }

    public string RepairNumber { get; set; } = null!;

    public string? Menu { get; set; }

    public string? AttachProblem { get; set; }

    public string? MgrPdeConfirm { get; set; }

    public string? MgrPdeConfirmTime { get; set; }

    public string? MgrPdeConfirmDate { get; set; }
}
