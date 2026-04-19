using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProLaodongChamcong
{
    public string? UserNo { get; set; }

    public int? UserId { get; set; }

    public DateTime? Ngay { get; set; }

    public string? Ipadress { get; set; }

    public DateTime NgayTao { get; set; }
}
