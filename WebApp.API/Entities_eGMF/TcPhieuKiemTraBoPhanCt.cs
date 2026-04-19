using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class TcPhieuKiemTraBoPhanCt
{
    public long IdphieuCt { get; set; }

    public long? Idphieu { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public long? NguoiCapNhat { get; set; }

    public int? IdtrangThai { get; set; }

    public string? GhiChu { get; set; }

    public long? IdtieuChuan { get; set; }

    public long? IdloaiTieuChuan { get; set; }

    public float? Diem { get; set; }

    public long? IdboPhanKiem { get; set; }

    public int? Stt { get; set; }

    public int? IdnguoiKiem { get; set; }

    public float? DiemTru { get; set; }

    public DateTime? NgayKhacPhuc { get; set; }

    public DateTime? NgayKiemTra { get; set; }

    public long? IdtrangThaiKt { get; set; }

    public virtual TcPhieuKiemTraBoPhan? IdphieuNavigation { get; set; }

    public virtual ICollection<TcPhieuKiemTraBoPhanCtHinhAnh> TcPhieuKiemTraBoPhanCtHinhAnhs { get; set; } = new List<TcPhieuKiemTraBoPhanCtHinhAnh>();
}
