using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNhaCungCap
{
    public long Nccid { get; set; }

    public string? MaNcc { get; set; }

    public string? TenNgan { get; set; }

    public string? TenDayDu { get; set; }

    public string? Mst { get; set; }

    public string? DiaChi { get; set; }

    public string? SoDienThoai { get; set; }

    public string? Email { get; set; }

    public string? Website { get; set; }

    public byte[]? HinhAnh { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? TenNganHang { get; set; }

    public string? SoTaiKhoan { get; set; }

    public virtual ICollection<LibHopDongNhap> LibHopDongNhaps { get; set; } = new List<LibHopDongNhap>();

    public virtual ICollection<OmmDonHangNhaCungCapTheoItemCumPo> OmmDonHangNhaCungCapTheoItemCumPos { get; set; } = new List<OmmDonHangNhaCungCapTheoItemCumPo>();
}
