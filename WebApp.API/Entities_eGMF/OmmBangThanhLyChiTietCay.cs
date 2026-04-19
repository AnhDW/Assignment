using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmBangThanhLyChiTietCay
{
    public long ChiTietCayId { get; set; }

    public long? ChiTietId { get; set; }

    public string? Barcode { get; set; }

    public double? SoLuong { get; set; }

    public string? MaVatTu { get; set; }

    public string? Item { get; set; }

    public string? MaMau { get; set; }

    public string? DienGiai { get; set; }

    public virtual OmmBangThanhLyChiTiet? ChiTiet { get; set; }
}
