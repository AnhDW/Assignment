using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProCapNhatGiaChoMaHang
{
    public long Id { get; set; }

    public string? MaHang { get; set; }

    public string? CumPo { get; set; }

    public long? IdGia { get; set; }

    public string? NguoiCapNhat { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public string? TenChuyen { get; set; }

    public string? MaChungLoai { get; set; }

    public long? IdKhsx { get; set; }

    public double? DonGia { get; set; }
}
