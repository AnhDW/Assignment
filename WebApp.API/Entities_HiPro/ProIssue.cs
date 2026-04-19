using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProIssue
{
    public long Id { get; set; }

    public string? MaHang { get; set; }

    public string? Pono { get; set; }

    public string? TenChuyen { get; set; }

    public DateTime? NgayGioBatDau { get; set; }

    public DateTime? NgayGioKetThuc { get; set; }

    public string? MaLoi { get; set; }

    public string? MoTaLoi { get; set; }

    public string? MaMay { get; set; }

    public string? SoTram { get; set; }

    public long? ProChuyenId { get; set; }

    public long? ProSanPhamId { get; set; }

    public string? NguoiTao { get; set; }

    public string? CheckPointType { get; set; }

    public long? CheckPointId { get; set; }

    public string? CheckPointName { get; set; }
}
