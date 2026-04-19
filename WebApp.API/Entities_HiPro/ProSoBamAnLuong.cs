using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProSoBamAnLuong
{
    public long Id { get; set; }

    public long? IdKeHoachSanXuat { get; set; }

    public long? IdChuyen { get; set; }

    public string? TenChuyen { get; set; }

    public string? MaHang { get; set; }

    public string? CumPo { get; set; }

    public int? SoBamAnLuong { get; set; }

    public int? SoBamThucTe { get; set; }

    public string? GhiChu { get; set; }

    public int? Thang { get; set; }

    public DateOnly? NgayBatDau { get; set; }

    public int? SoLuongVuot { get; set; }
}
