using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuChuyenKhoFobChiTiet
{
    public long ChiTietPhieuChuyenKhoId { get; set; }

    public long? PhieuChuyenKhoId { get; set; }

    public long? Vtid { get; set; }

    public string? MaVatTu { get; set; }

    public string? TenVatTu { get; set; }

    public string? Item { get; set; }

    public string? Dvt { get; set; }

    public double? SoLuongYeuCau { get; set; }

    public double? SoLuongChuyen { get; set; }

    public double? DonGia { get; set; }

    public double? ThanhTien { get; set; }

    public string? Lot { get; set; }

    public string? TaiKhoanNo { get; set; }

    public string? TaiKhoanCo { get; set; }

    public long? NhapKhoId { get; set; }

    public string? ChungTu { get; set; }

    public double? DonGiaVnd { get; set; }

    public double? ThanhTienVnd { get; set; }

    public long? Ldd { get; set; }

    public string? MaVietThinh { get; set; }
}
