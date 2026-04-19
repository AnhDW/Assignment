using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDanhMucKhoKhaiHq
{
    public int Id { get; set; }

    public string? KiHieu { get; set; }

    public string? TenKho { get; set; }

    public int? KhoIncMin { get; set; }

    public int? KhoIncMax { get; set; }

    public double? KhoCmMin { get; set; }

    public double? KhoCmMax { get; set; }
}
