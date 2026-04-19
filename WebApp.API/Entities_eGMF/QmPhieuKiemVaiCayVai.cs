using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class QmPhieuKiemVaiCayVai
{
    public long Ctid { get; set; }

    public long? CayId { get; set; }

    public string? MaCayVai { get; set; }

    public double? SoLuongChungTu { get; set; }

    public double? SoLuongThucTe { get; set; }

    public string? KhoVaiTenTem { get; set; }

    public string? KhoVaiThucTe { get; set; }

    public bool? KetQuaKiem { get; set; }

    public double? DiemTrungBinh { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public long? Tkid { get; set; }

    public long? Pkvid { get; set; }

    public string? GhiChu { get; set; }

    public string? Lot { get; set; }

    public string? MaNpl { get; set; }

    public string? TenNpl { get; set; }

    public string? ChungTu { get; set; }

    public string? MaMau { get; set; }

    public double? DoAm { get; set; }

    public int? TongDiem { get; set; }

    public string? HuongXuLy { get; set; }

    public long? Vtid { get; set; }

    public DateOnly? NgayGiamDinh { get; set; }

    public bool? KetQuaDoAm { get; set; }

    public bool? DuocCap { get; set; }

    public long? CtidLocal { get; set; }

    public string? NhaMay { get; set; }

    public virtual QmPhieuKiemVai? Pkv { get; set; }

    public virtual ICollection<QmDoKhoVai> QmDoKhoVais { get; set; } = new List<QmDoKhoVai>();

    public virtual ICollection<QmPhieuKiemVaiCayChiTiet> QmPhieuKiemVaiCayChiTiets { get; set; } = new List<QmPhieuKiemVaiCayChiTiet>();
}
