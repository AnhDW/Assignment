using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProAql
{
    public long Id { get; set; }

    public string? Aql { get; set; }

    public int? SoLuongDonHangTu { get; set; }

    public int? SoLuongDonHangDen { get; set; }

    public int? SoLuongKiem { get; set; }

    public int? SoLuongSeFail { get; set; }

    public int? SoLuongSePass { get; set; }
}
