using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibPhongBan
{
    public long PbId { get; set; }

    public string? MaPhongBan { get; set; }

    public string? TenPhongBan { get; set; }

    public string? PhuTrach { get; set; }

    public long? PhuTrachId { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public virtual ICollection<LibNhanVien> LibNhanViens { get; set; } = new List<LibNhanVien>();
}
