using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPoBangDinhMucChi
{
    public long Id { get; set; }

    public long? VtidChi { get; set; }

    public long? VtidNpl { get; set; }

    public long? Poid { get; set; }

    public bool? IsChecked { get; set; }

    public long? Ctpoid { get; set; }

    public long? Nplcha { get; set; }
}
