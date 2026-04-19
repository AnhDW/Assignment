using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class PhieuKiemChatLuongTraiVaiCatMaster
{
    public long Id { get; set; }

    public string? SoPhieu { get; set; }

    public long? IdPhieuHoachToan { get; set; }

    public DateTime? NgayCat { get; set; }

    public int? SoLuong { get; set; }

    public string? HuongTraiVai { get; set; }

    public string? NguoiKiemTra { get; set; }

    public long? IdNguoiKiemTra { get; set; }

    public DateTime? NgayKiemTra { get; set; }
}
