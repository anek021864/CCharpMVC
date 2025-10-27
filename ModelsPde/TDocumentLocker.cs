using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TDocumentLocker
{
    public string LockerId { get; set; } = null!;

    public string? LockerName { get; set; }
}
