using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CapNhatNgayYeuCauGiaCong
{
    public long Id { get; set; }

    public long? BarCodeId { get; set; }

    public string? BarCode { get; set; }

    public string? MaHang { get; set; }

    public DateTime? NgayXacNhanGiaCongVeKeHoach { get; set; }

    public string? NguoiCapNhat { get; set; }

    public DateTime? NgayCapNhat { get; set; }
}
