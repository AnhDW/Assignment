using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class SysChucNangChiTiet
{
    public long Cid { get; set; }

    public long? Cnid { get; set; }

    public string? TenChucNang { get; set; }

    public string? TenNut { get; set; }

    public string? SuKien { get; set; }

    public string? PhimTat { get; set; }

    public int? SoThuTu { get; set; }

    public string? HinhAnh { get; set; }

    public string? TenForm { get; set; }

    public string? MoTa { get; set; }

    public int? CapMenu { get; set; }

    public virtual SysChucNangModule? Cn { get; set; }
}
