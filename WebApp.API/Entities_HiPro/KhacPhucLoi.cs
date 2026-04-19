using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class KhacPhucLoi
{
    public long Id { get; set; }

    public string? MaKp { get; set; }

    public string? TenKp { get; set; }

    public string? NguoiTao { get; set; }

    public string? NgayTao { get; set; }

    public int? UserId { get; set; }

    public virtual ICollection<GyclKhacPhuc> GyclKhacPhucs { get; set; } = new List<GyclKhacPhuc>();
}
