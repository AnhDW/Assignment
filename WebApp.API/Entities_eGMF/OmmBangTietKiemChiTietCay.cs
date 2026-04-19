using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmBangTietKiemChiTietCay
{
    public long ChiTietCayId { get; set; }

    public long? ChiTietId { get; set; }

    public string? Barcode { get; set; }

    public double? SoLuong { get; set; }

    public virtual OmmBangTietKiemChiTiet? ChiTiet { get; set; }
}
