using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingBanthanhphamLoi
{
    public long Id { get; set; }

    public string? Barcode { get; set; }

    public long? IdLoi { get; set; }

    public bool? IsCheck { get; set; }

    public int? SoLuong { get; set; }
}
