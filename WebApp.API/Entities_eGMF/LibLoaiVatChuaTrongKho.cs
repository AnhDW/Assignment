using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibLoaiVatChuaTrongKho
{
    public int Id { get; set; }

    public string? MaLoai { get; set; }

    public string? TenLoai { get; set; }
}
