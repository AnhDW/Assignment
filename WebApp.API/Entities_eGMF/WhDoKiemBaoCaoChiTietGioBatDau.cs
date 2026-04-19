using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhDoKiemBaoCaoChiTietGioBatDau
{
    public long Id { get; set; }

    public bool? IsT7 { get; set; }

    public long? May { get; set; }

    public DateTime? GioBatDau { get; set; }

    public int? Lan { get; set; }
}
