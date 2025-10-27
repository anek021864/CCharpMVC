using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TMainResult
{
    public string ResultType { get; set; } = null!;

    public string Loc { get; set; } = null!;

    public string CellNo { get; set; } = null!;

    public string ResultDt { get; set; } = null!;

    public string PgName1 { get; set; } = null!;

    public string PgVer1 { get; set; } = null!;

    public string FileName1 { get; set; } = null!;

    public string FileVer1 { get; set; } = null!;

    public string ResultCd { get; set; } = null!;

    public string SerialNo { get; set; } = null!;

    public string StrTime { get; set; } = null!;

    public string? ChkPcNo { get; set; }

    public string? PassFail { get; set; }

    public string? ChkModel { get; set; }

    public string? ChkCell { get; set; }

    public string? ChkGrpNo { get; set; }

    public string? FailTestNo { get; set; }

    public byte? FailTestIdx { get; set; }

    public string? PreFinTime { get; set; }

    public string FinTime { get; set; } = null!;

    public decimal? ProcessTime { get; set; }

    public string? OrdNo { get; set; }

    public string? Dest { get; set; }

    public string? SerialUsb { get; set; }

    public string? RomVer { get; set; }

    public string? EtcInfo01 { get; set; }

    public string? EtcInfo02 { get; set; }

    public string? EtcInfo03 { get; set; }

    public string? NotCndFlg { get; set; }

    public string? CntFlg { get; set; }

    public string? SupInfo { get; set; }

    public string? DataInfo { get; set; }

    public string? Val001 { get; set; }

    public string? Val002 { get; set; }

    public string? Val003 { get; set; }

    public string? Val004 { get; set; }

    public string? Val005 { get; set; }

    public string? Val006 { get; set; }

    public string? Val007 { get; set; }

    public string? Val008 { get; set; }

    public string? Val009 { get; set; }

    public string? Val010 { get; set; }
}
