namespace WebApp.API.Entities_HiTimeSheet
{
    public class HrNhanVienLichSuChuyenPhongViTri
    {
        public long Id { get; set; }
        public string SoThe { get; set; }
        public long PhongBanId { get; set; }
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public bool? TT7 { get; set; }
        public bool? NCN { get; set; }
        public bool? KhongChamCong { get; set; }
        public bool? NCT { get; set; }
        public bool? KiemHoa { get; set; }
        public bool? DuPhong { get; set; }
        public bool? ToTruong { get; set; }
        public bool IsActived { get; set; }
        public DateTime NgayTao { get; set; }
        public string NguoiChot {  get; set; }
    }
}
