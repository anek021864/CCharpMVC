using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TToolCpq
{
    public string ToolCode { get; set; } = null!;

    public string? ToolName { get; set; }

    public string? Rank { get; set; }

    public string? Empno { get; set; }

    public string? Model { get; set; }

    public string? FileLinkPdf { get; set; }

    public string? FileLinkExcel { get; set; }

    public string? DateInsert { get; set; }

    public string? Year { get; set; }

    public string? Wc { get; set; }

    public string? Dept { get; set; }

    public string? Rev { get; set; }

    public string? ResponsePerson { get; set; }
}
