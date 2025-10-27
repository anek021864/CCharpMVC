using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPde;

public partial class TDocumentFile
{
    public string FileNo { get; set; } = null!;

    public string? FileName { get; set; }

    public string? FileApproveName { get; set; }

    public string? FileTempName { get; set; }

    public string? FileInputDate { get; set; }

    public string? FileReamrk { get; set; }

    public string? FileIssueBy { get; set; }

    public string CatgId { get; set; } = null!;

    public string? FileCode { get; set; }

    public string? FileModel { get; set; }

    public string? FileRev { get; set; }
}
