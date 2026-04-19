using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProLaoDongLichSuChuyen
{
    public long Id { get; set; }

    public string? SoThe { get; set; }

    public DateTime? NgayChuyen { get; set; }

    public string? NguoiChuyen { get; set; }

    public string? TuChuyen { get; set; }

    public string? DenChuyen { get; set; }
}
