using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingHoachToanLuuKhaiBaoListDanhSo
{
    public long Id { get; set; }

    public string? TableSchema { get; set; }

    public byte[]? TableValue { get; set; }

    public long? MasterId { get; set; }

    public string? TableType { get; set; }

    public long? ChuyenId { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? NguoiTao { get; set; }
}
