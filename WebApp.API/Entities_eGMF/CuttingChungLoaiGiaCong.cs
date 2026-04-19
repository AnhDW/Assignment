using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingChungLoaiGiaCong
{
    public long Id { get; set; }

    public string? MaChungLoai { get; set; }

    public long? Dhid { get; set; }
}
