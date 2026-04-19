using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibXeHinhAnh
{
    public int Id { get; set; }

    public string? SoXe { get; set; }

    public byte[]? HinhXe { get; set; }
}
