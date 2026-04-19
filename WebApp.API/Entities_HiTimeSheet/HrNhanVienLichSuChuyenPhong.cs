namespace WebApp.API.Entities_HiTimeSheet
{
    public class HrNhanVienLichSuChuyenPhong
    {
        public long Id { get; set; }
        public string SoThe {  get; set; }
        public long PhongBanId { get; set; }
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public bool IsActived { get; set; }
    }
}
