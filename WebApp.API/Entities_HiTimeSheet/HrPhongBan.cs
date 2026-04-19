using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrPhongBan
{
    public long Id { get; set; }

    public int? IdCu { get; set; }

    public string? MaPhongBan { get; set; }

    public string? TenPhongBan { get; set; }

    public long? ParentId { get; set; }

    public int? Stt { get; set; }

    public long? PhongBanCap1 { get; set; }

    public int? CaCom { get; set; }

    public string? PhuTrach { get; set; }

    public bool? IsActived { get; set; }

    public string? MaChuyen { get; set; }
}
