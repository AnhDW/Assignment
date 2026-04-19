using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LogisticTrangthai
{
    public long IdtrangThai { get; set; }

    public string? TenTrangThai { get; set; }

    public string? MoTa { get; set; }

    public int? ThuTu { get; set; }
}
