using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class TcBoPhanXiNghiep
{
    public long Idbpxn { get; set; }

    public string? MaBoPhan { get; set; }

    public string? TenBoPhan { get; set; }

    public long? IdxiNghiep { get; set; }

    public long? IdboPhanDuocKiem { get; set; }

    public int? Stt { get; set; }
}
