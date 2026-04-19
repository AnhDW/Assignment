using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingPhieuGiacSoDo
{
    public int Id { get; set; }

    public string? SoPhieu { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? NguoiTao { get; set; }

    public long? Tkid { get; set; }

    public long? NhomCatId { get; set; }

    public long? Dhid { get; set; }

    public string? Poids { get; set; }

    public string? TrangThai { get; set; }

    public string? SuDungRap { get; set; }

    public int? SoLuong { get; set; }
}
