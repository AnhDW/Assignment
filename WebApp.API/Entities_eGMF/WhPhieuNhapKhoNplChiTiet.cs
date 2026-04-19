using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuNhapKhoNplChiTiet
{
    public long Id { get; set; }

    public long? IdPhieuNhap { get; set; }

    public long Ctpgdid { get; set; }

    public string? MaNpl { get; set; }

    public string? TenNpl { get; set; }

    public string? ChungTu { get; set; }

    public string? Lot { get; set; }

    public string? Kho { get; set; }

    public string? Fa { get; set; }

    public double? Pklist { get; set; }

    public long? Vtid { get; set; }

    public long? IdChungTuFob { get; set; }

    public string? HoaDonDauRa { get; set; }

    public double? SlsoSach { get; set; }

    public double? SlthucTe { get; set; }

    public string? Dvt { get; set; }

    public string? MaHangPo { get; set; }

    public double? DonGia { get; set; }

    public double? ThanhTien { get; set; }

    public long? Pgdid { get; set; }

    public long? Dhid { get; set; }

    public string? Nhom { get; set; }

    public double? DonGiaVnd { get; set; }

    public double? ThanhTienVnd { get; set; }

    public string? DvtQuyDoi { get; set; }

    public double? HeSoQuyDoi { get; set; }

    public string? MaVietThinh { get; set; }
}
