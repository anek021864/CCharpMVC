using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class MSetting
{
    public string PgType { get; set; } = null!;

    public decimal? ScrTime1 { get; set; }

    public decimal? ScrTime2 { get; set; }

    public decimal? ScrTime3 { get; set; }

    public decimal? PerRng1 { get; set; }

    public string? ScrCol1 { get; set; }

    public string? FntCol1 { get; set; }

    public decimal? PerRng2 { get; set; }

    public string? ScrCol2 { get; set; }

    public string? FntCol2 { get; set; }

    public string? ScrCol3 { get; set; }

    public string? FntCol3 { get; set; }

    public byte CntTime { get; set; }

    public byte CntCnt { get; set; }

    public string? CntScrCol { get; set; }

    public string? CntFntCol { get; set; }

    public string? CodeVer { get; set; }

    public string? LimitVer { get; set; }

    public string? IniVer { get; set; }

    public string? PgName1 { get; set; }

    public string? PgVer1 { get; set; }

    public string? FileName1 { get; set; }

    public string? FileVer1 { get; set; }

    public string? FileName2 { get; set; }

    public string? FileVer2 { get; set; }
}
