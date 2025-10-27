using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TSoftwareControlMac
{
    public string? RevMac { get; set; }

    public string TypeMac { get; set; } = null!;

    public string ModelMac { get; set; } = null!;

    public string? OldRang { get; set; }

    public string? NewRang { get; set; }

    public string? Status { get; set; }

    public string? PrepareBy { get; set; }

    public string? PrepareDate { get; set; }

    public string? CheckBy { get; set; }

    public string? CheckDate { get; set; }

    public string? ApproveBy { get; set; }

    public string? ApproveDate { get; set; }

    public string? PdeConfirmBy { get; set; }

    public string? PdeConfirmDate { get; set; }

    public string? Reason { get; set; }

    public string IdMac { get; set; } = null!;

    public string? MacFile { get; set; }

    public string? EffectiveDate { get; set; }

    public string? EffectiveTime { get; set; }

    public string? PrepareTime { get; set; }

    public string? CheckTime { get; set; }

    public string? ApproveTime { get; set; }

    public string? PdeConfirmTime { get; set; }
}
