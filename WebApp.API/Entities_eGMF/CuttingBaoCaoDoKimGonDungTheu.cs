using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingBaoCaoDoKimGonDungTheu
{
    public long Id { get; set; }

    public long? MayId { get; set; }

    public string? SoMay { get; set; }

    public long? Dhid { get; set; }

    public string? MaHang { get; set; }

    public string? NhomPo { get; set; }

    public string? Style { get; set; }

    public string? NguoiKiem { get; set; }

    public int? SoLuongSp { get; set; }

    public int? TongSoChiTiet { get; set; }
}
