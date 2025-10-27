using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TSoftwareLog
{
    public string ComputerName { get; set; } = null!;

    public string Model { get; set; } = null!;

    public string CheckerId { get; set; } = null!;

    public string DateWarning { get; set; } = null!;

    public string TimeWarning { get; set; } = null!;

    public string? SteplistMaster { get; set; }

    public string? SteplistCurrent { get; set; }

    public string? ProgramMaster { get; set; }

    public string? ProgramCurrent { get; set; }

    public string? Status { get; set; }
}
