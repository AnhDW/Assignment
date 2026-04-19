using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingBtpKiemTraChatLuong
{
    public long Id { get; set; }

    public long? Khid { get; set; }

    public string? TenKh { get; set; }

    public string? MaHang { get; set; }

    public string? Po { get; set; }

    public long? IdChuyen { get; set; }

    public string? TenChuyen { get; set; }

    public int? SoChiTietKiem { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? Loai { get; set; }
}
