using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class SysChucNangModule
{
    public long Cnid { get; set; }

    public string? TenChucNang { get; set; }

    public string? TenNut { get; set; }

    public long? Mid { get; set; }

    public string? SuKien { get; set; }

    public string? TenFormChinh { get; set; }

    public int? SoThuTu { get; set; }

    public string? Icon { get; set; }

    public virtual ICollection<SysChucNangChiTiet> SysChucNangChiTiets { get; set; } = new List<SysChucNangChiTiet>();

    public virtual ICollection<LibTaiKhoan> Tks { get; set; } = new List<LibTaiKhoan>();
}
