using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class SmLichShipment
{
    public long Sid { get; set; }

    public string? MaKhach { get; set; }

    public string? MaHangXuat { get; set; }

    public int? SoLuong { get; set; }

    public string? Inv { get; set; }

    public string? Po { get; set; }

    public string? StyleNo { get; set; }

    public int? Carton { get; set; }

    public double? Cbm { get; set; }

    public DateOnly? NgayXuatHangDuKien { get; set; }

    public DateOnly? NgayXuatThucTe { get; set; }

    public string? NoiDen { get; set; }

    public string? NoiDongThung { get; set; }

    public string? GhiChu { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public DateOnly? NgayChuanBi { get; set; }

    public DateOnly? TuNgay { get; set; }

    public DateOnly? DenNgay { get; set; }
}
