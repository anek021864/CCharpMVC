using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TBorrowReturnList
{
    public string BrId { get; set; } = null!;

    public string? InputDate { get; set; }

    public string? BrReason { get; set; }

    public string? RtReason { get; set; }

    public string? AccessorieItasset { get; set; }

    public string? StatusId { get; set; }

    public string? BrMember { get; set; }

    public string? BrDate { get; set; }

    public string? BrStartTime { get; set; }

    public string? BrFinishTime { get; set; }

    public string? RtMember { get; set; }

    public string? RtDate { get; set; }

    public string? RtTargetDate { get; set; }

    public string? OvCheckMember { get; set; }

    public string? OvDate { get; set; }

    public string? OvHowtoFollow { get; set; }

    public string? OvCauseReturn { get; set; }

    public string? PreparedMember { get; set; }

    public string? PreparedDate { get; set; }

    public string? CheckedMember { get; set; }

    public string? CheckedDate { get; set; }

    public string? ApprovedMember { get; set; }

    public string? ApprovedDate { get; set; }

    public string? DeleteData { get; set; }

    public string? Report { get; set; }

    public string? AcceptBy { get; set; }

    public string? AcceptDate { get; set; }

    public string? ReceiveEqBy { get; set; }

    public string? ReceiveEqDate { get; set; }

    public string? DeleteCode { get; set; }
}
