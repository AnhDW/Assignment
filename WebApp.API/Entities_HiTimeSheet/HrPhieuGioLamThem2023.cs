using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrPhieuGioLamThem2023
{
    public long Id { get; set; }

    public int? GioLamThemId { get; set; }

    public string? SoThe { get; set; }

    public DateOnly? NgayTao { get; set; }

    public string? TaiKhoanTao { get; set; }

    public DateTime? BatDau { get; set; }

    public DateTime? KetThuc { get; set; }

    public int? SoPhut { get; set; }

    public string? GhiChu { get; set; }

    public string? TrangThai { get; set; }

    public virtual HrGioLamThem? GioLamThem { get; set; }
}
