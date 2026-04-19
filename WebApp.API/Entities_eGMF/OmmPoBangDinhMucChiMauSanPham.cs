using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPoBangDinhMucChiMauSanPham
{
    public long Id { get; set; }

    public long? ChiTietPhoiChi { get; set; }

    public string? MauSanPham { get; set; }

    public float? DinhMucChi { get; set; }
}
