using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgPhieuXuatKhoChiTietTam
{
    public long CtidTam { get; set; }

    public long? Xkid { get; set; }

    public string? Uccno { get; set; }

    public long? Bcid { get; set; }

    public int? SoLuong { get; set; }

    public string? Dvt { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public long? Rid { get; set; }

    public string? SoRo { get; set; }

    public long? Vtid { get; set; }

    public string? TenViTri { get; set; }

    public string? MoTaViTri { get; set; }

    public string? TenChuyen { get; set; }

    public long? ChuyenId { get; set; }

    public long? Khid { get; set; }

    public DateOnly? NgayNhapKho { get; set; }

    public string? MaHang { get; set; }

    public string? Pono { get; set; }

    public string? PalletXuat { get; set; }

    public virtual FgPhieuXuatKho? Xk { get; set; }
}
