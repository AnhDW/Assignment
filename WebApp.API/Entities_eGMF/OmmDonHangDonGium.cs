using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangDonGium
{
    public long Id { get; set; }

    public long? Dhid { get; set; }

    public string? MaChungLoai { get; set; }

    public double? DonGia { get; set; }
}
