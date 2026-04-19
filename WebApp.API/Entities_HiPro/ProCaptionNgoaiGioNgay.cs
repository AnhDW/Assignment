using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProCaptionNgoaiGioNgay
{
    public long Id { get; set; }

    public DateTime? Ngay { get; set; }

    public string? Caption { get; set; }
}
