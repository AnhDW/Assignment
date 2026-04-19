using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNguyenPhuLieuGiaFobLog
{
    public long Id { get; set; }

    public long? IdChiTiet { get; set; }

    public string? SoChungTu { get; set; }

    public long? Vtid { get; set; }

    public long? ChungTuId { get; set; }

    public double? SoLuong { get; set; }

    public string? GhiChu { get; set; }

    public int? SoKien { get; set; }

    public string? LoaiChungTu { get; set; }

    public double? DonGia { get; set; }

    public string? NoiDungThayDoi { get; set; }

    public DateTime? NgayThayDoi { get; set; }

    public string? NguoiThayDoi { get; set; }

    public string? DiaChiMac { get; set; }
}
