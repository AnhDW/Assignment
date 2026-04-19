using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProGiaMaHang
{
    public long Id { get; set; }

    public string? MaHang { get; set; }

    public double? Gia { get; set; }

    public int? Thang { get; set; }

    public int? Nam { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? NguoiTao { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public string? NguoiCapNhat { get; set; }

    public string? MaChungLoaiChiTiet { get; set; }
}
