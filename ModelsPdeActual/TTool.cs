using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TTool
{
    public string ToolCode { get; set; } = null!;

    public string? ToolName { get; set; }

    public string? Rev { get; set; }

    public string? FileLinkPdf { get; set; }

    public string? DateInsert { get; set; }

    public string? Remark { get; set; }

    public string? DateUpFile { get; set; }

    public string? Empno { get; set; }

    public string? ModelCode { get; set; }

    public string? FileLinkExcel { get; set; }

    public string? Year { get; set; }

    public string? ContorlNumber { get; set; }

    public string? Wc { get; set; }

    public string? Dept { get; set; }
}
