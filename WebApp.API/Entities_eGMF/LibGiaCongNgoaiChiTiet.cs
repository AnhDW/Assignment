using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibGiaCongNgoaiChiTiet
{
    public int Id { get; set; }

    public long? MasterId { get; set; }

    public string? MaGiaCong { get; set; }

    public string? TenGiaCong { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? KhidLocal { get; set; }

    public string? NhaMay { get; set; }
}
