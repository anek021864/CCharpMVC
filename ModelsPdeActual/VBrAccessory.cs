using System;
using System.Collections.Generic;

namespace JobRequestTDM.ModelsPdeActual;

public partial class VBrAccessory
{
    public string AccessorieItasset { get; set; } = null!;

    public string? AccessorieCatgoryId { get; set; }

    public string? AccessorieName { get; set; }

    public string? AccessorieStatus { get; set; }

    public string? AccessoriePicture { get; set; }

    public string? CatgoryId { get; set; }

    public string? CatgoryName { get; set; }

    public string? CatgoryControl { get; set; }

    public string? CatgoryType { get; set; }
}
