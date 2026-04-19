using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class MucTieuNgayNhapTay
{
    public long Id { get; set; }

    public string? MaHang { get; set; }

    public string? CumPo { get; set; }

    public string? Chuyen { get; set; }

    public int? MucTieu { get; set; }

    public DateTime? Ngay { get; set; }

    public long? ChuyenId { get; set; }
}
