using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibHopDong
{
    public long Hdid { get; set; }

    public string? SoHopDong { get; set; }

    public string? LoaiHopDong { get; set; }

    public long? GiaTriHopDong { get; set; }

    public DateOnly? NgayHetHan { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public long Scid { get; set; }

    public DateTime? NgayBatDau { get; set; }

    public long? KhidLocal { get; set; }

    public string? NhaMay { get; set; }
}
