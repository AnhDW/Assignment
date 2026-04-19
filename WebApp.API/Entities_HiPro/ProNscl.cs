using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProNscl
{
    public long Id { get; set; }

    public string? TaiKhoan { get; set; }

    public DateTime? NgaySanXuat { get; set; }

    public int? Stt { get; set; }

    public int? MucTieuNgay { get; set; }

    public int? ThucHienNgay { get; set; }

    public int? LoiNgay { get; set; }

    public int? SuaNgay { get; set; }

    public int? BtpCap { get; set; }

    public int Qty1H { get; set; }

    public int Qty2H { get; set; }

    public int Qty3H { get; set; }

    public int Qty4H { get; set; }

    public int Qty5H { get; set; }

    public int Qty6H { get; set; }

    public int Qty7H { get; set; }

    public int Qty8H { get; set; }

    public int Qty9H { get; set; }

    public int Qty10H { get; set; }

    public int Qty11H { get; set; }

    public int Qty12H { get; set; }

    public int Qty13H { get; set; }

    public int Qty14H { get; set; }

    public int Reject1H { get; set; }

    public int Reject2H { get; set; }

    public int Reject3H { get; set; }

    public int Reject4H { get; set; }

    public int Reject5H { get; set; }

    public int Reject6H { get; set; }

    public int Reject7H { get; set; }

    public int Reject8H { get; set; }

    public int Reject9H { get; set; }

    public int Reject10H { get; set; }

    public int Reject11H { get; set; }

    public int Reject12H { get; set; }

    public int Reject13H { get; set; }

    public int Reject14H { get; set; }

    public int Man1H { get; set; }

    public int Man2H { get; set; }

    public int Man3H { get; set; }

    public int Man4H { get; set; }

    public int Man5H { get; set; }

    public int Man6H { get; set; }

    public int Man7H { get; set; }

    public int Man8H { get; set; }

    public int Man9H { get; set; }

    public int Man10H { get; set; }

    public int Man11H { get; set; }

    public int Man12H { get; set; }

    public int Man13H { get; set; }

    public int Man14H { get; set; }

    public int ManOnly7Hours { get; set; }

    public int Fix1H { get; set; }

    public int Fix2H { get; set; }

    public int Fix3H { get; set; }

    public int Fix4H { get; set; }

    public int Fix5H { get; set; }

    public int Fix6H { get; set; }

    public int Fix7H { get; set; }

    public int Fix8H { get; set; }

    public int Fix9H { get; set; }

    public int Fix10H { get; set; }

    public int Fix11H { get; set; }

    public int Fix12H { get; set; }

    public int Fix13H { get; set; }

    public int Fix14H { get; set; }

    public long? ProKeHoachSanXuatId { get; set; }

    public long? ProCheckPointId { get; set; }

    public DateTime? NgayTao { get; set; }

    public int Qty1H1 { get; set; }

    public int Qty2H1 { get; set; }

    public int Qty3H1 { get; set; }

    public int Qty4H1 { get; set; }

    public int Qty5H1 { get; set; }

    public int Qty6H1 { get; set; }

    public int Qty7H1 { get; set; }

    public int Qty8H1 { get; set; }

    public int Qty9H1 { get; set; }

    public int Qty10H1 { get; set; }

    public int Qty11H1 { get; set; }

    public int Qty12H1 { get; set; }

    public int Qty13H1 { get; set; }

    public int Qty14H1 { get; set; }

    public virtual ProCheckPoint? ProCheckPoint { get; set; }

    public virtual ProKeHoachSanXuat? ProKeHoachSanXuat { get; set; }

    public virtual ICollection<ProNsclChiTietLoi> ProNsclChiTietLois { get; set; } = new List<ProNsclChiTietLoi>();
}
