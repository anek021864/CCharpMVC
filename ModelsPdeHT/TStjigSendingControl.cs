using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeHT;

public partial class TStjigSendingControl
{
    public string? Position1 { get; set; }

    public string? Position2 { get; set; }

    public string? Position3 { get; set; }

    public string RunNumber { get; set; } = null!;

    public string SendingNumber { get; set; } = null!;

    public string? PrNumber { get; set; }

    public string Model { get; set; } = null!;

    public string? Send1By { get; set; }

    public string? Send1Date { get; set; }

    public string? MemberReceive1By { get; set; }

    public string? MemberReceive1Date { get; set; }

    public string? RequestFamBy { get; set; }

    public string? RequestFamDate { get; set; }

    public string? ReceiveFamBy { get; set; }

    public string? ReceiveFamDate { get; set; }

    public string? Send2By { get; set; }

    public string? Send2Date { get; set; }

    public string? Receive2By { get; set; }

    public string? Receive2Date { get; set; }

    public string? CompletedBy { get; set; }

    public string? CompletedDate { get; set; }

    public string? RouteStatus { get; set; }

    public string? AdminReceive1By { get; set; }

    public string? AdminReceive1Date { get; set; }

    public string? PrintBy { get; set; }

    public string? PrintDate { get; set; }

    public string? OrderId { get; set; }
}
