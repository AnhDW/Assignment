using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrKhoaHuanLuyenNhanVien2023
{
    public long Id { get; set; }

    public string? SoThe { get; set; }

    public long? KhoaHuanLuyenId { get; set; }

    public DateTime? BatDau { get; set; }

    public DateTime? KetThuc { get; set; }

    public int? TongSoPhut { get; set; }

    public bool? DiemDanh { get; set; }

    public string? TaiKhoanTao { get; set; }

    public string? TrangThai { get; set; }
}
