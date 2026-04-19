using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDanhMucKhoNhaMay
{
    public int Id { get; set; }

    public int? IdHinhThucNx { get; set; }

    public string? MaKho { get; set; }

    public string? TenKho { get; set; }

    public bool? IsActive { get; set; }

    public string? GhiChu { get; set; }

    public string? MaKhoCha { get; set; }

    public string? DiaChi { get; set; }
}
