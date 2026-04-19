using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgKeHoachXuatHang
{
    public long Id { get; set; }

    public long? Pklid { get; set; }

    public string? MaHang { get; set; }

    public long? Dhid { get; set; }

    public string? Pono { get; set; }

    public long? Poid { get; set; }

    public int? SoLuong { get; set; }

    public int? NhapKho { get; set; }

    public DateTime? NgayKiemFinal { get; set; }

    public DateTime? NgayXuatDuKien { get; set; }

    public string? TenChuyen { get; set; }

    public string? GhiChu { get; set; }

    public bool? Final { get; set; }

    public string? Gach { get; set; }

    public long? Cfa { get; set; }

    public string? TenCfa { get; set; }
}
