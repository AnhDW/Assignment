using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrCaLamViecThuTrongTuanNhanVien2023
{
    public long Id { get; set; }

    public string? SoThe { get; set; }

    public int? CaThuTrongTuanId { get; set; }

    public DateTime? BatDau { get; set; }

    public DateTime? KetThuc { get; set; }

    public int? SoPhut { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public int? Thu { get; set; }

    public int? TangCa { get; set; }

    public int? CaCom { get; set; }

    public bool? IsActived { get; set; }

    public DateTime? NgayActived { get; set; }

    public DateTime? NgayDisactived { get; set; }

    public int? SoPhutNghiGiaiLao { get; set; }

    public virtual HrCaLamViecThuTrongTuan? CaThuTrongTuan { get; set; }
}
