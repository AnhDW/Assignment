using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class TcBoPhanDuocKiem
{
    public long IdboPhan { get; set; }

    public string? TenVietTat { get; set; }

    public string? TenDayDu { get; set; }

    public string? MaBoPhan { get; set; }

    public long? NguoiPhuTrach { get; set; }
}
