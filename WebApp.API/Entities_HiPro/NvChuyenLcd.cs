using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvChuyenLcd
{
    public int Id { get; set; }

    public string? TenChuyen { get; set; }

    public bool? IsUpdate { get; set; }
}
