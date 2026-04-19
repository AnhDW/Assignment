using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrCaLamViecBaoVe
{
    public long Id { get; set; }

    public string? SoThe { get; set; }

    public DateTime? BatDau { get; set; }

    public DateTime? KetThuc { get; set; }

    public int? SoPhut { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public int? Thu { get; set; }

    public int? TangCa { get; set; }

    public bool? IsActived { get; set; }

    public DateTime? NgayActived { get; set; }

    public DateTime? NgayDisactived { get; set; }

    public DateTime? NgayThang { get; set; }

    public bool? IsCa3 { get; set; }

    public string? LoaiCa { get; set; }

    public int SoPhutNghiGiaiLao { get; set; }
}
