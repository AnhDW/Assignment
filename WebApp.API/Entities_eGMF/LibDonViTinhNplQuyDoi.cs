using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDonViTinhNplQuyDoi
{
    public int Id { get; set; }

    public string? TenDvgoc { get; set; }

    public string? TenDvchuyenDoi { get; set; }

    public double? HeSo { get; set; }
}
