using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class XuLyNccPhieuGiamDinh
{
    public long Id { get; set; }

    public string? SoPhieu { get; set; }

    public string? MaHang { get; set; }

    public string? MaNpl { get; set; }

    public string? ChungLoai { get; set; }

    public long? IdNcc { get; set; }

    public string? TenNcc { get; set; }
}
