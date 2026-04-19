using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrCaLamViec
{
    public int Id { get; set; }

    public string MaCa { get; set; } = null!;

    public string? TenCa { get; set; }

    public bool? IsCa3 { get; set; }

    public virtual ICollection<HrCaLamViecThuTrongTuan> HrCaLamViecThuTrongTuans { get; set; } = new List<HrCaLamViecThuTrongTuan>();
}
