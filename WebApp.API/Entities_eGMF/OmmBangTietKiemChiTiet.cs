using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmBangTietKiemChiTiet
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

    public double? ThanhLyThieu { get; set; }

    public string? SoBangMau { get; set; }

    public string? HuongDeXuat { get; set; }

    public long? BangTietKiemId { get; set; }

    public string? MaChungLoai { get; set; }

    public int? Loai { get; set; }

    public int? ViTri { get; set; }

    public double? TongCatVien { get; set; }

    public double? TongKeoFilm { get; set; }

    public string? QuiCach { get; set; }

    public virtual OmmBangTietKiem? BangTietKiem { get; set; }

    public virtual ICollection<OmmBangTietKiemChiTietCay> OmmBangTietKiemChiTietCays { get; set; } = new List<OmmBangTietKiemChiTietCay>();

    public virtual ICollection<OmmBangTietKiemPo> OmmBangTietKiemPos { get; set; } = new List<OmmBangTietKiemPo>();
}
