using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmBangThanhLyChiTiet
{
    public long ChiTietId { get; set; }

    public long? Vtid { get; set; }

    public string? MaVatTuGhep { get; set; }

    public string? DienGiai { get; set; }

    public string? Item { get; set; }

    public string? MaMau { get; set; }

    public string? Dvt { get; set; }

    public double? SoLuongGiamDinh { get; set; }

    public double? TongTieuHao { get; set; }

    public double? ThayThan { get; set; }

    public double ThanhLyThua { get; set; }

    public double ThanhLyThieu { get; set; }

    public string? SoBangMau { get; set; }

    public string? HuongDeXuat { get; set; }

    public long? BangThanhLyId { get; set; }

    public string? MaChungLoai { get; set; }

    public int? Loai { get; set; }

    public int? ViTri { get; set; }

    public double? TongDieuDong { get; set; }

    public string? QuiCach { get; set; }

    public virtual OmmBangThanhLy? BangThanhLy { get; set; }

    public virtual ICollection<OmmBangThanhLyChiTietCay> OmmBangThanhLyChiTietCays { get; set; } = new List<OmmBangThanhLyChiTietCay>();

    public virtual ICollection<OmmBangThanhLyPo> OmmBangThanhLyPos { get; set; } = new List<OmmBangThanhLyPo>();
}
