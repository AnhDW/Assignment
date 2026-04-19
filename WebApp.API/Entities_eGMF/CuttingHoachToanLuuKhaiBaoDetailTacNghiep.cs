using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingHoachToanLuuKhaiBaoDetailTacNghiep
{
    public long Id { get; set; }

    public int? MasterId { get; set; }

    public int? Stt { get; set; }

    public string? MaVatTus { get; set; }

    public string? Mau { get; set; }

    public string? Order { get; set; }
}
