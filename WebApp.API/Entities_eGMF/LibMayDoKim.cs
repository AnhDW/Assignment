using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibMayDoKim
{
    public long Mcid { get; set; }

    public string? MaMay { get; set; }

    public string? TenMay { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? Model { get; set; }

    public long? Nccid { get; set; }

    public virtual ICollection<FgDoKim> FgDoKims { get; set; } = new List<FgDoKim>();
}
