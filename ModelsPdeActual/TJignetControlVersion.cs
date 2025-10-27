using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TJignetControlVersion
{
    public string? Model { get; set; }

    public string? Jigname { get; set; }

    public string Id { get; set; } = null!;

    public string? ProgramVersion { get; set; }

    public string? SteplistVersion { get; set; }

    public string? Result { get; set; }

    public string? UpdateBy { get; set; }

    public string? Remark { get; set; }

    public string? UpdateDate { get; set; }

    public string? ComputerName { get; set; }

    public string? IpAddress { get; set; }
}
