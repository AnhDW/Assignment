using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPoSizeBreakDownGopSanLuong
{
    public long Id { get; set; }

    public long? Poid { get; set; }

    public string? MauSanPham { get; set; }

    public string? NhomHachToan { get; set; }

    public string? MauGop { get; set; }

    public string? MaGhepVatTu { get; set; }

    public long? Dhid { get; set; }

    public string? Pogop { get; set; }
}
