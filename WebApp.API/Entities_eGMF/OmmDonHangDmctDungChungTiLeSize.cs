using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangDmctDungChungTiLeSize
{
    public long Id { get; set; }

    public long? IdDungChung { get; set; }

    public string? TenSize { get; set; }

    public int? Stt { get; set; }

    public int? TiLe { get; set; }

    public double? DaiSoDo { get; set; }

    public int? ThuTuSoDo { get; set; }

    public virtual OmmDonHangDmctDungChung? IdDungChungNavigation { get; set; }
}
