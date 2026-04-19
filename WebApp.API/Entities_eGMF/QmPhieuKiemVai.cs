using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class QmPhieuKiemVai
{
    public long Pkvid { get; set; }

    public string? SoPhieuKiem { get; set; }

    public long? Khid { get; set; }

    public long? Dhid { get; set; }

    public string? CumPo { get; set; }

    public DateTime? NgayNhanVai { get; set; }

    public DateTime? NgayKiemVai { get; set; }

    public long? Nccid { get; set; }

    public decimal? SoLuongNhan { get; set; }

    public decimal? SoLuongKiem { get; set; }

    public string? ChungLoai { get; set; }

    public string? NhanVienKiem { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public long? Clid { get; set; }

    public string? Item { get; set; }

    public string? ChungTu { get; set; }

    public string? TrangThai { get; set; }

    public string? MaMau { get; set; }

    public long? PkvidLocal { get; set; }

    public string? NhaMay { get; set; }

    public virtual LibKhachHang? Kh { get; set; }

    public virtual ICollection<QmPhieuKiemVaiCayVai> QmPhieuKiemVaiCayVais { get; set; } = new List<QmPhieuKiemVaiCayVai>();
}
