using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgQuanLyDoiXe
{
    public long Id { get; set; }

    public string? SoXe { get; set; }

    public DateTime? NgayVao { get; set; }

    public DateTime? NgayRa { get; set; }
}
