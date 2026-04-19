using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProChungLoaiSanPham
{
    public long Id { get; set; }

    public string? TenChungLoai { get; set; }

    public Guid? OidMapping { get; set; }

    public virtual ICollection<ProSanPham> ProSanPhams { get; set; } = new List<ProSanPham>();
}
