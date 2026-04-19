using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrTinhSanLuong72024
{
    public long Id { get; set; }

    public string? TenTram { get; set; }

    public int? Stt { get; set; }

    public string? TenCongDoan { get; set; }

    public int? ThoiGian { get; set; }

    public int? CapBacCongDoan { get; set; }

    public string? KiemTraTongSanLuong { get; set; }

    public string? SoThe { get; set; }

    public string? HoTen { get; set; }

    public string? TenChuyenMuon { get; set; }

    public decimal? SoGioMuonTrongGio { get; set; }

    public decimal? SoPhutMuonTrongGio { get; set; }

    public decimal? SoGioMuonTangCa { get; set; }

    public decimal? SoPhutMuonTangCa { get; set; }

    public string? TenChuyenChoMuon { get; set; }

    public decimal? SoGioChoMuonTrongGio { get; set; }

    public decimal? SoPhutChoMuonTrongGio { get; set; }

    public decimal? SoGioChoMuonTangCa { get; set; }

    public decimal? SoPhutChoMuonTangCa { get; set; }

    public bool? KiemHoa { get; set; }

    public bool? DuPhong { get; set; }

    public string? ToLamViec { get; set; }

    public string? TenChuyen { get; set; }

    public string? MaHang { get; set; }

    public DateOnly? Ngay { get; set; }

    public int? TongMayRa { get; set; }

    public DateTime? NgayBanHanh { get; set; }

    public int? SanLuongCaNhan { get; set; }
}
