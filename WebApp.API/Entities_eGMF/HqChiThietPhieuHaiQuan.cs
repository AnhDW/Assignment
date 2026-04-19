using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class HqChiThietPhieuHaiQuan
{
    public long Cthqid { get; set; }

    public long? Hqid { get; set; }

    public long? Vtid { get; set; }

    public string? MaHq { get; set; }

    public string? DienGiai { get; set; }

    public string? Dvt { get; set; }

    public double? DinhMucKh { get; set; }

    public double? TieuHao { get; set; }

    public double? DinhMucHq { get; set; }

    public int? SltheoItem { get; set; }

    public string? GhiChu { get; set; }

    public long? NguoiTao { get; set; }

    public long? Nvid { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Tkid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? Item { get; set; }

    public long? Poid { get; set; }

    public string? Pono { get; set; }

    public int? SoLuongTacNghiep { get; set; }

    public string? ChungTu { get; set; }

    public string? KhoGiamDinh { get; set; }

    public double? TongNhan { get; set; }
}
