using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ThongSoDoSpPo
{
    public long Id { get; set; }

    public string? Note { get; set; }

    public long? DungSaiId { get; set; }

    public long? DungSaiIdMax { get; set; }

    public long? ThongSoDoId { get; set; }

    public long? ProSanPhamPoId { get; set; }

    public long? QuyCachDoId { get; set; }

    public string Donvido { get; set; } = null!;

    public string? Rap { get; set; }

    public long? Stt { get; set; }

    public int? DaBanHanh { get; set; }

    public DateTime? NgayBanHanh { get; set; }

    public DateTime? NgayMoKhoa { get; set; }

    public string? NguoiBanHanh { get; set; }

    public string? NguoiMoKhoa { get; set; }

    public bool? Revised { get; set; }

    public string? Machungloai { get; set; }
}
