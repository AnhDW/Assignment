using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingBtpKiemTraChatLuongChiTietLoi
{
    public long Id { get; set; }

    public long? IdKiemTraChiTiet { get; set; }

    public string? NhomLoi { get; set; }

    public long? IdLoi { get; set; }

    public int? SoLuongLoi { get; set; }
}
