using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TFchkSetH
{
    public string ResultType { get; set; } = null!;

    public string Loc { get; set; } = null!;

    public string CellNo { get; set; } = null!;

    public string ResultDt { get; set; } = null!;

    public string PgName1 { get; set; } = null!;

    public string PgVer1 { get; set; } = null!;

    public string FileName1 { get; set; } = null!;

    public string FileVer1 { get; set; } = null!;

    public string FileName2 { get; set; } = null!;

    public string FileVer2 { get; set; } = null!;

    public string ResultCd { get; set; } = null!;

    public string? VerChk { get; set; }

    public string? SetData1 { get; set; }

    public string? PgName2 { get; set; }

    public string? PgVer2 { get; set; }

    public string? PgName3 { get; set; }

    public string? PgVer3 { get; set; }
}
