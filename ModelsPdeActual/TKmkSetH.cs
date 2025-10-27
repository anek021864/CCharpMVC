using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TKmkSetH
{
    public string ResultType { get; set; } = null!;

    public string Loc { get; set; } = null!;

    public string CellNo { get; set; } = null!;

    public string ResultDt { get; set; } = null!;

    public string CodeVer { get; set; } = null!;

    public string LimitVer { get; set; } = null!;

    public string IniVer { get; set; } = null!;

    public string ResultCd { get; set; } = null!;

    public string? VerChk { get; set; }

    public string? SetData1 { get; set; }

    public string? SetData2 { get; set; }

    public string? SetData3 { get; set; }

    public string? SetData4 { get; set; }

    public string? SetData5 { get; set; }

    public string? WorkNo { get; set; }
}
