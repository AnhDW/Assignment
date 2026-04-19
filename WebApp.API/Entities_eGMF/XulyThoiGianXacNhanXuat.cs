using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class XulyThoiGianXacNhanXuat
{
    public int Id { get; set; }

    public string? SoPhieuXuat { get; set; }

    public string? SoPhieuSoan { get; set; }

    public DateTime? ThoiGianXacNhanXuatOld { get; set; }

    public DateTime? ThoiGianXacNhanXuat { get; set; }

    public int? DaXuLy { get; set; }
}
