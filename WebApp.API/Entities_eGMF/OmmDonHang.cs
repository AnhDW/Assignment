using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHang
{
    public long Dhid { get; set; }

    public long? Khid { get; set; }

    public long? Hdid { get; set; }

    public string? MaHang { get; set; }

    public long? Clid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? Dvt { get; set; }

    public string? GiaCongNgoai { get; set; }

    public string? CauHinhMaHangPo { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? HopDongGiaCong { get; set; }

    public string? Style { get; set; }

    public double? DonGiaUsd { get; set; }

    public double? CusSam { get; set; }

    public double? TiLe { get; set; }

    public int? SoChiTiet { get; set; }

    public long? DhidLocal { get; set; }

    public string? NhaMay { get; set; }

    public string? CumMaHang { get; set; }

    public virtual ICollection<CuttingKhoBtp> CuttingKhoBtps { get; set; } = new List<CuttingKhoBtp>();

    public virtual LibKhachHang? Kh { get; set; }

    public virtual ICollection<OmmDonHangNangLucGiaCong> OmmDonHangNangLucGiaCongs { get; set; } = new List<OmmDonHangNangLucGiaCong>();

    public virtual ICollection<OmmDonHangNhaCungCapTheoItemCumPo> OmmDonHangNhaCungCapTheoItemCumPos { get; set; } = new List<OmmDonHangNhaCungCapTheoItemCumPo>();

    public virtual ICollection<OmmDonHangPhienBanDinhMuc> OmmDonHangPhienBanDinhMucs { get; set; } = new List<OmmDonHangPhienBanDinhMuc>();

    public virtual ICollection<OmmDonHangSize> OmmDonHangSizes { get; set; } = new List<OmmDonHangSize>();

    public virtual ICollection<OmmLenhCapPhat> OmmLenhCapPhats { get; set; } = new List<OmmLenhCapPhat>();
}
