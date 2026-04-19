using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ChHoSoCongTy
{
    public Guid Oid { get; set; }

    public int? Color { get; set; }

    public string? TenCongTy { get; set; }

    public string? TenCongTyEng { get; set; }

    public string? DiaChi { get; set; }

    public string? DienThoai { get; set; }

    public string? Fax { get; set; }

    public string? Email { get; set; }

    public string? MaSoThue { get; set; }

    public string? Wesite { get; set; }

    public byte[]? Logo { get; set; }

    public string? Slogan { get; set; }

    public string? NguoiDaiDien { get; set; }

    public string? DiaChiNguoiDaiDien { get; set; }

    public string? CmndnguoiDaiDien { get; set; }

    public string? ChucVuNguoiDaiDien { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? OptimisticLockField { get; set; }

    public string? Apilink { get; set; }

    public string? ApilinkUpload { get; set; }

    public string? UserRoot { get; set; }

    public string? PassUserRoot { get; set; }

    public virtual Employee? CreatedByNavigation { get; set; }

    public virtual ICollection<DmXiNghiep> DmXiNghieps { get; set; } = new List<DmXiNghiep>();

    public virtual Employee? UpdatedByNavigation { get; set; }
}
