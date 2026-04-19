using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrDonXinNghiPhep2022
{
    public long Id { get; set; }

    public string? LeaveCode { get; set; }

    public string? SoThe { get; set; }

    public DateOnly? NgayTao { get; set; }

    public string? TaiKhoanTao { get; set; }

    public DateTime? TuNgay { get; set; }

    public DateTime? DenNgay { get; set; }

    public string? GhiChu { get; set; }

    public int? SoNgay { get; set; }

    public int? SoGio { get; set; }

    public int? SoPhut { get; set; }

    public string? TrangThai { get; set; }

    public virtual HrLyDoVang? LeaveCodeNavigation { get; set; }
}
