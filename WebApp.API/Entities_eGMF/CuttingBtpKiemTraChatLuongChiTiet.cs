using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingBtpKiemTraChatLuongChiTiet
{
    public long Id { get; set; }

    public long? IdKiemTra { get; set; }

    public DateTime? NgayKiem { get; set; }

    public string? Item { get; set; }

    public int? BanMay { get; set; }

    public int? BanCat { get; set; }

    public string? MauSize { get; set; }

    public int? SoLuong { get; set; }

    public int? SoLuongKiem { get; set; }

    public int? SoLuongLoi { get; set; }

    public string? GhiChu { get; set; }

    public int? IdNguoiKiem { get; set; }

    public string? TenNguoiKiem { get; set; }
}
