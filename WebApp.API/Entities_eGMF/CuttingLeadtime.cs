using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingLeadtime
{
    public long Id { get; set; }

    public string? MaHang { get; set; }

    public string? LoaiGiaCong { get; set; }

    public int? SoNgayLeadTime { get; set; }

    public DateTime? NgayTao { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public string? NguoiTao { get; set; }

    public string? NguoiCapNhat { get; set; }
}
