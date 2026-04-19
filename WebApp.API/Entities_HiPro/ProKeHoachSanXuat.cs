using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProKeHoachSanXuat
{
    public long Id { get; set; }

    public DateTime? NgaySanXuat { get; set; }

    public int? SoLuongYeuCau { get; set; }

    public int? TinhTrang { get; set; }

    public string? GhiChu { get; set; }

    public int? Sam { get; set; }

    public int? LotNo { get; set; }

    public long? ProChuyenId { get; set; }

    public long? ProSanPhamId { get; set; }

    public Guid? OidMapping { get; set; }

    public bool? IsActived { get; set; }

    public DateTime? ActiveTime { get; set; }

    public bool? IsCompleted { get; set; }

    public DateTime? CompleteTime { get; set; }

    public int? Stt { get; set; }

    public string? GhiChuTrenBaoCao { get; set; }

    public int? TongMayRa { get; set; }

    public int? BoSungSlmayRa { get; set; }

    public int? BoSungSlnhapKho { get; set; }

    public long? GiaCapNhat { get; set; }

    public string? MaChungLoaiChiTiet { get; set; }

    public bool? IsAnCongTru { get; set; }

    public int? SoBamAnLuong { get; set; }

    public string? TinhTrangSoBamAnLuong { get; set; }

    public int? SoBamThucTe { get; set; }

    public int? SoBamAnLuong1 { get; set; }

    public double? KeHoachTrongNgay { get; set; }

    public virtual ProChuyen? ProChuyen { get; set; }

    public virtual ICollection<ProNscl> ProNscls { get; set; } = new List<ProNscl>();

    public virtual ProSanPham? ProSanPham { get; set; }

    public virtual ICollection<ThongSoThucThi> ThongSoThucThis { get; set; } = new List<ThongSoThucThi>();
}
