using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibHopDongNhap
{
    public long Hdnid { get; set; }

    public string? SoHopDong { get; set; }

    public long? Nccid { get; set; }

    public double? ThanhTien { get; set; }

    public string? DvttienTe { get; set; }

    public DateOnly? NgayKy { get; set; }

    public DateOnly? NgayHetHieuLuc { get; set; }

    public string? GhiChu { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public byte[]? NoiDungFile { get; set; }

    public string? FileType { get; set; }

    public long? Tkid { get; set; }

    public virtual ICollection<LibDocumentsHopDongNhap> LibDocumentsHopDongNhaps { get; set; } = new List<LibDocumentsHopDongNhap>();

    public virtual LibNhaCungCap? Ncc { get; set; }
}
