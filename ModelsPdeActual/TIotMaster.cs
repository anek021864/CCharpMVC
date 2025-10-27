using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TIotMaster
{
    public string Id { get; set; } = null!;

    public string? ProductSn { get; set; }

    public string? ComputerName { get; set; }

    public decimal? Location { get; set; }

    public string? Model { get; set; }

    public string? Productionline { get; set; }

    public decimal? Result { get; set; }

    public string? Failcode { get; set; }

    public string? ChekerName { get; set; }

    public DateTime? Productiontime { get; set; }

    public decimal? Shift { get; set; }

    public bool CheckerType { get; set; }

    public string? Ref1Value { get; set; }

    public string? Ref2Value { get; set; }

    public string? Ref3Value { get; set; }

    public decimal? ProgramVersion { get; set; }

    public decimal? ProductionType { get; set; }

    public decimal? StepVersion { get; set; }

    public decimal? StepType { get; set; }

    public string? Failname { get; set; }

    public string? Data { get; set; }

    public string? StartTime { get; set; }

    public string? FinishTime { get; set; }

    public string? Testname { get; set; }

    public string? Testno { get; set; }

    public string? Unit { get; set; }

    public string? Info { get; set; }

    public string? Speclow { get; set; }

    public string? Spechi { get; set; }

    public string? Tacttime { get; set; }

    public string? Usbserial { get; set; }

    public string? Orderno { get; set; }

    public string? Destination { get; set; }

    public string? Romversion { get; set; }

    public string? Ref4Value { get; set; }

    public string? Ref5Value { get; set; }

    public string? Noticeconditionflg { get; set; }

    public string? Countclearflg { get; set; }

    public string? Datainfo { get; set; }
}
