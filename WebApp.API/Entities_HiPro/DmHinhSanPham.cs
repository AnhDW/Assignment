using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmHinhSanPham
{
    public Guid Oid { get; set; }

    public string? Url { get; set; }

    public bool? HinhMatTruoc { get; set; }

    public Guid? SanPham { get; set; }

    public int? OptimisticLockField { get; set; }

    public string? ChungLoaiChiTiet { get; set; }

    public virtual DmSanPham? SanPhamNavigation { get; set; }
}
