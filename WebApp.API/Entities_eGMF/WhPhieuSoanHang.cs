using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuSoanHang
{
    public long PhieuSoanHangId { get; set; }

    public string? MaSoPhieuSoan { get; set; }

    public long? Ddhid { get; set; }

    public string? TinhTrang { get; set; }

    public DateTime? NgaySoan { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Tkid { get; set; }

    public long? NguoiSoanId { get; set; }

    public long? TkidSoanHang { get; set; }

    public DateTime? ThoiGianXacNhanXuat { get; set; }

    public long? TkidXacNhan { get; set; }

    public long? NguoiXacNhan { get; set; }

    public string? TenNguoiXacNhan { get; set; }

    public long? LenhId { get; set; }

    public string? LoaiLenh { get; set; }

    public bool? DaLayDuLieu { get; set; }

    public virtual ICollection<WhChiTietPhieuSoanHang> WhChiTietPhieuSoanHangs { get; set; } = new List<WhChiTietPhieuSoanHang>();
}
