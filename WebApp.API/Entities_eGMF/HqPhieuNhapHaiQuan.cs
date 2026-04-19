using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class HqPhieuNhapHaiQuan
{
    public long Hqid { get; set; }

    public string? MaPhieuHq { get; set; }

    public string? CumPo { get; set; }

    public string? MaHang { get; set; }

    public long? Dhid { get; set; }

    public long? Khid { get; set; }

    public string? HopDong { get; set; }

    public string? ChungLoai { get; set; }

    public DateTime? NgayGiaoHang { get; set; }

    public long? Tkid { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Nvid { get; set; }

    public string? TrangThai { get; set; }

    public DateTime? NgayTao { get; set; }

    public int? SoLuong { get; set; }
}
