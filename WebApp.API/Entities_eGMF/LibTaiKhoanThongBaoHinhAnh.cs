using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibTaiKhoanThongBaoHinhAnh
{
    public long Id { get; set; }

    public string? ImageUrl { get; set; }

    public long? Mid { get; set; }

    public string? Title { get; set; }
}
