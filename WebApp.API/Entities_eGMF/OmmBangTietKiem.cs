using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmBangTietKiem
{
    public long BangTietKiemId { get; set; }

    public long? Dhid { get; set; }

    public string? MaHang { get; set; }

    public string? CumPo { get; set; }

    public string? MaHangPo { get; set; }

    public string? TenNguoiTao { get; set; }

    public string? TenNguoiCapNhat { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? SoHopDongBan { get; set; }

    public int? SoLuongSanPham { get; set; }

    public DateOnly? ThangSanXuat { get; set; }

    public virtual ICollection<OmmBangTietKiemChiTiet> OmmBangTietKiemChiTiets { get; set; } = new List<OmmBangTietKiemChiTiet>();
}
