using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgNhapXuatTonOld
{
    public long Nxtid { get; set; }

    public string? Barcode { get; set; }

    public string? SoPhieuNx { get; set; }

    public DateOnly? NgayNhapKho { get; set; }

    public long? Kid { get; set; }

    public string? MaHang { get; set; }

    public string? MaHangCum { get; set; }

    public string? MaHangPo { get; set; }

    public string? Pono { get; set; }

    public string? Gach { get; set; }

    public long? Ctnkid { get; set; }

    public long? Ctxkid { get; set; }

    public string? Uccno { get; set; }

    public string? MaMau { get; set; }

    public string? KichThuocThung { get; set; }

    public string? Dvt { get; set; }

    public string? NguoiKhoaPhieu { get; set; }

    public DateTime? NgayKhoaPhieu { get; set; }

    public int? TonDau { get; set; }

    public int? NhapTrongKy { get; set; }

    public int? XuatTrongKy { get; set; }

    public int? TonCuoiKy { get; set; }

    public DateOnly? NgayThangNx { get; set; }

    public string? DienGiai { get; set; }

    public int? Nam { get; set; }

    public int? Thang { get; set; }

    public string? SoRo { get; set; }

    public long? RoId { get; set; }

    public string? TenViTri { get; set; }

    public long? Vtid { get; set; }

    public string? MoTaViTri { get; set; }

    public string? NguoiChuyenDuLieu { get; set; }

    public DateTime? NgayChuyenDuLieu { get; set; }
}
