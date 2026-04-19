using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangNangLucGiaCong
{
    public long Id { get; set; }

    public long? Dhid { get; set; }

    public string? MaHang { get; set; }

    public string? Dvgcid { get; set; }

    public int? NangLucGiaCongNgay { get; set; }

    public int? NhuCauChuyenNgay { get; set; }

    public virtual OmmDonHang? Dh { get; set; }
}
