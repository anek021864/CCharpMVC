using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TCellSum
{
    public string Loc { get; set; } = null!;

    public string CellNo { get; set; } = null!;

    public DateTime ResultDt { get; set; }

    public string? CellNm { get; set; }

    public short? PassCnt { get; set; }

    public short? FailCnt { get; set; }

    public decimal? PassRatio { get; set; }

    public string? FailCont { get; set; }
}
