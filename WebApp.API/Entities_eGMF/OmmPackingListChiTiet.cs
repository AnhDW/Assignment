using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPackingListChiTiet
{
    public long Ctpklid { get; set; }

    public long? Pklid { get; set; }

    public string? TenSize { get; set; }

    public string? KichThuocThung { get; set; }

    public int? Ctns { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public int? Stt { get; set; }

    public int? SoLuong { get; set; }

    public long? Gpklid { get; set; }

    public virtual OmmPackingListGroup? Gpkl { get; set; }
}
