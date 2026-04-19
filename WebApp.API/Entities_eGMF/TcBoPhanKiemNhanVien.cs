using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class TcBoPhanKiemNhanVien
{
    public long Idbpknv { get; set; }

    public long? IdnhanVien { get; set; }

    public long? IdboPhan { get; set; }

    public virtual TcBoPhanKiem? IdboPhanNavigation { get; set; }
}
