using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvSoDoChuyenKhaiBaoDinhMuc
{
    public long Id { get; set; }

    public string? TenChuyen { get; set; }

    public int? SoLaoDong { get; set; }

    public string? KhachHang { get; set; }

    public string? MaHang { get; set; }

    public int? Sam { get; set; }

    public decimal? DinhMuc { get; set; }
}
