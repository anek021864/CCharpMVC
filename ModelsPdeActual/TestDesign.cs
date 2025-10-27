using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TestDesign
{
    public string Id { get; set; } = null!;

    public string? ProductSn { get; set; }

    public string? ComputerName { get; set; }

    public bool? Location { get; set; }

    public string? Model { get; set; }

    public string? Productionline { get; set; }

    public bool? Result { get; set; }

    public string? Failcode { get; set; }

    public string? ChekerName { get; set; }

    public DateTime? Productiontime { get; set; }

    public bool? Shift { get; set; }

    public bool? CheckerType { get; set; }

    public string? Ref1Value { get; set; }

    public string? Ref2Value { get; set; }

    public string? Ref3Value { get; set; }

    public decimal? ProgramVersion { get; set; }

    public decimal? ProductionType { get; set; }

    public decimal? StepVersion { get; set; }

    public decimal? StepType { get; set; }

    public string? Log1 { get; set; }

    public string? Log2 { get; set; }

    public string? Log3 { get; set; }

    public string? Log4 { get; set; }

    public string? Failname { get; set; }
}
