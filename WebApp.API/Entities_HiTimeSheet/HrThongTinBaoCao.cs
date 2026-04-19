using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrThongTinBaoCao
{
    public int Id { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public int? LuyKeTuyenDung { get; set; }

    public int? LuyKeNghiViec { get; set; }
}
