using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibCongViecBoPhan
{
    public long Covid { get; set; }

    public string? TenCongViec { get; set; }

    public string? MaCongViec { get; set; }

    public long? BoPhanId { get; set; }

    public string? TenBoPhan { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }
}
