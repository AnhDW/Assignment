using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangDmctDungChungMauSanPham
{
    public long Id { get; set; }

    public string? MauSanPham { get; set; }

    public long? IdTiLe { get; set; }

    public int? NhomTiLe { get; set; }

    public virtual OmmDonHangDmctDungChung? IdTiLeNavigation { get; set; }
}
