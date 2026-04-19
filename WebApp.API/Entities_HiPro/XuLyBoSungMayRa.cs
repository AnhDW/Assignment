using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class XuLyBoSungMayRa
{
    public int Id { get; set; }

    public int? Sttchuyen { get; set; }

    public string? MaHang { get; set; }

    public string? CumPo { get; set; }

    public int? MayRa { get; set; }
}
