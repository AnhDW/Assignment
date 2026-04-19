using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPackingListGroup
{
    public long Gpklid { get; set; }

    public long? Pklid { get; set; }

    public int? CartonFrom { get; set; }

    public int? CartonTo { get; set; }

    public string? MaMau { get; set; }

    public string? KichThuocThung { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public int? TongSoKien { get; set; }

    public double? Nw { get; set; }

    public double? Gw { get; set; }

    public virtual ICollection<OmmPackingListChiTietBarCodeCurr> OmmPackingListChiTietBarCodeCurrs { get; set; } = new List<OmmPackingListChiTietBarCodeCurr>();

    public virtual ICollection<OmmPackingListChiTietBarCode> OmmPackingListChiTietBarCodes { get; set; } = new List<OmmPackingListChiTietBarCode>();

    public virtual ICollection<OmmPackingListChiTiet> OmmPackingListChiTiets { get; set; } = new List<OmmPackingListChiTiet>();

    public virtual OmmPackingList? Pkl { get; set; }
}
