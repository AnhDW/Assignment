using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibViTriKho
{
    public long Vtid { get; set; }

    public string? TenViTri { get; set; }

    public long? Kid { get; set; }

    public long? ParentId { get; set; }

    public string? MoTa { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? ViTriTrenGui { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsVisible { get; set; }

    public int? KichThuocX { get; set; }

    public int? KichThuocY { get; set; }

    public long MaViTri { get; set; }

    public double? SucChua { get; set; }

    public string? TenViTriCha { get; set; }

    public virtual LibDanhSachKho? KidNavigation { get; set; }
}
