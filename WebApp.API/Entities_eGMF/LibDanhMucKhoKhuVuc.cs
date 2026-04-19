using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDanhMucKhoKhuVuc
{
    public long Id { get; set; }

    public string? TenKhuVuc { get; set; }

    public double? DienTich { get; set; }

    public long? Kid { get; set; }

    public string? Color { get; set; }

    public virtual LibDanhSachKho? KidNavigation { get; set; }
}
