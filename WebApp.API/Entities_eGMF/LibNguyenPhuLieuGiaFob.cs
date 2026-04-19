using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNguyenPhuLieuGiaFob
{
    public long Id { get; set; }

    public long? Vtid { get; set; }

    public string? SoChungTu { get; set; }

    public DateTime? NgayChungTu { get; set; }

    public double? DonGia { get; set; }

    public double? SoLuong { get; set; }

    public long? ChungTuId { get; set; }

    public string? Dvt { get; set; }

    public string? GhiChu { get; set; }

    public string? Invoice { get; set; }

    public int? SoKien { get; set; }

    public string? LoaiChungTu { get; set; }
}
