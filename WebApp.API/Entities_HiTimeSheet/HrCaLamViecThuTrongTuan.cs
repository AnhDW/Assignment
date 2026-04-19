using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrCaLamViecThuTrongTuan
{
    public int Id { get; set; }

    public string? MaCa { get; set; }

    public int? TuGio { get; set; }

    public int? TuPhut { get; set; }

    public int? DenGio { get; set; }

    public int? DenPhut { get; set; }

    public int? TongSoPhut { get; set; }

    public int? SoPhutGiaiLao { get; set; }

    public string? ThuTrongTuan { get; set; }

    public int? Thu { get; set; }

    public int? CaCom { get; set; }

    public int? GioLamThem { get; set; }

    public bool? IsCa3 { get; set; }

    public virtual ICollection<HrCaLamViecThuTrongTuanNhanVien2023> HrCaLamViecThuTrongTuanNhanVien2023s { get; set; } = new List<HrCaLamViecThuTrongTuanNhanVien2023>();

    public virtual ICollection<HrCaLamViecThuTrongTuanNhanVien2024> HrCaLamViecThuTrongTuanNhanVien2024s { get; set; } = new List<HrCaLamViecThuTrongTuanNhanVien2024>();

    public virtual HrCaLamViec? MaCaNavigation { get; set; }
}
