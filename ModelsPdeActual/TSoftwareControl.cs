using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TSoftwareControl
{
    public string MoldelId { get; set; } = null!;

    public string CheckerId { get; set; } = null!;

    public string SoftwareVersion { get; set; } = null!;

    public string SteplistVersion { get; set; } = null!;

    public string? SteplistFile { get; set; }

    public string? PrepareBy { get; set; }

    public string? PrepareDate { get; set; }

    public string? CheckBy { get; set; }

    public string? CheckDate { get; set; }

    public string? ApproveBy { get; set; }

    public string? ApproveDate { get; set; }

    public string? Status { get; set; }

    public string? WorkStarndard { get; set; }

    public string? StandardTime { get; set; }

    public string? Porpose { get; set; }

    public string MasterId { get; set; } = null!;

    public string? PrepareTime { get; set; }

    public string? CheckTime { get; set; }

    public string? ApproveTime { get; set; }

    public string? AwiFile { get; set; }

    public string? AwiNo { get; set; }

    public string? EffectiveDate { get; set; }

    public string? EffectiveTime { get; set; }

    public string? PdeConfirmBy { get; set; }

    public string? PdeComfirmDate { get; set; }

    public string? PdeConfirmTime { get; set; }

    public string? Idcode { get; set; }

    public string? TrStart { get; set; }

    public string? TrEnd { get; set; }

    public string CheckerMode { get; set; } = null!;

    public string? Destination { get; set; }
}
