using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ThuVienLoi
{
    public long Id { get; set; }

    public string? MaLoi { get; set; }

    public string? TenLoi { get; set; }

    public string? NguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public int? UserId { get; set; }

    public virtual ICollection<GyclKhacPhuc> GyclKhacPhucs { get; set; } = new List<GyclKhacPhuc>();
}
