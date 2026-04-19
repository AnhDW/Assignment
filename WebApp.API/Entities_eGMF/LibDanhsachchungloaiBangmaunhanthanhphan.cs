using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDanhsachchungloaiBangmaunhanthanhphan
{
    public int Id { get; set; }

    public string? MaChungLoai { get; set; }

    public int? Stt { get; set; }

    public string? TenChungLoai { get; set; }

    public long? Clvtid { get; set; }
}
