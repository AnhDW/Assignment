using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class ADanhmucnguyenlieuBchaiquanIndex
{
    public long Vtid { get; set; }

    public string LoaiHopDong { get; set; } = null!;

    public string MaVatTuVietTien { get; set; } = null!;

    public string LoaiHinhVt { get; set; } = null!;
}
