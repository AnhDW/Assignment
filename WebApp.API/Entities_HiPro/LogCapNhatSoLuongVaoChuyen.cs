using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class LogCapNhatSoLuongVaoChuyen
{
    public long Id { get; set; }

    public long? IdProKiemVuot { get; set; }

    public string? NguoiCapNhat { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public string? MaHang { get; set; }

    public int? SoLuongTruoc { get; set; }

    public int? SoLuongSau { get; set; }
}
