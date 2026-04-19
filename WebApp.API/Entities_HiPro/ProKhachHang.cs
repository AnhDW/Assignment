using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProKhachHang
{
    public long Id { get; set; }

    public string? Ten { get; set; }

    public string? Nhom { get; set; }

    public string? DiaChi { get; set; }

    public Guid? OidMapping { get; set; }

    public virtual ICollection<ProSanPham> ProSanPhams { get; set; } = new List<ProSanPham>();
}
