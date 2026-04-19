using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingListDanhSoChiTietPo
{
    public long Id { get; set; }

    public long? ChiTietId { get; set; }

    public string? Pono { get; set; }

    public int? SoLuong { get; set; }

    public int? SoBanMay { get; set; }

    public int? SoBanCat { get; set; }

    public long? PhieuHachToanId { get; set; }

    public long? Poid { get; set; }
}
