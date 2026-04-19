using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LogisticGiaonhan
{
    public long IdgiaoNhan { get; set; }

    public long? IdnhaCungUng { get; set; }

    public long? Idxe { get; set; }

    public long? IdtaiXe { get; set; }

    public DateTime? NgayGiao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public long? IdtrangThai { get; set; }

    public string? MaGiaoNhan { get; set; }
}
