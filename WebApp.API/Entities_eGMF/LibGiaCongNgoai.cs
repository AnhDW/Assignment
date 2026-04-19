using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibGiaCongNgoai
{
    public long Gcnid { get; set; }

    public string? MaGiaCong { get; set; }

    public string? TenGiaCong { get; set; }

    public int? SoNgayToiDa { get; set; }

    public int? SoNgayTruocVaoChuyen { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public long? KhidLocal { get; set; }

    public string? NhaMay { get; set; }
}
