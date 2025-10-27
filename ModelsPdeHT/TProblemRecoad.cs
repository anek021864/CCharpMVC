using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TProblemRecoad
{
    public string PId { get; set; } = null!;

    public string? StockId { get; set; }

    public string? ModelId { get; set; }

    public string? Place { get; set; }

    public string? JigTypeId { get; set; }

    public string? Tss { get; set; }

    public string? Noise { get; set; }

    public string? ProblemDate { get; set; }

    public string? ProblemTime { get; set; }

    public string? ProblemTypeId { get; set; }

    public string? ReportType { get; set; }

    public string? FeedbackDesign { get; set; }

    public string? Trouble { get; set; }

    public string? CauseOfProblem { get; set; }

    public string? DetailProblem { get; set; }

    public string? TempAction { get; set; }

    public string? PermanentAction { get; set; }

    public string? Status { get; set; }

    public string? ReportFile { get; set; }

    public string? FlowRev { get; set; }

    public string? CurrentStep { get; set; }

    public string? ReportNumber { get; set; }

    public string? F1PrepareBy { get; set; }

    public string? F1PrepareDate { get; set; }

    public string? F1CheckBy { get; set; }

    public string? F1CheckDate { get; set; }

    public string? F1ApproveBy { get; set; }

    public string? F1ApproveDate { get; set; }

    public string? F2CheckBy { get; set; }

    public string? F2CheckDate { get; set; }

    public string? F2ApproveBy { get; set; }

    public string? F2ApproveDate { get; set; }

    public string? F2ConfirmBy { get; set; }

    public string? F2ConfirmDate { get; set; }

    public string? BusinessGroup { get; set; }

    public string? CommentMail { get; set; }

    public string? F1Approve2By { get; set; }

    public string? F1Approve2Date { get; set; }

    public string? F2Check2By { get; set; }

    public string? F2Check2Date { get; set; }
}
