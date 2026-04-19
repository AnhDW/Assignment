using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibLoaiTangDinhMuc
{
    public long LoaiTangDinhMucId { get; set; }

    public string? TenLoai { get; set; }

    public int? LoaiHinh { get; set; }
}
