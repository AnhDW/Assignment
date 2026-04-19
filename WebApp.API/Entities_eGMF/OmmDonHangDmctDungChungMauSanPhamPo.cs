using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangDmctDungChungMauSanPhamPo
{
    public long Id { get; set; }

    public long? Dhid { get; set; }

    public string? MauSanPham { get; set; }

    public int? NhomTiLe { get; set; }

    public string? Pono { get; set; }

    public long? Poid { get; set; }
}
