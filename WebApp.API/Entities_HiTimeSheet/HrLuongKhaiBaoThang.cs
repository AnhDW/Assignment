using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrLuongKhaiBaoThang
{
    public int Id { get; set; }

    public DateOnly? Thang { get; set; }

    public int? SoGioLamViec { get; set; }

    public int? TienXang { get; set; }

    public int? TienAn { get; set; }
}
