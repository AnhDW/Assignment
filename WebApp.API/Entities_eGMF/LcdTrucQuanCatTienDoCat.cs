using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LcdTrucQuanCatTienDoCat
{
    public long Id { get; set; }

    public int? Stt { get; set; }

    public string? MaHang { get; set; }

    public string? NhomPo { get; set; }

    public int? SoLuong { get; set; }

    public int? DongBoNguyenLieu { get; set; }

    public int? Trai { get; set; }

    public int? Cat { get; set; }

    public int? PhoiBo { get; set; }

    public int? DanhSoThayThay { get; set; }

    public int? BtpdongBo { get; set; }

    public int? BtpgiaoChuyen { get; set; }

    public int? BtpchuaGiaoChuyen { get; set; }

    public int? ChuaCat { get; set; }

    public int? PhanTramBtpdongBo { get; set; }

    public DateTime? Ngay { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Vtid { get; set; }

    public float? DinhMucVai { get; set; }

    public float? SoLuongGiamDinh { get; set; }

    public long? Dhid { get; set; }

    public int? Thang { get; set; }

    public int? Nam { get; set; }

    public bool? IsVisible { get; set; }

    public bool? IsViewLcd { get; set; }

    public DateTime? NgayHoanThanh { get; set; }
}
