using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvSoDoChuyenMuiTen
{
    public long Id { get; set; }

    public Guid? SoDoChuyen { get; set; }

    public string? ImageName { get; set; }

    public double? Px { get; set; }

    public double? Py { get; set; }

    public double? SizeW { get; set; }

    public double? SizeH { get; set; }
}
