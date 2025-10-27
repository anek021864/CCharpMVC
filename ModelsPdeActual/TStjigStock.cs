using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class TStjigStock
{
    public string StockId { get; set; } = null!;

    public string? OrderId { get; set; }

    public string? RevInstock { get; set; }

    public string? Macaddress { get; set; }

    public string? StatusStock { get; set; }

    public string? Fixasset { get; set; }

    public string? ComputerName { get; set; }

    public string? Location { get; set; }

    public string? Datemodify { get; set; }

    public string? Datescrap { get; set; }

    public string? Dateinstock { get; set; }

    public string? Remark { get; set; }

    public string? Document { get; set; }

    public string? Jignumber { get; set; }

    public decimal? Jigno { get; set; }

    public string? ModelInstock { get; set; }

    public string? CellInstock { get; set; }

    public string? Modifyjig { get; set; }

    public string? MemberDebuging { get; set; }

    public string? DateDebuging { get; set; }

    public string? MemberReceive { get; set; }

    public string? DateReceive { get; set; }

    public string? MemberSending { get; set; }

    public string? DateSending { get; set; }

    public string? StatusLabel { get; set; }

    public string? Userreceive { get; set; }

    public string? DateUserreceive { get; set; }

    public string? DateModify1 { get; set; }

    public string? Remarknotuprev { get; set; }

    public string? Userinline { get; set; }

    public string? DateUserinline { get; set; }
}
