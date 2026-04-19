using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmKeHoachThangGiaoUsd
{
    public long Id { get; set; }

    public DateTime? ThangSanXuat { get; set; }

    public decimal? GiaTriUsd { get; set; }
}
