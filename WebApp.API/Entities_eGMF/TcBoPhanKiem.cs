using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class TcBoPhanKiem
{
    public long IdboPhan { get; set; }

    public string? TenVietTat { get; set; }

    public string? TenDayDu { get; set; }

    public string? MaBoPhan { get; set; }

    public long? NguoiPhuTrach { get; set; }

    public long? IdcongThucKiem { get; set; }

    public string? Color { get; set; }

    public virtual ICollection<TcBoPhanKiemNhanVien> TcBoPhanKiemNhanViens { get; set; } = new List<TcBoPhanKiemNhanVien>();
}
