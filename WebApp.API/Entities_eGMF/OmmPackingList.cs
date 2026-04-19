using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPackingList
{
    public long Pklid { get; set; }

    public string? MaHangPo { get; set; }

    public string? Gach { get; set; }

    public string? NuocXuat { get; set; }

    public string? TenHangHoa { get; set; }

    public long? Poid { get; set; }

    public long? Khid { get; set; }

    public string? GhiChu { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? TrangThai { get; set; }

    public string? MaHangCum { get; set; }

    public string? Dvt { get; set; }

    public long? ItemId { get; set; }

    public string? PoshipmentDoKim { get; set; }

    public virtual ICollection<OmmPackingListGroup> OmmPackingListGroups { get; set; } = new List<OmmPackingListGroup>();
}
