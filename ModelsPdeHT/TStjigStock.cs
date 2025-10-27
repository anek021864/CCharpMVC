using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigStock
{
    public string StockId { get; set; } = null!;

    public string? OrderId { get; set; }

    public string? RevInstock { get; set; }

    public string? JudgementPlan { get; set; }

    public string? StatusStock { get; set; }

    public string? Fixasset { get; set; }

    public string? ComputerName { get; set; }

    public string? Location { get; set; }

    public string? Datemodify { get; set; }

    public string? Datescrap { get; set; }

    public string? Dateinstock { get; set; }

    public string? Document { get; set; }

    public string? Jignumber { get; set; }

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

    public string? WcInstock { get; set; }

    public string? DepInstock { get; set; }

    public string? MemberScrap { get; set; }

    public string? MemberCheckscrap { get; set; }

    public string? DateCheckscrap { get; set; }

    public string? MemberApprovescrap { get; set; }

    public string? DateApprovescrap { get; set; }

    public string? MemberModifyjig { get; set; }

    public string? DateModifyjig { get; set; }

    public string? PlanModifyjig { get; set; }

    public string? RemarkModifyjig { get; set; }

    public string? MembercheckModify { get; set; }

    public string? Statusdoc { get; set; }

    public string? FixassetTemp { get; set; }

    public string? FixassetOfficial { get; set; }

    public string? StatusUsing { get; set; }

    public string? Remark { get; set; }

    public string? RespBy { get; set; }
}
