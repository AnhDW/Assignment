using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrNhanVienComChay
{
    public long Id { get; set; }

    public string? SoThe { get; set; }

    public bool? AnChayTruong { get; set; }

    public bool? Ngay14 { get; set; }

    public bool? Ngay15 { get; set; }

    public bool? Ngay30 { get; set; }

    public bool? Ngay1 { get; set; }
}
