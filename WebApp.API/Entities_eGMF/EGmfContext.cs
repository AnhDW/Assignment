using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApp.API.Entities_eGMF;

public partial class EGmfContext : DbContext
{
    public EGmfContext()
    {
    }

    public EGmfContext(DbContextOptions<EGmfContext> options)
        : base(options)
    {
    }

    public virtual DbSet<A0QuetBarcodeXong> A0QuetBarcodeXongs { get; set; }

    public virtual DbSet<A1BaocaothanhphamXong> A1BaocaothanhphamXongs { get; set; }

    public virtual DbSet<A2Pro3t> A2Pro3ts { get; set; }

    public virtual DbSet<A4PhieuGiamDinhXuLy> A4PhieuGiamDinhXuLies { get; set; }

    public virtual DbSet<A5PhieuGiamDinhXuLy> A5PhieuGiamDinhXuLies { get; set; }

    public virtual DbSet<A7XoaSongsong> A7XoaSongsongs { get; set; }

    public virtual DbSet<A8XacnhanSoan> A8XacnhanSoans { get; set; }

    public virtual DbSet<A9Phieuthanhly> A9Phieuthanhlies { get; set; }

    public virtual DbSet<ADanhmucnguyenlieuBchaiquan> ADanhmucnguyenlieuBchaiquans { get; set; }

    public virtual DbSet<ADanhmucnguyenlieuBchaiquanIndex> ADanhmucnguyenlieuBchaiquanIndices { get; set; }

    public virtual DbSet<ADanhmucnguyenlieuBchaiquanNew> ADanhmucnguyenlieuBchaiquanNews { get; set; }

    public virtual DbSet<ADanhmucnguyenlieuBchaiquanNew1> ADanhmucnguyenlieuBchaiquanNew1s { get; set; }

    public virtual DbSet<ADanhmucphulieuBchaiquan> ADanhmucphulieuBchaiquans { get; set; }

    public virtual DbSet<AHang3taicho> AHang3taichos { get; set; }

    public virtual DbSet<AHangsiv> AHangsivs { get; set; }

    public virtual DbSet<AXulyketoanBaocaosivNpl> AXulyketoanBaocaosivNpls { get; set; }

    public virtual DbSet<AXulyketoanBaocaosivTp> AXulyketoanBaocaosivTps { get; set; }

    public virtual DbSet<AXulyketoanDanhmucQuidoiItem> AXulyketoanDanhmucQuidoiItems { get; set; }

    public virtual DbSet<AXulyketoanKhongxoa> AXulyketoanKhongxoas { get; set; }

    public virtual DbSet<AXulyketoanKhothanhpham> AXulyketoanKhothanhphams { get; set; }

    public virtual DbSet<AXulyketoanKhothanhphamXuatkho> AXulyketoanKhothanhphamXuatkhos { get; set; }

    public virtual DbSet<AXulyketoanNguyenphulieuThanhly> AXulyketoanNguyenphulieuThanhlies { get; set; }

    public virtual DbSet<AXulyketoanPhulieu122021> AXulyketoanPhulieu122021s { get; set; }

    public virtual DbSet<AXulyketoanPhulieuKhongxoa> AXulyketoanPhulieuKhongxoas { get; set; }

    public virtual DbSet<AXulyketoanPhulieuKhongxoaThuvien> AXulyketoanPhulieuKhongxoaThuviens { get; set; }

    public virtual DbSet<ActiveChucNang> ActiveChucNangs { get; set; }

    public virtual DbSet<BcBaoCaoHaiQuanBtp> BcBaoCaoHaiQuanBtps { get; set; }

    public virtual DbSet<BcBaoCaoHaiQuanNguyenLieu> BcBaoCaoHaiQuanNguyenLieus { get; set; }

    public virtual DbSet<CapNhatNgayYeuCauGiaCong> CapNhatNgayYeuCauGiaCongs { get; set; }

    public virtual DbSet<CuttingBanThanhPhamChiTiet> CuttingBanThanhPhamChiTiets { get; set; }

    public virtual DbSet<CuttingBanThanhPhamChiTiet2023> CuttingBanThanhPhamChiTiet2023s { get; set; }

    public virtual DbSet<CuttingBanThanhPhamChiTietOld> CuttingBanThanhPhamChiTietOlds { get; set; }

    public virtual DbSet<CuttingBanthanhphamLoi> CuttingBanthanhphamLois { get; set; }

    public virtual DbSet<CuttingBaoCaoDoKimGonDungTheu> CuttingBaoCaoDoKimGonDungTheus { get; set; }

    public virtual DbSet<CuttingBaoCaoDoKimGonDungTheuChiTiet> CuttingBaoCaoDoKimGonDungTheuChiTiets { get; set; }

    public virtual DbSet<CuttingBtpKiemTraChatLuong> CuttingBtpKiemTraChatLuongs { get; set; }

    public virtual DbSet<CuttingBtpKiemTraChatLuongChiTiet> CuttingBtpKiemTraChatLuongChiTiets { get; set; }

    public virtual DbSet<CuttingBtpKiemTraChatLuongChiTietLoi> CuttingBtpKiemTraChatLuongChiTietLois { get; set; }

    public virtual DbSet<CuttingCayVai> CuttingCayVais { get; set; }

    public virtual DbSet<CuttingCayVaiOld> CuttingCayVaiOlds { get; set; }

    public virtual DbSet<CuttingChungLoaiGiaCong> CuttingChungLoaiGiaCongs { get; set; }

    public virtual DbSet<CuttingDanhSachBarcodeBtp> CuttingDanhSachBarcodeBtps { get; set; }

    public virtual DbSet<CuttingDanhSachBarcodeBtp2023> CuttingDanhSachBarcodeBtp2023s { get; set; }

    public virtual DbSet<CuttingDanhSachBarcodeBtpBoSung> CuttingDanhSachBarcodeBtpBoSungs { get; set; }

    public virtual DbSet<CuttingDanhSachBarcodeBtpBoSungOld> CuttingDanhSachBarcodeBtpBoSungOlds { get; set; }

    public virtual DbSet<CuttingDanhSachBarcodeBtpOld> CuttingDanhSachBarcodeBtpOlds { get; set; }

    public virtual DbSet<CuttingDatHangBanThanhPham> CuttingDatHangBanThanhPhams { get; set; }

    public virtual DbSet<CuttingDatHangBanThanhPham2023> CuttingDatHangBanThanhPham2023s { get; set; }

    public virtual DbSet<CuttingDatHangBanThanhPhamOld> CuttingDatHangBanThanhPhamOlds { get; set; }

    public virtual DbSet<CuttingHoachToanLuuKhaiBaoDetailBanCat> CuttingHoachToanLuuKhaiBaoDetailBanCats { get; set; }

    public virtual DbSet<CuttingHoachToanLuuKhaiBaoDetailDanhSachPo> CuttingHoachToanLuuKhaiBaoDetailDanhSachPos { get; set; }

    public virtual DbSet<CuttingHoachToanLuuKhaiBaoDetailMauSanPham> CuttingHoachToanLuuKhaiBaoDetailMauSanPhams { get; set; }

    public virtual DbSet<CuttingHoachToanLuuKhaiBaoDetailTacNghiep> CuttingHoachToanLuuKhaiBaoDetailTacNghieps { get; set; }

    public virtual DbSet<CuttingHoachToanLuuKhaiBaoListDanhSo> CuttingHoachToanLuuKhaiBaoListDanhSos { get; set; }

    public virtual DbSet<CuttingHoachToanLuuKhaiBaoMaster> CuttingHoachToanLuuKhaiBaoMasters { get; set; }

    public virtual DbSet<CuttingKeHoachCat> CuttingKeHoachCats { get; set; }

    public virtual DbSet<CuttingKeHoachTuan> CuttingKeHoachTuans { get; set; }

    public virtual DbSet<CuttingKhoBtp> CuttingKhoBtps { get; set; }

    public virtual DbSet<CuttingKhoBtpNhaMayKhac> CuttingKhoBtpNhaMayKhacs { get; set; }

    public virtual DbSet<CuttingKhoBtpNhapKhac> CuttingKhoBtpNhapKhacs { get; set; }

    public virtual DbSet<CuttingKhoBtpXuatKhac> CuttingKhoBtpXuatKhacs { get; set; }

    public virtual DbSet<CuttingLeadtime> CuttingLeadtimes { get; set; }

    public virtual DbSet<CuttingLichSuBanHanhListDanhSo> CuttingLichSuBanHanhListDanhSos { get; set; }

    public virtual DbSet<CuttingListDanhSo> CuttingListDanhSos { get; set; }

    public virtual DbSet<CuttingListDanhSoChiTiet> CuttingListDanhSoChiTiets { get; set; }

    public virtual DbSet<CuttingListDanhSoChiTietChuyenXacNhanDongBo> CuttingListDanhSoChiTietChuyenXacNhanDongBos { get; set; }

    public virtual DbSet<CuttingListDanhSoChiTietChuyenXacNhanDongBoChiTietIn> CuttingListDanhSoChiTietChuyenXacNhanDongBoChiTietIns { get; set; }

    public virtual DbSet<CuttingListDanhSoChiTietPo> CuttingListDanhSoChiTietPos { get; set; }

    public virtual DbSet<CuttingPhieuGiacSoDo> CuttingPhieuGiacSoDos { get; set; }

    public virtual DbSet<CuttingPhieuGiacSoDoChiTiet> CuttingPhieuGiacSoDoChiTiets { get; set; }

    public virtual DbSet<CuttingPhieuHachToanBangKhaiBao> CuttingPhieuHachToanBangKhaiBaos { get; set; }

    public virtual DbSet<CuttingPhieuHachToanThayThan> CuttingPhieuHachToanThayThans { get; set; }

    public virtual DbSet<CuttingPhieuHoachToan> CuttingPhieuHoachToans { get; set; }

    public virtual DbSet<CuttingPhieuHoachToanChiTiet> CuttingPhieuHoachToanChiTiets { get; set; }

    public virtual DbSet<CuttingPhieuHoachToanMau> CuttingPhieuHoachToanMaus { get; set; }

    public virtual DbSet<CuttingPhieuHoachToanThayThanChiTiet> CuttingPhieuHoachToanThayThanChiTiets { get; set; }

    public virtual DbSet<CuttingPhieuXuatKhoBtp> CuttingPhieuXuatKhoBtps { get; set; }

    public virtual DbSet<CuttingPhieuXuatKhoBtpChiTiet> CuttingPhieuXuatKhoBtpChiTiets { get; set; }

    public virtual DbSet<Databasechangelog> Databasechangelogs { get; set; }

    public virtual DbSet<Databasechangeloglock> Databasechangeloglocks { get; set; }

    public virtual DbSet<FgBaoCaoNxtHangNgay> FgBaoCaoNxtHangNgays { get; set; }

    public virtual DbSet<FgDoKim> FgDoKims { get; set; }

    public virtual DbSet<FgDoKim2020> FgDoKim2020s { get; set; }

    public virtual DbSet<FgDoKim2021> FgDoKim2021s { get; set; }

    public virtual DbSet<FgDoKim2022> FgDoKim2022s { get; set; }

    public virtual DbSet<FgKeHoachXuatHang> FgKeHoachXuatHangs { get; set; }

    public virtual DbSet<FgNhapKhoTemSize> FgNhapKhoTemSizes { get; set; }

    public virtual DbSet<FgNhapXuatTon> FgNhapXuatTons { get; set; }

    public virtual DbSet<FgNhapXuatTon2020> FgNhapXuatTon2020s { get; set; }

    public virtual DbSet<FgNhapXuatTon2021> FgNhapXuatTon2021s { get; set; }

    public virtual DbSet<FgNhapXuatTon2022> FgNhapXuatTon2022s { get; set; }

    public virtual DbSet<FgNhapXuatTonBaoCaoNhapXuatTonHangNgayTable> FgNhapXuatTonBaoCaoNhapXuatTonHangNgayTables { get; set; }

    public virtual DbSet<FgNhapXuatTonCurr> FgNhapXuatTonCurrs { get; set; }

    public virtual DbSet<FgNhapXuatTonOld> FgNhapXuatTonOlds { get; set; }

    public virtual DbSet<FgNhapXuatTonView> FgNhapXuatTonViews { get; set; }

    public virtual DbSet<FgPhieuNhapKho> FgPhieuNhapKhos { get; set; }

    public virtual DbSet<FgPhieuNhapKhoChiTiet> FgPhieuNhapKhoChiTiets { get; set; }

    public virtual DbSet<FgPhieuNhapKhoChiTiet2020> FgPhieuNhapKhoChiTiet2020s { get; set; }

    public virtual DbSet<FgPhieuNhapKhoChiTiet2021> FgPhieuNhapKhoChiTiet2021s { get; set; }

    public virtual DbSet<FgPhieuNhapKhoChiTiet2022> FgPhieuNhapKhoChiTiet2022s { get; set; }

    public virtual DbSet<FgPhieuNhapKhoChiTietCurr> FgPhieuNhapKhoChiTietCurrs { get; set; }

    public virtual DbSet<FgPhieuNhapKhoChiTietView> FgPhieuNhapKhoChiTietViews { get; set; }

    public virtual DbSet<FgPhieuXuatKho> FgPhieuXuatKhos { get; set; }

    public virtual DbSet<FgPhieuXuatKhoChiTiet> FgPhieuXuatKhoChiTiets { get; set; }

    public virtual DbSet<FgPhieuXuatKhoChiTiet2020> FgPhieuXuatKhoChiTiet2020s { get; set; }

    public virtual DbSet<FgPhieuXuatKhoChiTiet2021> FgPhieuXuatKhoChiTiet2021s { get; set; }

    public virtual DbSet<FgPhieuXuatKhoChiTiet2022> FgPhieuXuatKhoChiTiet2022s { get; set; }

    public virtual DbSet<FgPhieuXuatKhoChiTietCurr> FgPhieuXuatKhoChiTietCurrs { get; set; }

    public virtual DbSet<FgPhieuXuatKhoChiTietTam> FgPhieuXuatKhoChiTietTams { get; set; }

    public virtual DbSet<FgPhieuXuatKhoChiTietView> FgPhieuXuatKhoChiTietViews { get; set; }

    public virtual DbSet<FgPhieuXuatKhoLog> FgPhieuXuatKhoLogs { get; set; }

    public virtual DbSet<FgPhieuXuatKhoMaHang> FgPhieuXuatKhoMaHangs { get; set; }

    public virtual DbSet<FgPhieuXuatKhoPallet> FgPhieuXuatKhoPallets { get; set; }

    public virtual DbSet<FgQuanLyDoiXe> FgQuanLyDoiXes { get; set; }

    public virtual DbSet<FgwhPhanQuyenKho> FgwhPhanQuyenKhos { get; set; }

    public virtual DbSet<HqChiThietPhieuHaiQuan> HqChiThietPhieuHaiQuans { get; set; }

    public virtual DbSet<HqPhieuNhapHaiQuan> HqPhieuNhapHaiQuans { get; set; }

    public virtual DbSet<HqSizeBreakDown> HqSizeBreakDowns { get; set; }

    public virtual DbSet<JhiAuthority> JhiAuthorities { get; set; }

    public virtual DbSet<JhiPersistentAuditEvent> JhiPersistentAuditEvents { get; set; }

    public virtual DbSet<JhiPersistentAuditEvtDatum> JhiPersistentAuditEvtData { get; set; }

    public virtual DbSet<JhiUser> JhiUsers { get; set; }

    public virtual DbSet<KiemTraNhapKhoLog> KiemTraNhapKhoLogs { get; set; }

    public virtual DbSet<LcdTrucQuanCatTienDoCat> LcdTrucQuanCatTienDoCats { get; set; }

    public virtual DbSet<LibBangMaMau> LibBangMaMaus { get; set; }

    public virtual DbSet<LibCacBuocTienDoSx> LibCacBuocTienDoSxes { get; set; }

    public virtual DbSet<LibCacBuocTienDoSxChiTiet> LibCacBuocTienDoSxChiTiets { get; set; }

    public virtual DbSet<LibCareNpl> LibCareNpls { get; set; }

    public virtual DbSet<LibCauTrucDiemLoi> LibCauTrucDiemLois { get; set; }

    public virtual DbSet<LibChucVu> LibChucVus { get; set; }

    public virtual DbSet<LibChungLoaiMay> LibChungLoaiMays { get; set; }

    public virtual DbSet<LibChungLoaiTp> LibChungLoaiTps { get; set; }

    public virtual DbSet<LibChungLoaiTpChiTiet> LibChungLoaiTpChiTiets { get; set; }

    public virtual DbSet<LibChungLoaiVatTu> LibChungLoaiVatTus { get; set; }

    public virtual DbSet<LibCongDoanQuiTrinhCongNghe> LibCongDoanQuiTrinhCongNghes { get; set; }

    public virtual DbSet<LibCongViecBoPhan> LibCongViecBoPhans { get; set; }

    public virtual DbSet<LibContentNpl> LibContentNpls { get; set; }

    public virtual DbSet<LibCumChiTiet> LibCumChiTiets { get; set; }

    public virtual DbSet<LibCumChuyen> LibCumChuyens { get; set; }

    public virtual DbSet<LibDanhMucKhoKhaiHq> LibDanhMucKhoKhaiHqs { get; set; }

    public virtual DbSet<LibDanhMucKhoKhuVuc> LibDanhMucKhoKhuVucs { get; set; }

    public virtual DbSet<LibDanhMucKhoNhaMay> LibDanhMucKhoNhaMays { get; set; }

    public virtual DbSet<LibDanhSachCongCu> LibDanhSachCongCus { get; set; }

    public virtual DbSet<LibDanhSachKho> LibDanhSachKhos { get; set; }

    public virtual DbSet<LibDanhsachchungloaiBangmaucat> LibDanhsachchungloaiBangmaucats { get; set; }

    public virtual DbSet<LibDanhsachchungloaiBangmaudonggoi> LibDanhsachchungloaiBangmaudonggois { get; set; }

    public virtual DbSet<LibDanhsachchungloaiBangmaumay> LibDanhsachchungloaiBangmaumays { get; set; }

    public virtual DbSet<LibDanhsachchungloaiBangmaumayNhan> LibDanhsachchungloaiBangmaumayNhans { get; set; }

    public virtual DbSet<LibDanhsachchungloaiBangmaunhanid> LibDanhsachchungloaiBangmaunhanids { get; set; }

    public virtual DbSet<LibDanhsachchungloaiBangmaunhanthanhphan> LibDanhsachchungloaiBangmaunhanthanhphans { get; set; }

    public virtual DbSet<LibDanhsachchungloaiBangmauupc> LibDanhsachchungloaiBangmauupcs { get; set; }

    public virtual DbSet<LibDocumentsHopDongNhap> LibDocumentsHopDongNhaps { get; set; }

    public virtual DbSet<LibDocumentsHopDongXuat> LibDocumentsHopDongXuats { get; set; }

    public virtual DbSet<LibDonViGiaCong> LibDonViGiaCongs { get; set; }

    public virtual DbSet<LibDonViGiaCongHopDong> LibDonViGiaCongHopDongs { get; set; }

    public virtual DbSet<LibDonViTinhNpl> LibDonViTinhNpls { get; set; }

    public virtual DbSet<LibDonViTinhNplQuyDoi> LibDonViTinhNplQuyDois { get; set; }

    public virtual DbSet<LibDsloiKiemVai> LibDsloiKiemVais { get; set; }

    public virtual DbSet<LibDsloiNhomKiemVai> LibDsloiNhomKiemVais { get; set; }

    public virtual DbSet<LibDsloiPhuLieu> LibDsloiPhuLieus { get; set; }

    public virtual DbSet<LibDvtthanhPham> LibDvtthanhPhams { get; set; }

    public virtual DbSet<LibFileAnhPhieuDieuTiet> LibFileAnhPhieuDieuTiets { get; set; }

    public virtual DbSet<LibFormTacNghiepChiaTo> LibFormTacNghiepChiaTos { get; set; }

    public virtual DbSet<LibGiaCongNgoai> LibGiaCongNgoais { get; set; }

    public virtual DbSet<LibGiaCongNgoaiChiTiet> LibGiaCongNgoaiChiTiets { get; set; }

    public virtual DbSet<LibHopDong> LibHopDongs { get; set; }

    public virtual DbSet<LibHopDongNhap> LibHopDongNhaps { get; set; }

    public virtual DbSet<LibHopDongXuat> LibHopDongXuats { get; set; }

    public virtual DbSet<LibKhachHang> LibKhachHangs { get; set; }

    public virtual DbSet<LibLoaiTangDinhMuc> LibLoaiTangDinhMucs { get; set; }

    public virtual DbSet<LibLoaiVatChuaTrongKho> LibLoaiVatChuaTrongKhos { get; set; }

    public virtual DbSet<LibLoiBtp> LibLoiBtps { get; set; }

    public virtual DbSet<LibMaMau> LibMaMaus { get; set; }

    public virtual DbSet<LibMauSbd> LibMauSbds { get; set; }

    public virtual DbSet<LibMayDoKim> LibMayDoKims { get; set; }

    public virtual DbSet<LibMayDoKimNpl> LibMayDoKimNpls { get; set; }

    public virtual DbSet<LibNgayNghi> LibNgayNghis { get; set; }

    public virtual DbSet<LibNgayNghiChiTiet> LibNgayNghiChiTiets { get; set; }

    public virtual DbSet<LibNgayNghiMaster> LibNgayNghiMasters { get; set; }

    public virtual DbSet<LibNgonNguNpl> LibNgonNguNpls { get; set; }

    public virtual DbSet<LibNguyenPhuLieu> LibNguyenPhuLieus { get; set; }

    public virtual DbSet<LibNguyenPhuLieuChiTiet> LibNguyenPhuLieuChiTiets { get; set; }

    public virtual DbSet<LibNguyenPhuLieuChuan> LibNguyenPhuLieuChuans { get; set; }

    public virtual DbSet<LibNguyenPhuLieuGiaFob> LibNguyenPhuLieuGiaFobs { get; set; }

    public virtual DbSet<LibNguyenPhuLieuGiaFobLog> LibNguyenPhuLieuGiaFobLogs { get; set; }

    public virtual DbSet<LibNhaCungCap> LibNhaCungCaps { get; set; }

    public virtual DbSet<LibNhanVien> LibNhanViens { get; set; }

    public virtual DbSet<LibNhanVienChucVu> LibNhanVienChucVus { get; set; }

    public virtual DbSet<LibNhanVienTaiKhoan> LibNhanVienTaiKhoans { get; set; }

    public virtual DbSet<LibNhomCat> LibNhomCats { get; set; }

    public virtual DbSet<LibNhomCatCumChuyen> LibNhomCatCumChuyens { get; set; }

    public virtual DbSet<LibNhomCongDoan> LibNhomCongDoans { get; set; }

    public virtual DbSet<LibNhomMaMau> LibNhomMaMaus { get; set; }

    public virtual DbSet<LibNhomSize> LibNhomSizes { get; set; }

    public virtual DbSet<LibNuocXuat> LibNuocXuats { get; set; }

    public virtual DbSet<LibPhanXuong> LibPhanXuongs { get; set; }

    public virtual DbSet<LibPhongBan> LibPhongBans { get; set; }

    public virtual DbSet<LibRo> LibRos { get; set; }

    public virtual DbSet<LibShippingMark> LibShippingMarks { get; set; }

    public virtual DbSet<LibTaiKhoan> LibTaiKhoans { get; set; }

    public virtual DbSet<LibTaiKhoanChucNangChiTiet> LibTaiKhoanChucNangChiTiets { get; set; }

    public virtual DbSet<LibTaiKhoanChuyen> LibTaiKhoanChuyens { get; set; }

    public virtual DbSet<LibTaiKhoanDeviceToken> LibTaiKhoanDeviceTokens { get; set; }

    public virtual DbSet<LibTaiKhoanModule> LibTaiKhoanModules { get; set; }

    public virtual DbSet<LibTaiKhoanNhomCat> LibTaiKhoanNhomCats { get; set; }

    public virtual DbSet<LibTaiKhoanThongBao> LibTaiKhoanThongBaos { get; set; }

    public virtual DbSet<LibTaiKhoanThongBaoHinhAnh> LibTaiKhoanThongBaoHinhAnhs { get; set; }

    public virtual DbSet<LibTenCotDuLieuFoxpro> LibTenCotDuLieuFoxpros { get; set; }

    public virtual DbSet<LibThanhPhan> LibThanhPhans { get; set; }

    public virtual DbSet<LibThuVienLoi> LibThuVienLois { get; set; }

    public virtual DbSet<LibThungCarton> LibThungCartons { get; set; }

    public virtual DbSet<LibThuvienhanghoaKetoan> LibThuvienhanghoaKetoans { get; set; }

    public virtual DbSet<LibViTriBanCat> LibViTriBanCats { get; set; }

    public virtual DbSet<LibViTriBanCatNhanVienTrai> LibViTriBanCatNhanVienTrais { get; set; }

    public virtual DbSet<LibViTriDoKhoVai> LibViTriDoKhoVais { get; set; }

    public virtual DbSet<LibViTriKho> LibViTriKhos { get; set; }

    public virtual DbSet<LibViTriKiemVai> LibViTriKiemVais { get; set; }

    public virtual DbSet<LibViTriNpl> LibViTriNpls { get; set; }

    public virtual DbSet<LibXe> LibXes { get; set; }

    public virtual DbSet<LibXeHinhAnh> LibXeHinhAnhs { get; set; }

    public virtual DbSet<LibXiNghiep> LibXiNghieps { get; set; }

    public virtual DbSet<LogisticGiaonhan> LogisticGiaonhans { get; set; }

    public virtual DbSet<LogisticGiaonhanChitiet> LogisticGiaonhanChitiets { get; set; }

    public virtual DbSet<LogisticNhacungung> LogisticNhacungungs { get; set; }

    public virtual DbSet<LogisticTaixe> LogisticTaixes { get; set; }

    public virtual DbSet<LogisticTrangthai> LogisticTrangthais { get; set; }

    public virtual DbSet<MrpLcpDonDatHang> MrpLcpDonDatHangs { get; set; }

    public virtual DbSet<MrpLcpDonDatHangChitiet> MrpLcpDonDatHangChitiets { get; set; }

    public virtual DbSet<MrpLcpDonDatHangKht> MrpLcpDonDatHangKhts { get; set; }

    public virtual DbSet<MrpLcpDonDatHangMaster> MrpLcpDonDatHangMasters { get; set; }

    public virtual DbSet<MrpLcpDonDatHangSize> MrpLcpDonDatHangSizes { get; set; }

    public virtual DbSet<MrpLcpDonDatHangSizeTam> MrpLcpDonDatHangSizeTams { get; set; }

    public virtual DbSet<MrpLcpKht> MrpLcpKhts { get; set; }

    public virtual DbSet<MrpLcpKhtChiTiet> MrpLcpKhtChiTiets { get; set; }

    public virtual DbSet<MrpLcpKhtChiTietChungTu> MrpLcpKhtChiTietChungTus { get; set; }

    public virtual DbSet<MrpLcpKhtSbd> MrpLcpKhtSbds { get; set; }

    public virtual DbSet<MrpLcpMaster> MrpLcpMasters { get; set; }

    public virtual DbSet<MrpLthKht> MrpLthKhts { get; set; }

    public virtual DbSet<MrpLthKhtChiTiet> MrpLthKhtChiTiets { get; set; }

    public virtual DbSet<MrpLthKhtChiTietChungTu> MrpLthKhtChiTietChungTus { get; set; }

    public virtual DbSet<MrpLthKhtSbd> MrpLthKhtSbds { get; set; }

    public virtual DbSet<MrpLthMaster> MrpLthMasters { get; set; }

    public virtual DbSet<OmmBangMaHangThanhLy> OmmBangMaHangThanhLies { get; set; }

    public virtual DbSet<OmmBangMaHangThanhLyChiTiet> OmmBangMaHangThanhLyChiTiets { get; set; }

    public virtual DbSet<OmmBangThanhLy> OmmBangThanhLies { get; set; }

    public virtual DbSet<OmmBangThanhLyChiTiet> OmmBangThanhLyChiTiets { get; set; }

    public virtual DbSet<OmmBangThanhLyChiTietCay> OmmBangThanhLyChiTietCays { get; set; }

    public virtual DbSet<OmmBangThanhLyPo> OmmBangThanhLyPos { get; set; }

    public virtual DbSet<OmmBangTietKiem> OmmBangTietKiems { get; set; }

    public virtual DbSet<OmmBangTietKiemChiTiet> OmmBangTietKiemChiTiets { get; set; }

    public virtual DbSet<OmmBangTietKiemChiTietCay> OmmBangTietKiemChiTietCays { get; set; }

    public virtual DbSet<OmmBangTietKiemPo> OmmBangTietKiemPos { get; set; }

    public virtual DbSet<OmmDonHang> OmmDonHangs { get; set; }

    public virtual DbSet<OmmDonHangChungTu> OmmDonHangChungTus { get; set; }

    public virtual DbSet<OmmDonHangDinhMucChuanChiTiet> OmmDonHangDinhMucChuanChiTiets { get; set; }

    public virtual DbSet<OmmDonHangDmct> OmmDonHangDmcts { get; set; }

    public virtual DbSet<OmmDonHangDmctDungChung> OmmDonHangDmctDungChungs { get; set; }

    public virtual DbSet<OmmDonHangDmctDungChungMauSanPham> OmmDonHangDmctDungChungMauSanPhams { get; set; }

    public virtual DbSet<OmmDonHangDmctDungChungMauSanPhamPo> OmmDonHangDmctDungChungMauSanPhamPos { get; set; }

    public virtual DbSet<OmmDonHangDmctDungChungTiLeSize> OmmDonHangDmctDungChungTiLeSizes { get; set; }

    public virtual DbSet<OmmDonHangDonGium> OmmDonHangDonGia { get; set; }

    public virtual DbSet<OmmDonHangGium> OmmDonHangGia { get; set; }

    public virtual DbSet<OmmDonHangNangLucGiaCong> OmmDonHangNangLucGiaCongs { get; set; }

    public virtual DbSet<OmmDonHangNhaCungCapTheoItemCumPo> OmmDonHangNhaCungCapTheoItemCumPos { get; set; }

    public virtual DbSet<OmmDonHangPhienBanDinhMuc> OmmDonHangPhienBanDinhMucs { get; set; }

    public virtual DbSet<OmmDonHangSize> OmmDonHangSizes { get; set; }

    public virtual DbSet<OmmKeHoachThang> OmmKeHoachThangs { get; set; }

    public virtual DbSet<OmmKeHoachThangGiaoUsd> OmmKeHoachThangGiaoUsds { get; set; }

    public virtual DbSet<OmmKeHoachThangSbd> OmmKeHoachThangSbds { get; set; }

    public virtual DbSet<OmmKeHoachThangSbdVersion> OmmKeHoachThangSbdVersions { get; set; }

    public virtual DbSet<OmmKeHoachThangVersion> OmmKeHoachThangVersions { get; set; }

    public virtual DbSet<OmmKeHoachThangXuatExcel> OmmKeHoachThangXuatExcels { get; set; }

    public virtual DbSet<OmmLenhCapPhat> OmmLenhCapPhats { get; set; }

    public virtual DbSet<OmmLenhCapPhatChiTiet> OmmLenhCapPhatChiTiets { get; set; }

    public virtual DbSet<OmmLenhDatFilmKeo> OmmLenhDatFilmKeos { get; set; }

    public virtual DbSet<OmmLenhDatFilmKeoChiTiet> OmmLenhDatFilmKeoChiTiets { get; set; }

    public virtual DbSet<OmmLenhDieuDongCatVien> OmmLenhDieuDongCatViens { get; set; }

    public virtual DbSet<OmmLenhDieuDongCatVienChiTiet> OmmLenhDieuDongCatVienChiTiets { get; set; }

    public virtual DbSet<OmmPackingList> OmmPackingLists { get; set; }

    public virtual DbSet<OmmPackingListChiTiet> OmmPackingListChiTiets { get; set; }

    public virtual DbSet<OmmPackingListChiTietBarCode> OmmPackingListChiTietBarCodes { get; set; }

    public virtual DbSet<OmmPackingListChiTietBarCode2020> OmmPackingListChiTietBarCode2020s { get; set; }

    public virtual DbSet<OmmPackingListChiTietBarCode2021> OmmPackingListChiTietBarCode2021s { get; set; }

    public virtual DbSet<OmmPackingListChiTietBarCode2022> OmmPackingListChiTietBarCode2022s { get; set; }

    public virtual DbSet<OmmPackingListChiTietBarCodeCurr> OmmPackingListChiTietBarCodeCurrs { get; set; }

    public virtual DbSet<OmmPackingListChiTietBarCodeView> OmmPackingListChiTietBarCodeViews { get; set; }

    public virtual DbSet<OmmPackingListGroup> OmmPackingListGroups { get; set; }

    public virtual DbSet<OmmPo> OmmPos { get; set; }

    public virtual DbSet<OmmPoBangDinhMuc> OmmPoBangDinhMucs { get; set; }

    public virtual DbSet<OmmPoBangDinhMucBangMauCheck> OmmPoBangDinhMucBangMauChecks { get; set; }

    public virtual DbSet<OmmPoBangDinhMucChi> OmmPoBangDinhMucChis { get; set; }

    public virtual DbSet<OmmPoBangDinhMucChiMauSanPham> OmmPoBangDinhMucChiMauSanPhams { get; set; }

    public virtual DbSet<OmmPoBangDinhMucChiTiet> OmmPoBangDinhMucChiTiets { get; set; }

    public virtual DbSet<OmmPoBangDinhMucThayDoiDinhMuc> OmmPoBangDinhMucThayDoiDinhMucs { get; set; }

    public virtual DbSet<OmmPoChiTiet> OmmPoChiTiets { get; set; }

    public virtual DbSet<OmmPoChiTietSizeBreakDown> OmmPoChiTietSizeBreakDowns { get; set; }

    public virtual DbSet<OmmPoChuanBiSanXuat> OmmPoChuanBiSanXuats { get; set; }

    public virtual DbSet<OmmPoChuanBiSanXuatCt> OmmPoChuanBiSanXuatCts { get; set; }

    public virtual DbSet<OmmPoSize> OmmPoSizes { get; set; }

    public virtual DbSet<OmmPoSizeBreakDown> OmmPoSizeBreakDowns { get; set; }

    public virtual DbSet<OmmPoSizeBreakDownGoc> OmmPoSizeBreakDownGocs { get; set; }

    public virtual DbSet<OmmPoSizeBreakDownGopSanLuong> OmmPoSizeBreakDownGopSanLuongs { get; set; }

    public virtual DbSet<OmmPoSizeBreakDownGopSoDo> OmmPoSizeBreakDownGopSoDos { get; set; }

    public virtual DbSet<OmmPoSizeBreakDownNuocXuatCat> OmmPoSizeBreakDownNuocXuatCats { get; set; }

    public virtual DbSet<OmmPoSizeBreakDownNuocXuatGoc> OmmPoSizeBreakDownNuocXuatGocs { get; set; }

    public virtual DbSet<OmmPoSizeGoc> OmmPoSizeGocs { get; set; }

    public virtual DbSet<PhieuKiemChatLuongTraiVaiCatDetail> PhieuKiemChatLuongTraiVaiCatDetails { get; set; }

    public virtual DbSet<PhieuKiemChatLuongTraiVaiCatMaster> PhieuKiemChatLuongTraiVaiCatMasters { get; set; }

    public virtual DbSet<QmDoKhoVai> QmDoKhoVais { get; set; }

    public virtual DbSet<QmHinhAnh> QmHinhAnhs { get; set; }

    public virtual DbSet<QmPhieuKiemVai> QmPhieuKiemVais { get; set; }

    public virtual DbSet<QmPhieuKiemVaiCayChiTiet> QmPhieuKiemVaiCayChiTiets { get; set; }

    public virtual DbSet<QmPhieuKiemVaiCayVai> QmPhieuKiemVaiCayVais { get; set; }

    public virtual DbSet<QmPhieuKiemVaiChiTietCachTinhLoi> QmPhieuKiemVaiChiTietCachTinhLois { get; set; }

    public virtual DbSet<RdBangTinhDinhMucPhuLieuChiTiet> RdBangTinhDinhMucPhuLieuChiTiets { get; set; }

    public virtual DbSet<RdBangmauFile> RdBangmauFiles { get; set; }

    public virtual DbSet<RdChiTietPhieuDieuTiet> RdChiTietPhieuDieuTiets { get; set; }

    public virtual DbSet<RdChiTietPhieuDinhMucVien> RdChiTietPhieuDinhMucViens { get; set; }

    public virtual DbSet<RdChiTietPhieuYeuCauThietBi> RdChiTietPhieuYeuCauThietBis { get; set; }

    public virtual DbSet<RdChiTietQuiTrinhCongNghe> RdChiTietQuiTrinhCongNghes { get; set; }

    public virtual DbSet<RdPhieuDatThietBi> RdPhieuDatThietBis { get; set; }

    public virtual DbSet<RdPhieuDieuTiet> RdPhieuDieuTiets { get; set; }

    public virtual DbSet<RdPhieuDinhMucChi> RdPhieuDinhMucChis { get; set; }

    public virtual DbSet<RdPhieuDinhMucChiChiTiet> RdPhieuDinhMucChiChiTiets { get; set; }

    public virtual DbSet<RdPhieuDinhMucVien> RdPhieuDinhMucViens { get; set; }

    public virtual DbSet<RdPhieuTinhDinhMucPhuLieu> RdPhieuTinhDinhMucPhuLieus { get; set; }

    public virtual DbSet<RdQuiTrinhCongNghe> RdQuiTrinhCongNghes { get; set; }

    public virtual DbSet<SigpCauhinh> SigpCauhinhs { get; set; }

    public virtual DbSet<SmFinalKh> SmFinalKhs { get; set; }

    public virtual DbSet<SmLichShipment> SmLichShipments { get; set; }

    public virtual DbSet<SmThongTinXuatHang> SmThongTinXuatHangs { get; set; }

    public virtual DbSet<SysChucNangChiTiet> SysChucNangChiTiets { get; set; }

    public virtual DbSet<SysChucNangModule> SysChucNangModules { get; set; }

    public virtual DbSet<SysModule> SysModules { get; set; }

    public virtual DbSet<SysThongTinCongTy> SysThongTinCongTies { get; set; }

    public virtual DbSet<TblNhapxuattonTheomahangPo> TblNhapxuattonTheomahangPos { get; set; }

    public virtual DbSet<TcBoPhanDuocKiem> TcBoPhanDuocKiems { get; set; }

    public virtual DbSet<TcBoPhanKiem> TcBoPhanKiems { get; set; }

    public virtual DbSet<TcBoPhanKiemNhanVien> TcBoPhanKiemNhanViens { get; set; }

    public virtual DbSet<TcBoPhanXiNghiep> TcBoPhanXiNghieps { get; set; }

    public virtual DbSet<TcCongThucKiem> TcCongThucKiems { get; set; }

    public virtual DbSet<TcLoaiTieuChuan> TcLoaiTieuChuans { get; set; }

    public virtual DbSet<TcPhieuKiemTraBoPhan> TcPhieuKiemTraBoPhans { get; set; }

    public virtual DbSet<TcPhieuKiemTraBoPhanCt> TcPhieuKiemTraBoPhanCts { get; set; }

    public virtual DbSet<TcPhieuKiemTraBoPhanCtHinhAnh> TcPhieuKiemTraBoPhanCtHinhAnhs { get; set; }

    public virtual DbSet<TcTieuChuan> TcTieuChuans { get; set; }

    public virtual DbSet<TcTieuChuanKiemSoatBanHanh> TcTieuChuanKiemSoatBanHanhs { get; set; }

    public virtual DbSet<TcTieuChuanKiemSoatMau> TcTieuChuanKiemSoatMaus { get; set; }

    public virtual DbSet<TcTieuChuanKiemSoatMauBpkiem> TcTieuChuanKiemSoatMauBpkiems { get; set; }

    public virtual DbSet<TcTinhtrangPhieu> TcTinhtrangPhieus { get; set; }

    public virtual DbSet<TcTrangThai> TcTrangThais { get; set; }

    public virtual DbSet<TcXiNghiep> TcXiNghieps { get; set; }

    public virtual DbSet<Test> Tests { get; set; }

    public virtual DbSet<ViewAccount> ViewAccounts { get; set; }

    public virtual DbSet<ViewNhanVien> ViewNhanViens { get; set; }

    public virtual DbSet<ViewPhongBan> ViewPhongBans { get; set; }

    public virtual DbSet<ViewTrangThaiBoPhanKiem> ViewTrangThaiBoPhanKiems { get; set; }

    public virtual DbSet<ViewXiNghiep> ViewXiNghieps { get; set; }

    public virtual DbSet<WhChiTietBangDinhMucPhanBo> WhChiTietBangDinhMucPhanBos { get; set; }

    public virtual DbSet<WhChiTietPhieuDoiChieu> WhChiTietPhieuDoiChieus { get; set; }

    public virtual DbSet<WhChiTietPhieuGiamDinh> WhChiTietPhieuGiamDinhs { get; set; }

    public virtual DbSet<WhChiTietPhieuGiamDinhCay> WhChiTietPhieuGiamDinhCays { get; set; }

    public virtual DbSet<WhChiTietPhieuGiamDinhKiemPhuLieu> WhChiTietPhieuGiamDinhKiemPhuLieus { get; set; }

    public virtual DbSet<WhChiTietPhieuNhapKho> WhChiTietPhieuNhapKhos { get; set; }

    public virtual DbSet<WhChiTietPhieuSoanHang> WhChiTietPhieuSoanHangs { get; set; }

    public virtual DbSet<WhChiTietPhieuSoanHangChiTietCay> WhChiTietPhieuSoanHangChiTietCays { get; set; }

    public virtual DbSet<WhChiTietPhieuXuatKho> WhChiTietPhieuXuatKhos { get; set; }

    public virtual DbSet<WhChiTietPhieuXuatKhoFob> WhChiTietPhieuXuatKhoFobs { get; set; }

    public virtual DbSet<WhChiTietPhieuXuatKhoFobCay> WhChiTietPhieuXuatKhoFobCays { get; set; }

    public virtual DbSet<WhDoKiemBaoCao9DiemChiTiet> WhDoKiemBaoCao9DiemChiTiets { get; set; }

    public virtual DbSet<WhDoKiemBaoCaoChiTietGioBatDau> WhDoKiemBaoCaoChiTietGioBatDaus { get; set; }

    public virtual DbSet<WhDoKim> WhDoKims { get; set; }

    public virtual DbSet<WhDoKimChiTiet> WhDoKimChiTiets { get; set; }

    public virtual DbSet<WhKhoPhuLieuChuyen> WhKhoPhuLieuChuyens { get; set; }

    public virtual DbSet<WhNhapXuatTon> WhNhapXuatTons { get; set; }

    public virtual DbSet<WhPhanQuyenKho> WhPhanQuyenKhos { get; set; }

    public virtual DbSet<WhPhieuChuyenKho> WhPhieuChuyenKhos { get; set; }

    public virtual DbSet<WhPhieuChuyenKhoChiTiet> WhPhieuChuyenKhoChiTiets { get; set; }

    public virtual DbSet<WhPhieuChuyenKhoFob> WhPhieuChuyenKhoFobs { get; set; }

    public virtual DbSet<WhPhieuChuyenKhoFobChiTiet> WhPhieuChuyenKhoFobChiTiets { get; set; }

    public virtual DbSet<WhPhieuChuyenKhoFobChiTietCay> WhPhieuChuyenKhoFobChiTietCays { get; set; }

    public virtual DbSet<WhPhieuDoiChieu> WhPhieuDoiChieus { get; set; }

    public virtual DbSet<WhPhieuGiamDinh> WhPhieuGiamDinhs { get; set; }

    public virtual DbSet<WhPhieuNhapKho> WhPhieuNhapKhos { get; set; }

    public virtual DbSet<WhPhieuNhapKhoKhac> WhPhieuNhapKhoKhacs { get; set; }

    public virtual DbSet<WhPhieuNhapKhoKhacChiTiet> WhPhieuNhapKhoKhacChiTiets { get; set; }

    public virtual DbSet<WhPhieuNhapKhoNpl> WhPhieuNhapKhoNpls { get; set; }

    public virtual DbSet<WhPhieuNhapKhoNplBienBanGiamDinh> WhPhieuNhapKhoNplBienBanGiamDinhs { get; set; }

    public virtual DbSet<WhPhieuNhapKhoNplChiTiet> WhPhieuNhapKhoNplChiTiets { get; set; }

    public virtual DbSet<WhPhieuNhapKhoNplChiTietCay> WhPhieuNhapKhoNplChiTietCays { get; set; }

    public virtual DbSet<WhPhieuSoanHang> WhPhieuSoanHangs { get; set; }

    public virtual DbSet<WhPhieuXuatKho> WhPhieuXuatKhos { get; set; }

    public virtual DbSet<WhPhieuXuatKhoKhac> WhPhieuXuatKhoKhacs { get; set; }

    public virtual DbSet<WhPhieuXuatKhoKhacChiTiet> WhPhieuXuatKhoKhacChiTiets { get; set; }

    public virtual DbSet<WhPhieuXuatKhoKyNhan> WhPhieuXuatKhoKyNhans { get; set; }

    public virtual DbSet<XuLyBarcodeTrungNxtFg> XuLyBarcodeTrungNxtFgs { get; set; }

    public virtual DbSet<XuLyNccPhieuGiamDinh> XuLyNccPhieuGiamDinhs { get; set; }

    public virtual DbSet<XuLyPhieuChuyenKho07052022> XuLyPhieuChuyenKho07052022s { get; set; }

    public virtual DbSet<XuLyThuTuMaVatTu> XuLyThuTuMaVatTus { get; set; }

    public virtual DbSet<XulyThoiGianXacNhanXuat> XulyThoiGianXacNhanXuats { get; set; }

    public virtual DbSet<XyLyPnk> XyLyPnks { get; set; }

    public virtual DbSet<_00005> _00005s { get; set; }

    public virtual DbSet<_0003> _0003s { get; set; }

    public virtual DbSet<_0004> _0004s { get; set; }

    public virtual DbSet<_002SoLuongXuatBo31122022> _002SoLuongXuatBo31122022s { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Data Source=113.161.232.169,1012;Initial Catalog=eGMF;User ID=sa;Password=P@ssw0rd; encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<A0QuetBarcodeXong>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A0_quet barcode xong");

            entity.Property(e => e.SoPhieu)
                .HasMaxLength(100)
                .IsFixedLength();
        });

        modelBuilder.Entity<A1BaocaothanhphamXong>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A1_BAOCAOTHANHPHAM_xong");

            entity.Property(e => e.NgayXuat).HasColumnType("datetime");
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
        });

        modelBuilder.Entity<A2Pro3t>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A2_PRO_3T");

            entity.Property(e => e.NgayThucHien).HasColumnType("datetime");
            entity.Property(e => e.SoPhieuDatNl)
                .HasMaxLength(50)
                .HasColumnName("SoPhieuDatNL");
            entity.Property(e => e.SoPhieuDatPl)
                .HasMaxLength(50)
                .HasColumnName("SoPhieuDatPL");
            entity.Property(e => e.SoPhieuSoanNl)
                .HasMaxLength(50)
                .HasColumnName("SoPhieuSoanNL");
            entity.Property(e => e.SoPhieuSoanPl)
                .HasMaxLength(50)
                .HasColumnName("SoPhieuSoanPL");
        });

        modelBuilder.Entity<A4PhieuGiamDinhXuLy>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A4_PhieuGiamDinh_XuLy");

            entity.Property(e => e.Ngay).HasColumnType("datetime");
            entity.Property(e => e.PhieuGiamDinh).HasMaxLength(50);
        });

        modelBuilder.Entity<A5PhieuGiamDinhXuLy>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A5_PhieuGiamDinh_XuLy");

            entity.Property(e => e.SoPhieu).HasMaxLength(30);
            entity.Property(e => e.ThangGiamDinh).HasMaxLength(40);
        });

        modelBuilder.Entity<A7XoaSongsong>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A7_XOA_SONGSONG");

            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaVatTu).HasMaxLength(500);
            entity.Property(e => e.TenVatTu).HasMaxLength(500);
        });

        modelBuilder.Entity<A8XacnhanSoan>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A8_XACNHAN_SOAN");

            entity.Property(e => e.SoPhieu).HasMaxLength(50);
            entity.Property(e => e.ThangXuat).HasMaxLength(50);
        });

        modelBuilder.Entity<A9Phieuthanhly>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A9_PHIEUTHANHLY");

            entity.Property(e => e.NgayThanhLy).HasColumnType("datetime");
            entity.Property(e => e.NgayXuat).HasColumnType("datetime");
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
        });

        modelBuilder.Entity<ADanhmucnguyenlieuBchaiquan>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_DANHMUCNGUYENLIEU_BCHAIQUAN");

            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHID");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(500)
                .HasColumnName("DVT");
            entity.Property(e => e.KiTu).HasMaxLength(50);
            entity.Property(e => e.LoaiHopDong).HasMaxLength(500);
            entity.Property(e => e.LoaiHopDongMoi).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaHangCu).HasMaxLength(500);
            entity.Property(e => e.MaHhkeToan)
                .HasMaxLength(500)
                .HasColumnName("MaHHKeToan");
            entity.Property(e => e.MaVietTien).HasMaxLength(500);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(500);
            entity.Property(e => e.NgayThem).HasColumnType("datetime");
            entity.Property(e => e.Vtid).HasColumnName("VTID");
        });

        modelBuilder.Entity<ADanhmucnguyenlieuBchaiquanIndex>(entity =>
        {
            entity.HasKey(e => new { e.Vtid, e.LoaiHopDong, e.MaVatTuVietTien, e.LoaiHinhVt });

            entity.ToTable("A_DANHMUCNGUYENLIEU_BCHAIQUAN_INDEX");

            entity.Property(e => e.Vtid).HasColumnName("vtid");
            entity.Property(e => e.LoaiHopDong).HasMaxLength(50);
            entity.Property(e => e.MaVatTuVietTien).HasMaxLength(250);
            entity.Property(e => e.LoaiHinhVt)
                .HasMaxLength(50)
                .HasColumnName("LoaiHinhVT");
        });

        modelBuilder.Entity<ADanhmucnguyenlieuBchaiquanNew>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_DANHMUCNGUYENLIEU_BCHAIQUAN_NEW");

            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHID");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.LoaiHopDong).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaHhkeToan)
                .HasMaxLength(500)
                .HasColumnName("MaHHKeToan");
            entity.Property(e => e.Vtid).HasColumnName("VTID");
        });

        modelBuilder.Entity<ADanhmucnguyenlieuBchaiquanNew1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_DANHMUCNGUYENLIEU_BCHAIQUAN_NEW1");

            entity.Property(e => e.CumPo)
                .HasMaxLength(100)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHID");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.LoaiHopDong).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(100);
            entity.Property(e => e.MaHhkeToan)
                .HasMaxLength(500)
                .HasColumnName("MaHHKeToan");
            entity.Property(e => e.Vtid).HasColumnName("VTID");
        });

        modelBuilder.Entity<ADanhmucphulieuBchaiquan>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_DANHMUCPHULIEU_BCHAIQUAN");

            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHID");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(500)
                .HasColumnName("DVT");
            entity.Property(e => e.KiTu).HasMaxLength(50);
            entity.Property(e => e.LoaiHopDong).HasMaxLength(500);
            entity.Property(e => e.LoaiHopDongMoi).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaHangCu).HasMaxLength(500);
            entity.Property(e => e.MaHhkeToan)
                .HasMaxLength(500)
                .HasColumnName("MaHHKeToan");
            entity.Property(e => e.MaVietTien).HasMaxLength(500);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(500);
            entity.Property(e => e.NgayThem).HasColumnType("datetime");
            entity.Property(e => e.Vtid).HasColumnName("VTID");
        });

        modelBuilder.Entity<AHang3taicho>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_HANG3TAICHO");

            entity.Property(e => e.LoaiPhieu).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.NgayThucHien).HasMaxLength(50);
            entity.Property(e => e.Po)
                .HasMaxLength(50)
                .HasColumnName("PO");
            entity.Property(e => e.SoPhieuDat).HasMaxLength(50);
            entity.Property(e => e.SoPhieuXuat).HasMaxLength(50);
        });

        modelBuilder.Entity<AHangsiv>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_HANGSIV");

            entity.Property(e => e.Dvt)
                .HasMaxLength(500)
                .HasColumnName("DVT");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.MoTa).HasMaxLength(500);
        });

        modelBuilder.Entity<AXulyketoanBaocaosivNpl>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_XULYKETOAN_BAOCAOSIV_NPL");

            entity.Property(e => e.MaChungLoai).HasMaxLength(500);
            entity.Property(e => e.MoTa).HasMaxLength(500);
        });

        modelBuilder.Entity<AXulyketoanBaocaosivTp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_XULYKETOAN_BAOCAOSIV_TP");

            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.MoTa).HasMaxLength(500);
        });

        modelBuilder.Entity<AXulyketoanDanhmucQuidoiItem>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_XULYKETOAN_DANHMUC_QUIDOI_ITEM");

            entity.Property(e => e.Item1).HasMaxLength(50);
            entity.Property(e => e.Item2).HasMaxLength(50);
        });

        modelBuilder.Entity<AXulyketoanKhongxoa>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_XULYKETOAN_KHONGXOA");

            entity.Property(e => e.DanhSachPo)
                .HasMaxLength(500)
                .HasColumnName("DanhSachPO");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.MaChungTu).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaHangGoc).HasMaxLength(500);
            entity.Property(e => e.MaKeToan).HasMaxLength(500);
            entity.Property(e => e.MaVatTu).HasMaxLength(500);
            entity.Property(e => e.TenVatTu).HasMaxLength(500);
            entity.Property(e => e.ThoiGianXacNhanXuat).HasColumnType("datetime");
            entity.Property(e => e.Vtid).HasColumnName("VTID");
        });

        modelBuilder.Entity<AXulyketoanKhothanhpham>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_XULYKETOAN_KHOTHANHPHAM");

            entity.Property(e => e.Gach).HasMaxLength(250);
            entity.Property(e => e.HopDong).HasMaxLength(250);
            entity.Property(e => e.KhachHang).HasMaxLength(250);
            entity.Property(e => e.LoaiHopDong).HasMaxLength(250);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(250)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.Pono)
                .HasMaxLength(250)
                .HasColumnName("PONo");
            entity.Property(e => e.SoChungTu).HasMaxLength(150);
            entity.Property(e => e.TenCum).HasMaxLength(250);
            entity.Property(e => e.TenHangHoa).HasMaxLength(250);
        });

        modelBuilder.Entity<AXulyketoanKhothanhphamXuatkho>(entity =>
        {
            entity.ToTable("A_XULYKETOAN_KHOTHANHPHAM_XUATKHO");

            entity.Property(e => e.Gach).HasMaxLength(250);
            entity.Property(e => e.HopDong).HasMaxLength(250);
            entity.Property(e => e.KhachHang).HasMaxLength(250);
            entity.Property(e => e.LoaiHopDong).HasMaxLength(250);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(250)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.Pono)
                .HasMaxLength(250)
                .HasColumnName("PONo");
            entity.Property(e => e.SoChungTu).HasMaxLength(150);
            entity.Property(e => e.TenCum).HasMaxLength(250);
            entity.Property(e => e.TenHangHoa).HasMaxLength(250);
        });

        modelBuilder.Entity<AXulyketoanNguyenphulieuThanhly>(entity =>
        {
            entity.ToTable("A_XULYKETOAN_NGUYENPHULIEU_THANHLY");

            entity.Property(e => e.DanhSachPo)
                .HasMaxLength(500)
                .HasColumnName("DanhSachPO");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.MaCay).HasMaxLength(50);
            entity.Property(e => e.MaChungTu).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaHangGoc).HasMaxLength(500);
            entity.Property(e => e.MaKeToan).HasMaxLength(500);
            entity.Property(e => e.MaVatTu).HasMaxLength(500);
            entity.Property(e => e.PhieuXuatGoc).HasMaxLength(50);
            entity.Property(e => e.TenVatTu).HasMaxLength(500);
            entity.Property(e => e.ThoiGianXacNhan).HasColumnType("datetime");
            entity.Property(e => e.Vtid).HasColumnName("VTID");
        });

        modelBuilder.Entity<AXulyketoanPhulieu122021>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_XULYKETOAN_PHULIEU_122021");

            entity.Property(e => e.DanhSachPo)
                .HasMaxLength(500)
                .HasColumnName("DanhSachPO");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.MaChungTu).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaHangGoc).HasMaxLength(500);
            entity.Property(e => e.MaKeToan).HasMaxLength(500);
            entity.Property(e => e.MaVatTu).HasMaxLength(500);
            entity.Property(e => e.TenVatTu).HasMaxLength(500);
            entity.Property(e => e.ThoiGianXacNhanXuat).HasColumnType("datetime");
            entity.Property(e => e.Vtid).HasColumnName("VTID");
        });

        modelBuilder.Entity<AXulyketoanPhulieuKhongxoa>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_XULYKETOAN_PHULIEU_KHONGXOA");

            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.MaKeToan).HasMaxLength(500);
            entity.Property(e => e.Mvt)
                .HasMaxLength(50)
                .HasColumnName("MVT");
        });

        modelBuilder.Entity<AXulyketoanPhulieuKhongxoaThuvien>(entity =>
        {
            entity.HasKey(e => new { e.MaChungLoai, e.Dvt, e.Mvt });

            entity.ToTable("A_XULYKETOAN_PHULIEU_KHONGXOA_THUVIEN");

            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Mvt)
                .HasMaxLength(150)
                .HasColumnName("MVT");
        });

        modelBuilder.Entity<ActiveChucNang>(entity =>
        {
            entity.ToTable("ActiveChucNang");

            entity.Property(e => e.ChucNang).HasMaxLength(250);
        });

        modelBuilder.Entity<BcBaoCaoHaiQuanBtp>(entity =>
        {
            entity.ToTable("BC_BaoCaoHaiQuan_BTP");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dvsx)
                .HasMaxLength(500)
                .HasColumnName("DVSX");
            entity.Property(e => e.Dvt)
                .HasMaxLength(500)
                .HasColumnName("DVT");
            entity.Property(e => e.HinhThuc).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.NoiTon).HasMaxLength(500);
            entity.Property(e => e.Slmet).HasColumnName("SLMet");
            entity.Property(e => e.Slyard).HasColumnName("SLYard");
            entity.Property(e => e.TenKh)
                .HasMaxLength(500)
                .HasColumnName("TenKH");
            entity.Property(e => e.TenSanPham).HasMaxLength(500);
            entity.Property(e => e.ThangBaoCao).HasColumnType("datetime");
        });

        modelBuilder.Entity<BcBaoCaoHaiQuanNguyenLieu>(entity =>
        {
            entity.ToTable("BC_BaoCaoHaiQuan_NguyenLieu");

            entity.Property(e => e.ChungLoai).HasMaxLength(500);
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Dvsx)
                .HasMaxLength(500)
                .HasColumnName("DVSX");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.HinhThuc).HasMaxLength(500);
            entity.Property(e => e.KhachHang).HasMaxLength(500);
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaHangGoc).HasMaxLength(500);
            entity.Property(e => e.MaVatTu).HasMaxLength(500);
            entity.Property(e => e.NhomPo)
                .HasMaxLength(500)
                .HasColumnName("NhomPO");
            entity.Property(e => e.NoiTon).HasMaxLength(500);
            entity.Property(e => e.Slmet).HasColumnName("SLMet");
            entity.Property(e => e.Slyard).HasColumnName("SLYard");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.ThangBaoCao).HasColumnType("datetime");
        });

        modelBuilder.Entity<CapNhatNgayYeuCauGiaCong>(entity =>
        {
            entity.ToTable("CapNhatNgayYeuCauGiaCong");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BarCode).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhanGiaCongVeKeHoach).HasColumnType("datetime");
            entity.Property(e => e.NguoiCapNhat).HasMaxLength(250);
        });

        modelBuilder.Entity<CuttingBanThanhPhamChiTiet>(entity =>
        {
            entity.HasKey(e => e.Ctbtpid);

            entity.ToTable("CUTTING_BanThanhPhamChiTiet");

            entity.Property(e => e.Ctbtpid).HasColumnName("CTBTPId");
            entity.Property(e => e.BarcodeBtp)
                .HasMaxLength(50)
                .HasColumnName("BarcodeBTP");
            entity.Property(e => e.Dan).HasMaxLength(250);
            entity.Property(e => e.Dhbtpid).HasColumnName("DHBTPId");
            entity.Property(e => e.Gach).HasMaxLength(250);
            entity.Property(e => e.ListPoid)
                .HasMaxLength(500)
                .HasColumnName("ListPOId");
            entity.Property(e => e.Mau).HasMaxLength(250);
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(500)
                .HasColumnName("PONo");
            entity.Property(e => e.Size).HasMaxLength(50);
            entity.Property(e => e.SoLuongMauKhongTt).HasColumnName("SoLuongMauKhongTT");
            entity.Property(e => e.Sttmau).HasColumnName("STTMau");
            entity.Property(e => e.Sttpo).HasColumnName("STTPO");

            entity.HasOne(d => d.Dhbtp).WithMany(p => p.CuttingBanThanhPhamChiTiets)
                .HasForeignKey(d => d.Dhbtpid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CUTTING_BanThanhPhamChiTiet_CUTTING_DatHangBanThanhPham");
        });

        modelBuilder.Entity<CuttingBanThanhPhamChiTiet2023>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CUTTING_BanThanhPhamChiTiet_2023");

            entity.Property(e => e.BarcodeBtp)
                .HasMaxLength(50)
                .HasColumnName("BarcodeBTP");
            entity.Property(e => e.Ctbtpid).HasColumnName("CTBTPId");
            entity.Property(e => e.Dan).HasMaxLength(250);
            entity.Property(e => e.Dhbtpid).HasColumnName("DHBTPId");
            entity.Property(e => e.Gach).HasMaxLength(250);
            entity.Property(e => e.ListPoid)
                .HasMaxLength(500)
                .HasColumnName("ListPOId");
            entity.Property(e => e.Mau).HasMaxLength(250);
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(500)
                .HasColumnName("PONo");
            entity.Property(e => e.Size).HasMaxLength(50);
            entity.Property(e => e.SoLuongMauKhongTt).HasColumnName("SoLuongMauKhongTT");
            entity.Property(e => e.Sttmau).HasColumnName("STTMau");
            entity.Property(e => e.Sttpo).HasColumnName("STTPO");
        });

        modelBuilder.Entity<CuttingBanThanhPhamChiTietOld>(entity =>
        {
            entity.HasKey(e => e.Ctbtpid);

            entity.ToTable("CUTTING_BanThanhPhamChiTiet_old");

            entity.Property(e => e.Ctbtpid).HasColumnName("CTBTPId");
            entity.Property(e => e.BarcodeBtp)
                .HasMaxLength(50)
                .HasColumnName("BarcodeBTP");
            entity.Property(e => e.Dan).HasMaxLength(250);
            entity.Property(e => e.Dhbtpid).HasColumnName("DHBTPId");
            entity.Property(e => e.Gach).HasMaxLength(250);
            entity.Property(e => e.ListPoid)
                .HasMaxLength(500)
                .HasColumnName("ListPOId");
            entity.Property(e => e.Mau).HasMaxLength(250);
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(500)
                .HasColumnName("PONo");
            entity.Property(e => e.Size).HasMaxLength(50);
            entity.Property(e => e.SoLuongMauKhongTt).HasColumnName("SoLuongMauKhongTT");
            entity.Property(e => e.Sttmau).HasColumnName("STTMau");
            entity.Property(e => e.Sttpo).HasColumnName("STTPO");

            entity.HasOne(d => d.Dhbtp).WithMany(p => p.CuttingBanThanhPhamChiTietOlds)
                .HasForeignKey(d => d.Dhbtpid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CUTTING_BanThanhPhamChiTiet_CUTTING_DatHangBanThanhPham_old");
        });

        modelBuilder.Entity<CuttingBanthanhphamLoi>(entity =>
        {
            entity.ToTable("CUTTING_BANTHANHPHAM_LOI");

            entity.Property(e => e.Barcode).HasMaxLength(250);
            entity.Property(e => e.IsCheck).HasColumnName("isCheck");
        });

        modelBuilder.Entity<CuttingBaoCaoDoKimGonDungTheu>(entity =>
        {
            entity.ToTable("Cutting_BaoCaoDoKim_GonDungTheu");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.NguoiKiem).HasMaxLength(250);
            entity.Property(e => e.NhomPo)
                .HasMaxLength(250)
                .HasColumnName("NhomPO");
            entity.Property(e => e.SoLuongSp).HasColumnName("SoLuongSP");
            entity.Property(e => e.SoMay).HasMaxLength(50);
            entity.Property(e => e.Style).HasMaxLength(250);
        });

        modelBuilder.Entity<CuttingBaoCaoDoKimGonDungTheuChiTiet>(entity =>
        {
            entity.ToTable("Cutting_BaoCaoDoKim_GonDungTheu_ChiTiet");

            entity.Property(e => e.ChiTiet).HasMaxLength(250);
            entity.Property(e => e.ChungLoai).HasMaxLength(250);
            entity.Property(e => e.Gio).HasMaxLength(50);
            entity.Property(e => e.NgayDo).HasColumnType("datetime");
            entity.Property(e => e.NguoiKiem).HasMaxLength(250);
        });

        modelBuilder.Entity<CuttingBtpKiemTraChatLuong>(entity =>
        {
            entity.ToTable("CUTTING_BTP_KiemTraChatLuong");

            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.Loai).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Po)
                .HasMaxLength(250)
                .HasColumnName("PO");
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenKh)
                .HasMaxLength(250)
                .HasColumnName("TenKH");
        });

        modelBuilder.Entity<CuttingBtpKiemTraChatLuongChiTiet>(entity =>
        {
            entity.ToTable("CUTTING_BTP_KiemTraChatLuong_ChiTiet");

            entity.Property(e => e.Item).HasMaxLength(250);
            entity.Property(e => e.MauSize).HasMaxLength(250);
            entity.Property(e => e.NgayKiem).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiKiem).HasMaxLength(250);
        });

        modelBuilder.Entity<CuttingBtpKiemTraChatLuongChiTietLoi>(entity =>
        {
            entity.ToTable("CUTTING_BTP_KiemTraChatLuong_ChiTiet_Loi");

            entity.Property(e => e.NhomLoi).HasMaxLength(50);
        });

        modelBuilder.Entity<CuttingCayVai>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Cutting_CayVai_New");

            entity.ToTable("Cutting_CayVai");

            entity.Property(e => e.Ctpgdid).HasColumnName("CTPGDId");
            entity.Property(e => e.DhidGoc).HasColumnName("DHIdGoc");
            entity.Property(e => e.MaCay).HasMaxLength(50);
            entity.Property(e => e.MaCayCu).HasMaxLength(50);
            entity.Property(e => e.MaHangGoc).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(150)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaRo).HasMaxLength(150);
            entity.Property(e => e.MaSoKien).HasMaxLength(150);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhomPogoc)
                .HasMaxLength(500)
                .HasColumnName("NhomPOGoc");
            entity.Property(e => e.Sl).HasColumnName("SL");
            entity.Property(e => e.SoLuongXuat).HasDefaultValue(0.0);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.TenNplgoc)
                .HasMaxLength(500)
                .HasColumnName("TenNPLGoc");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<CuttingCayVaiOld>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_CUTTING_CayVai_1");

            entity.ToTable("CUTTING_CayVai_Old", tb => tb.HasTrigger("Update_PhanTram_KhiInsertDongMoi"));

            entity.HasIndex(e => e.MaCay, "IX_CUTTING_CayVai").IsUnique();

            entity.Property(e => e.Ctpgdid).HasColumnName("CTPGDId");
            entity.Property(e => e.DhidGoc).HasColumnName("DHIdGoc");
            entity.Property(e => e.MaCay).HasMaxLength(50);
            entity.Property(e => e.MaCayCu).HasMaxLength(50);
            entity.Property(e => e.MaHangGoc).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(150)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaRo).HasMaxLength(150);
            entity.Property(e => e.MaSoKien).HasMaxLength(150);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhomPogoc)
                .HasMaxLength(500)
                .HasColumnName("NhomPOGoc");
            entity.Property(e => e.Sl).HasColumnName("SL");
            entity.Property(e => e.SoLuongXuat).HasDefaultValue(0.0);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.TenNplgoc)
                .HasMaxLength(500)
                .HasColumnName("TenNPLGoc");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<CuttingChungLoaiGiaCong>(entity =>
        {
            entity.ToTable("Cutting_ChungLoaiGiaCong");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.MaChungLoai).HasMaxLength(500);
        });

        modelBuilder.Entity<CuttingDanhSachBarcodeBtp>(entity =>
        {
            entity.HasKey(e => e.BarCodeId);

            entity.ToTable("CUTTING_DanhSachBarcodeBTP");

            entity.HasIndex(e => new { e.Mau, e.SoBan, e.TenSize, e.Dhbtpid }, "IX_CUTTING_DanhSachBarcodeBTP").IsDescending(false, false, false, true);

            entity.HasIndex(e => e.BarCode, "IX_CUTTING_DanhSachBarcodeBTP_1").IsDescending();

            entity.Property(e => e.BarCode).HasMaxLength(250);
            entity.Property(e => e.BarcodeCha).HasMaxLength(250);
            entity.Property(e => e.Ctbtpid).HasColumnName("CTBTPId");
            entity.Property(e => e.DaTaoPhieuXuat).HasDefaultValue(false);
            entity.Property(e => e.Dhbtpid).HasColumnName("DHBTPId");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.IdMaHangSigp).HasColumnName("IdMaHangSIGP");
            entity.Property(e => e.IsBoSung).HasColumnName("isBoSung");
            entity.Property(e => e.IsCatXong).HasColumnName("isCatXong");
            entity.Property(e => e.IsDanhSo).HasColumnName("isDanhSo");
            entity.Property(e => e.IsPhoiBo).HasColumnName("isPhoiBo");
            entity.Property(e => e.IsThayThan).HasColumnName("isThayThan");
            entity.Property(e => e.KyHieu).HasMaxLength(50);
            entity.Property(e => e.ListPoid)
                .HasMaxLength(500)
                .HasColumnName("ListPOId");
            entity.Property(e => e.MaDvgc)
                .HasMaxLength(50)
                .HasColumnName("MaDVGC");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.MaXeBtp)
                .HasMaxLength(50)
                .HasDefaultValue("*")
                .HasColumnName("MaXeBTP");
            entity.Property(e => e.Mau).HasMaxLength(50);
            entity.Property(e => e.NgayCapNhatMaXe).HasColumnType("datetime");
            entity.Property(e => e.NgayDanhSo).HasColumnType("datetime");
            entity.Property(e => e.NgayGiaoYeuCau).HasColumnType("datetime");
            entity.Property(e => e.NgayPhoiBo).HasColumnType("datetime");
            entity.Property(e => e.NgayThayThan).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhan).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhanGiaCongVe).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhanGiaCongVeKeHoach).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhanXuatGiaCong).HasColumnType("datetime");
            entity.Property(e => e.Poctid).HasColumnName("POCTId");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(500)
                .HasColumnName("PONo");
            entity.Property(e => e.SttbatDau).HasColumnName("STTBatDau");
            entity.Property(e => e.SttketThuc).HasColumnName("STTKetThuc");
            entity.Property(e => e.TenChuyen).HasMaxLength(50);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.ThoiGianCapNhatSoLuong).HasColumnType("datetime");
            entity.Property(e => e.TinhTrangBtp)
                .HasMaxLength(250)
                .HasColumnName("TinhTrangBTP");
            entity.Property(e => e.Tone).HasMaxLength(50);

            entity.HasOne(d => d.Ctbtp).WithMany(p => p.CuttingDanhSachBarcodeBtps)
                .HasForeignKey(d => d.Ctbtpid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CUTTING_DanhSachBarcodeBTP_CUTTING_BanThanhPhamChiTiet");
        });

        modelBuilder.Entity<CuttingDanhSachBarcodeBtp2023>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CUTTING_DanhSachBarcodeBTP_2023");

            entity.Property(e => e.BarCode).HasMaxLength(250);
            entity.Property(e => e.BarcodeCha).HasMaxLength(250);
            entity.Property(e => e.Ctbtpid).HasColumnName("CTBTPId");
            entity.Property(e => e.DaTaoPhieuXuat).HasDefaultValue(false);
            entity.Property(e => e.Dhbtpid).HasColumnName("DHBTPId");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.IdMaHangSigp).HasColumnName("IdMaHangSIGP");
            entity.Property(e => e.IsBoSung).HasColumnName("isBoSung");
            entity.Property(e => e.IsCatXong).HasColumnName("isCatXong");
            entity.Property(e => e.IsDanhSo).HasColumnName("isDanhSo");
            entity.Property(e => e.IsPhoiBo).HasColumnName("isPhoiBo");
            entity.Property(e => e.KyHieu).HasMaxLength(50);
            entity.Property(e => e.ListPoid)
                .HasMaxLength(500)
                .HasColumnName("ListPOId");
            entity.Property(e => e.MaDvgc)
                .HasMaxLength(50)
                .HasColumnName("MaDVGC");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.Mau).HasMaxLength(50);
            entity.Property(e => e.NgayDanhSo).HasColumnType("datetime");
            entity.Property(e => e.NgayGiaoYeuCau).HasColumnType("datetime");
            entity.Property(e => e.NgayPhoiBo).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhan).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhanGiaCongVe).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhanGiaCongVeKeHoach).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhanXuatGiaCong).HasColumnType("datetime");
            entity.Property(e => e.Poctid).HasColumnName("POCTId");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(500)
                .HasColumnName("PONo");
            entity.Property(e => e.SttbatDau).HasColumnName("STTBatDau");
            entity.Property(e => e.SttketThuc).HasColumnName("STTKetThuc");
            entity.Property(e => e.TenChuyen).HasMaxLength(50);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.ThoiGianCapNhatSoLuong).HasColumnType("datetime");
            entity.Property(e => e.TinhTrangBtp)
                .HasMaxLength(250)
                .HasColumnName("TinhTrangBTP");
            entity.Property(e => e.Tone).HasMaxLength(50);
        });

        modelBuilder.Entity<CuttingDanhSachBarcodeBtpBoSung>(entity =>
        {
            entity.ToTable("CUTTING_DanhSachBarcodeBTP_BoSung", tb => tb.HasTrigger("CAP_NHAT_DONG_BO_DanhSachBarcodeBTP_BoSung"));

            entity.HasIndex(e => e.BarcodeMoi, "IX_CUTTING_DanhSachBarcodeBTP_BoSung").IsDescending();

            entity.Property(e => e.BarCode).HasMaxLength(250);
            entity.Property(e => e.BarcodeMoi).HasMaxLength(100);
            entity.Property(e => e.DaIn).HasDefaultValue(false);
            entity.Property(e => e.IsCatXong).HasColumnName("isCatXong");
            entity.Property(e => e.IsDanhSo).HasColumnName("isDanhSo");
            entity.Property(e => e.IsPhoiBo).HasColumnName("isPhoiBo");
            entity.Property(e => e.IsThayThan).HasColumnName("isThayThan");
            entity.Property(e => e.MaXeBtp)
                .HasMaxLength(50)
                .HasDefaultValue("*")
                .HasColumnName("MaXeBTP");
            entity.Property(e => e.NgayBoSung).HasColumnType("datetime");
            entity.Property(e => e.NgayCapNhatMaXe).HasColumnType("datetime");
            entity.Property(e => e.NgayDanhSo).HasColumnType("datetime");
            entity.Property(e => e.NgayPhoiBo).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayThayThan).HasColumnType("datetime");
            entity.Property(e => e.NguoiBoSung).HasMaxLength(500);
            entity.Property(e => e.TinhTrangBtp)
                .HasMaxLength(250)
                .HasColumnName("TinhTrangBTP");
        });

        modelBuilder.Entity<CuttingDanhSachBarcodeBtpBoSungOld>(entity =>
        {
            entity.ToTable("CUTTING_DanhSachBarcodeBTP_BoSung_old");

            entity.HasIndex(e => new { e.IsDanhSo, e.IsPhoiBo, e.BarCode }, "IX_CUTTING_DanhSachBarcodeBTP_BoSung_old").IsDescending(false, false, true);

            entity.Property(e => e.BarCode).HasMaxLength(250);
            entity.Property(e => e.BarcodeMoi).HasMaxLength(500);
            entity.Property(e => e.DaIn).HasDefaultValue(false);
            entity.Property(e => e.IsCatXong).HasColumnName("isCatXong");
            entity.Property(e => e.IsDanhSo).HasColumnName("isDanhSo");
            entity.Property(e => e.IsPhoiBo).HasColumnName("isPhoiBo");
            entity.Property(e => e.NgayBoSung).HasColumnType("datetime");
            entity.Property(e => e.NgayDanhSo).HasColumnType("datetime");
            entity.Property(e => e.NgayPhoiBo).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiBoSung).HasMaxLength(500);
            entity.Property(e => e.TinhTrangBtp)
                .HasMaxLength(250)
                .HasColumnName("TinhTrangBTP");
        });

        modelBuilder.Entity<CuttingDanhSachBarcodeBtpOld>(entity =>
        {
            entity.HasKey(e => e.BarCodeId).HasName("PK_CUTTING_DanhSachBarcodeBTP1");

            entity.ToTable("CUTTING_DanhSachBarcodeBTP_old");

            entity.HasIndex(e => new { e.Mau, e.SoBan, e.TenSize, e.Dhbtpid }, "IX_CUTTING_DanhSachBarcodeBTP").IsDescending(false, false, false, true);

            entity.Property(e => e.BarCode).HasMaxLength(250);
            entity.Property(e => e.BarcodeCha).HasMaxLength(250);
            entity.Property(e => e.Ctbtpid).HasColumnName("CTBTPId");
            entity.Property(e => e.DaTaoPhieuXuat).HasDefaultValue(false);
            entity.Property(e => e.Dhbtpid).HasColumnName("DHBTPId");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.IdMaHangSigp).HasColumnName("IdMaHangSIGP");
            entity.Property(e => e.IsBoSung).HasColumnName("isBoSung");
            entity.Property(e => e.IsCatXong).HasColumnName("isCatXong");
            entity.Property(e => e.IsDanhSo).HasColumnName("isDanhSo");
            entity.Property(e => e.IsPhoiBo).HasColumnName("isPhoiBo");
            entity.Property(e => e.KyHieu).HasMaxLength(50);
            entity.Property(e => e.ListPoid)
                .HasMaxLength(500)
                .HasColumnName("ListPOId");
            entity.Property(e => e.MaDvgc)
                .HasMaxLength(50)
                .HasColumnName("MaDVGC");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.Mau).HasMaxLength(50);
            entity.Property(e => e.NgayDanhSo).HasColumnType("datetime");
            entity.Property(e => e.NgayGiaoYeuCau).HasColumnType("datetime");
            entity.Property(e => e.NgayPhoiBo).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhan).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhanGiaCongVe).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhanGiaCongVeKeHoach).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhanXuatGiaCong).HasColumnType("datetime");
            entity.Property(e => e.Poctid).HasColumnName("POCTId");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(500)
                .HasColumnName("PONo");
            entity.Property(e => e.SttbatDau).HasColumnName("STTBatDau");
            entity.Property(e => e.SttketThuc).HasColumnName("STTKetThuc");
            entity.Property(e => e.TenChuyen).HasMaxLength(50);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.ThoiGianCapNhatSoLuong).HasColumnType("datetime");
            entity.Property(e => e.TinhTrangBtp)
                .HasMaxLength(250)
                .HasColumnName("TinhTrangBTP");
            entity.Property(e => e.Tone).HasMaxLength(50);

            entity.HasOne(d => d.Ctbtp).WithMany(p => p.CuttingDanhSachBarcodeBtpOlds)
                .HasForeignKey(d => d.Ctbtpid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CUTTING_DanhSachBarcodeBTP_CUTTING_BanThanhPhamChiTiet_old");
        });

        modelBuilder.Entity<CuttingDatHangBanThanhPham>(entity =>
        {
            entity.HasKey(e => e.Dhbtpid);

            entity.ToTable("CUTTING_DatHangBanThanhPham");

            entity.Property(e => e.Dhbtpid).HasColumnName("DHBTPId");
            entity.Property(e => e.DanhSachPo)
                .HasMaxLength(250)
                .HasColumnName("DanhSachPO");
            entity.Property(e => e.Ddhid).HasColumnName("DDHId");
            entity.Property(e => e.GhiChu1).HasMaxLength(500);
            entity.Property(e => e.IsEpNhan).HasColumnName("isEpNhan");
            entity.Property(e => e.IsIn).HasColumnName("isIn");
            entity.Property(e => e.IsTheu).HasColumnName("isTheu");
            entity.Property(e => e.LoaiHinh).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.MaPhieuBtp)
                .HasMaxLength(250)
                .HasColumnName("MaPhieuBTP");
            entity.Property(e => e.NgayGiaoYeuCau).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhan).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.TenNguoiXacNhan).HasMaxLength(250);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("MoiTao");
        });

        modelBuilder.Entity<CuttingDatHangBanThanhPham2023>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CUTTING_DatHangBanThanhPham_2023");

            entity.Property(e => e.DanhSachPo)
                .HasMaxLength(250)
                .HasColumnName("DanhSachPO");
            entity.Property(e => e.Ddhid).HasColumnName("DDHId");
            entity.Property(e => e.Dhbtpid).HasColumnName("DHBTPId");
            entity.Property(e => e.GhiChu1).HasMaxLength(500);
            entity.Property(e => e.IsEpNhan).HasColumnName("isEpNhan");
            entity.Property(e => e.IsIn).HasColumnName("isIn");
            entity.Property(e => e.IsTheu).HasColumnName("isTheu");
            entity.Property(e => e.LoaiHinh).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.MaPhieuBtp)
                .HasMaxLength(250)
                .HasColumnName("MaPhieuBTP");
            entity.Property(e => e.NgayGiaoYeuCau).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhan).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.TenNguoiXacNhan).HasMaxLength(250);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("MoiTao");
        });

        modelBuilder.Entity<CuttingDatHangBanThanhPhamOld>(entity =>
        {
            entity.HasKey(e => e.Dhbtpid);

            entity.ToTable("CUTTING_DatHangBanThanhPham_old");

            entity.HasIndex(e => new { e.ListDanhSoId, e.Ddhid }, "IX_CUTTING_DatHangBanThanhPham").IsDescending();

            entity.Property(e => e.Dhbtpid).HasColumnName("DHBTPId");
            entity.Property(e => e.DanhSachPo)
                .HasMaxLength(250)
                .HasColumnName("DanhSachPO");
            entity.Property(e => e.Ddhid).HasColumnName("DDHId");
            entity.Property(e => e.GhiChu1).HasMaxLength(500);
            entity.Property(e => e.IsEpNhan).HasColumnName("isEpNhan");
            entity.Property(e => e.IsIn).HasColumnName("isIn");
            entity.Property(e => e.IsTheu).HasColumnName("isTheu");
            entity.Property(e => e.LoaiHinh).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.MaPhieuBtp)
                .HasMaxLength(250)
                .HasColumnName("MaPhieuBTP");
            entity.Property(e => e.NgayGiaoYeuCau).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhan).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.TenNguoiXacNhan).HasMaxLength(250);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("MoiTao");
        });

        modelBuilder.Entity<CuttingHoachToanLuuKhaiBaoDetailBanCat>(entity =>
        {
            entity.ToTable("Cutting_HoachToan_LuuKhaiBao_Detail_BanCat");

            entity.Property(e => e.IdbanCat).HasColumnName("IDBanCat");
            entity.Property(e => e.IdbanCatCha).HasColumnName("IDBanCatCha");
            entity.Property(e => e.MauSanPham).HasMaxLength(250);
            entity.Property(e => e.NhomSizeSoDo).HasMaxLength(500);
            entity.Property(e => e.NuocXuat).HasMaxLength(250);
            entity.Property(e => e.PhanTramCoRut).HasMaxLength(50);
            entity.Property(e => e.PhieuHachToanIdBanHanh).HasColumnName("PhieuHachToanId_BanHanh");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Poids)
                .HasMaxLength(250)
                .HasColumnName("POIds");
            entity.Property(e => e.SoChungTu).HasMaxLength(50);
            entity.Property(e => e.SoDo).HasMaxLength(250);
            entity.Property(e => e.SoLop).HasMaxLength(50);
            entity.Property(e => e.SoPhieu).HasMaxLength(100);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.ThuTuPhieu).HasMaxLength(50);
            entity.Property(e => e.ThuTuSoDo).HasMaxLength(50);
            entity.Property(e => e.Tone).HasMaxLength(500);
        });

        modelBuilder.Entity<CuttingHoachToanLuuKhaiBaoDetailDanhSachPo>(entity =>
        {
            entity.ToTable("Cutting_HoachToan_LuuKhaiBao_Detail_DanhSachPO");

            entity.Property(e => e.Dan).HasMaxLength(500);
            entity.Property(e => e.Gach).HasMaxLength(500);
            entity.Property(e => e.MauSanPham).HasMaxLength(500);
            entity.Property(e => e.Pono)
                .HasMaxLength(500)
                .HasColumnName("PONo");
            entity.Property(e => e.Stt).HasColumnName("STT");
        });

        modelBuilder.Entity<CuttingHoachToanLuuKhaiBaoDetailMauSanPham>(entity =>
        {
            entity.ToTable("Cutting_HoachToan_LuuKhaiBao_Detail_MauSanPham");

            entity.Property(e => e.MauSanPham).HasMaxLength(500);
            entity.Property(e => e.Stt).HasColumnName("STT");
        });

        modelBuilder.Entity<CuttingHoachToanLuuKhaiBaoDetailTacNghiep>(entity =>
        {
            entity.ToTable("Cutting_HoachToan_LuuKhaiBao_Detail_TacNghiep");

            entity.Property(e => e.Mau).HasMaxLength(500);
            entity.Property(e => e.Order).HasMaxLength(500);
            entity.Property(e => e.Stt).HasColumnName("STT");
        });

        modelBuilder.Entity<CuttingHoachToanLuuKhaiBaoListDanhSo>(entity =>
        {
            entity.ToTable("Cutting_HoachToan_LuuKhaiBao_ListDanhSo");

            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiTao).HasMaxLength(250);
            entity.Property(e => e.TableSchema).HasColumnName("tableSchema");
            entity.Property(e => e.TableType)
                .HasMaxLength(50)
                .HasColumnName("tableType");
            entity.Property(e => e.TableValue).HasColumnName("tableValue");
        });

        modelBuilder.Entity<CuttingHoachToanLuuKhaiBaoMaster>(entity =>
        {
            entity.ToTable("Cutting_HoachToan_LuuKhaiBao_Master");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.ListPo).HasColumnName("ListPO");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.SizeBatDau).HasMaxLength(50);
            entity.Property(e => e.TenChungLoai).HasMaxLength(250);
        });

        modelBuilder.Entity<CuttingKeHoachCat>(entity =>
        {
            entity.HasKey(e => e.KeHoachId);

            entity.ToTable("CUTTING_KeHoachCat", tb => tb.HasTrigger("Cutting_BTP_TrangThai_BaoCao_Them_TuKeHoachCat_Trigger"));

            entity.Property(e => e.Btp).HasColumnName("BTP");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Item).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.Mau).HasMaxLength(500);
            entity.Property(e => e.NgayDanhSoKh)
                .HasColumnType("datetime")
                .HasColumnName("NgayDanhSoKH");
            entity.Property(e => e.NgayPhoiBoKh)
                .HasColumnType("datetime")
                .HasColumnName("NgayPhoiBoKH");
            entity.Property(e => e.NgayThayThanKh)
                .HasColumnType("datetime")
                .HasColumnName("NgayThayThanKH");
            entity.Property(e => e.NgayThucHien).HasColumnType("datetime");
            entity.Property(e => e.NguoiDanhSoKh)
                .HasMaxLength(50)
                .HasColumnName("NguoiDanhSoKH");
            entity.Property(e => e.NguoiPhoiBoKh)
                .HasMaxLength(50)
                .HasColumnName("NguoiPhoiBoKH");
            entity.Property(e => e.NguoiThayThanKh)
                .HasMaxLength(50)
                .HasColumnName("NguoiThayThanKH");
            entity.Property(e => e.NhomPo)
                .HasMaxLength(500)
                .HasColumnName("NhomPO");
            entity.Property(e => e.Poid)
                .HasMaxLength(500)
                .HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(500)
                .HasColumnName("PONO");
            entity.Property(e => e.Size)
                .HasMaxLength(50)
                .HasColumnName("SIZE");
            entity.Property(e => e.SoDo).HasMaxLength(500);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.TenChuyen).HasMaxLength(50);
            entity.Property(e => e.TenViTriBanCat).HasMaxLength(500);
            entity.Property(e => e.ThucHienDs).HasColumnName("ThucHienDS");
            entity.Property(e => e.ThucHienPb).HasColumnName("ThucHienPB");
            entity.Property(e => e.ThucHienTt).HasColumnName("ThucHienTT");
            entity.Property(e => e.TinhTrangDanhSoKh)
                .HasMaxLength(50)
                .HasColumnName("TinhTrangDanhSoKH");
            entity.Property(e => e.TinhTrangPhoiBoKh)
                .HasMaxLength(50)
                .HasColumnName("TinhTrangPhoiBoKH");
            entity.Property(e => e.TinhTrangThayThanKh)
                .HasMaxLength(50)
                .HasColumnName("TinhTrangThayThanKH");
        });

        modelBuilder.Entity<CuttingKeHoachTuan>(entity =>
        {
            entity.HasKey(e => e.KeHoachTuanId);

            entity.ToTable("CUTTING_KeHoachTuan");

            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.DongBoNpl)
                .HasDefaultValue(0)
                .HasColumnName("DongBoNPL");
            entity.Property(e => e.IsCapNhatCat).HasColumnName("isCapNhatCat");
            entity.Property(e => e.IsCapNhatDinhMuc).HasColumnName("isCapNhatDinhMuc");
            entity.Property(e => e.IsCapNhatMayRa).HasColumnName("isCapNhatMayRa");
            entity.Property(e => e.IsCapNhatVaoChuyen).HasColumnName("isCapNhatVaoChuyen");
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NhapKho).HasComputedColumnSql("([MayRa])", false);
            entity.Property(e => e.SoVonDongBo).HasComputedColumnSql("(case when [DinhMuc]=(0) then (0) else [Cat]/[DinhMuc] end)", false);
            entity.Property(e => e.TinhTrang).HasMaxLength(150);
            entity.Property(e => e.XuatKho).HasDefaultValue(0);
        });

        modelBuilder.Entity<CuttingKhoBtp>(entity =>
        {
            entity.ToTable("Cutting_KhoBTP");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.NhapTk).HasColumnName("NhapTK");
            entity.Property(e => e.Po)
                .HasMaxLength(500)
                .HasColumnName("PO");
            entity.Property(e => e.Poid)
                .HasMaxLength(500)
                .HasColumnName("POId");
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.ThangBaoCao).HasColumnType("datetime");
            entity.Property(e => e.TonCuoi).HasComputedColumnSql("((((isnull([TonDau],(0))+isnull([NhapTK],(0)))+isnull([NhapKhac],(0)))-isnull([XuatMayRa],(0)))-isnull([XuatKhac],(0)))", false);
            entity.Property(e => e.TongNhap).HasComputedColumnSql("(isnull([NhapTK],(0))+isnull([NhapKhac],(0)))", false);
            entity.Property(e => e.TongXuat).HasComputedColumnSql("(isnull([XuatMayRa],(0))+isnull([XuatKhac],(0)))", false);

            entity.HasOne(d => d.Dh).WithMany(p => p.CuttingKhoBtps)
                .HasForeignKey(d => d.Dhid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Cutting_KhoBTP_OMM_DonHang");
        });

        modelBuilder.Entity<CuttingKhoBtpNhaMayKhac>(entity =>
        {
            entity.HasKey(e => e.NhaMayKhacId);

            entity.ToTable("CUTTING_KhoBTP_NhaMayKhac");

            entity.Property(e => e.TenNhaMay).HasMaxLength(500);
        });

        modelBuilder.Entity<CuttingKhoBtpNhapKhac>(entity =>
        {
            entity.ToTable("CUTTING_KhoBTP_NhapKhac");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.KyHieu).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MauSanPham).HasMaxLength(500);
            entity.Property(e => e.NgayNhap).HasColumnType("datetime");
            entity.Property(e => e.Po)
                .HasMaxLength(500)
                .HasColumnName("PO");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.TenSize).HasMaxLength(500);
            entity.Property(e => e.Tone).HasMaxLength(500);
        });

        modelBuilder.Entity<CuttingKhoBtpXuatKhac>(entity =>
        {
            entity.ToTable("CUTTING_KhoBTP_XuatKhac");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.KyHieu).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MauSanPham).HasMaxLength(500);
            entity.Property(e => e.NgayXuat).HasColumnType("datetime");
            entity.Property(e => e.Po)
                .HasMaxLength(500)
                .HasColumnName("PO");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.TenSize).HasMaxLength(500);
            entity.Property(e => e.Tone).HasMaxLength(500);
        });

        modelBuilder.Entity<CuttingLeadtime>(entity =>
        {
            entity.ToTable("CUTTING_LEADTIME");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LoaiGiaCong).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiCapNhat).HasMaxLength(250);
            entity.Property(e => e.NguoiTao).HasMaxLength(250);
        });

        modelBuilder.Entity<CuttingLichSuBanHanhListDanhSo>(entity =>
        {
            entity.ToTable("CUTTING_LichSuBanHanhListDanhSo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GlkSize)
                .HasMaxLength(50)
                .HasColumnName("glkSize");
            entity.Property(e => e.MDhid).HasColumnName("mDHId");
            entity.Property(e => e.MIsGop).HasColumnName("mIsGop");
            entity.Property(e => e.MLoaiNguyenLieu).HasColumnName("mLoaiNguyenLieu");
            entity.Property(e => e.MMaHang).HasColumnName("mMaHang");
            entity.Property(e => e.MMauNuoc).HasColumnName("mMau_Nuoc");
            entity.Property(e => e.MNhomCatId).HasColumnName("mNhomCatId");
            entity.Property(e => e.MPo).HasColumnName("mPO");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SpinSoLopToiDa).HasColumnName("spinSoLopToiDa");
            entity.Property(e => e.SpinSoSanPhamToiDa).HasColumnName("spinSoSanPhamToiDa");
            entity.Property(e => e.SpinSoSanPhamToiThieu).HasColumnName("spinSoSanPhamToiThieu");
        });

        modelBuilder.Entity<CuttingListDanhSo>(entity =>
        {
            entity.HasKey(e => e.ListDanhSoId);

            entity.ToTable("CUTTING_ListDanhSo");

            entity.Property(e => e.DanhSachPo)
                .HasMaxLength(500)
                .HasColumnName("DanhSachPO");
            entity.Property(e => e.Ddhid).HasColumnName("DDHId");
            entity.Property(e => e.IsBanHanhChuyenMay).HasColumnName("isBanHanhChuyenMay");
            entity.Property(e => e.LoaiNguyenLieu).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("moitao");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<CuttingListDanhSoChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietId);

            entity.ToTable("CUTTING_ListDanhSo_ChiTiet");

            entity.Property(e => e.Dan).HasMaxLength(500);
            entity.Property(e => e.Gach).HasMaxLength(500);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.IsMauKhongTinhTien).HasColumnName("isMauKhongTinhTien");
            entity.Property(e => e.MauSanPham).HasMaxLength(500);
            entity.Property(e => e.NgayGuiIn).HasColumnType("datetime");
            entity.Property(e => e.NgayGuiTheu).HasColumnType("datetime");
            entity.Property(e => e.NgayNhanIn).HasColumnType("datetime");
            entity.Property(e => e.NgayNhanThue).HasColumnType("datetime");
            entity.Property(e => e.NgayXuat).HasColumnType("datetime");
            entity.Property(e => e.NhomPo)
                .HasMaxLength(500)
                .HasColumnName("NhomPO");
            entity.Property(e => e.NuocXuat).HasMaxLength(50);
            entity.Property(e => e.PhanTramCoRut).HasMaxLength(500);
            entity.Property(e => e.PhieuHachToanIdBanHanh).HasColumnName("PhieuHachToanId_BanHanh");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Poids)
                .HasMaxLength(500)
                .HasColumnName("POIds");
            entity.Property(e => e.SoChungTu).HasMaxLength(500);
            entity.Property(e => e.SoDo).HasMaxLength(500);
            entity.Property(e => e.SttbanCatDieuChinh)
                .HasDefaultValue(0)
                .HasColumnName("STTBanCatDieuChinh");
            entity.Property(e => e.SttbatDau).HasColumnName("STTBatDau");
            entity.Property(e => e.SttketThuc).HasColumnName("STTKetThuc");
            entity.Property(e => e.Sttmau).HasColumnName("STTMau");
            entity.Property(e => e.Sttpo).HasColumnName("STTPO");
            entity.Property(e => e.TenMau).HasMaxLength(500);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.Tone).HasMaxLength(500);

            entity.HasOne(d => d.ListDanhSo).WithMany(p => p.CuttingListDanhSoChiTiets)
                .HasForeignKey(d => d.ListDanhSoId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CUTTING_ListDanhSo_ChiTiet_CUTTING_ListDanhSo");
        });

        modelBuilder.Entity<CuttingListDanhSoChiTietChuyenXacNhanDongBo>(entity =>
        {
            entity.HasKey(e => e.IdXacNhan);

            entity.ToTable("Cutting_ListDanhSo_ChiTiet_ChuyenXacNhanDongBo", tb => tb.HasTrigger("CAP_NHAT_DONG_BO"));

            entity.HasIndex(e => new { e.Dhid, e.CumPo, e.SoBan, e.MauSanPham, e.TenSize, e.ListDanhSoId, e.IsDanhSo, e.IsPhoiBo }, "IX_Cutting_ListDanhSo_ChiTiet_ChuyenXacNhanDongBo").IsDescending(true, false, false, false, false, true, false, false);

            entity.HasIndex(e => e.LoaiNguyenLieu, "IX_Cutting_ListDanhSo_ChiTiet_ChuyenXacNhanDongBo_1");

            entity.Property(e => e.Barcode).HasComputedColumnSql("((((((((((((((CONVERT([nvarchar],[ListDanhSoId])+'/')+CONVERT([nvarchar],[DHId]))+'/')+[NhomPO])+'/')+[LoaiNguyenLieu])+'/')+[MauSanPham])+'/')+[TenSize])+'/')+CONVERT([nvarchar],[SoBan]))+'/')+CONVERT([nvarchar],[ChuyenId]))", false);
            entity.Property(e => e.CumPo)
                .HasMaxLength(50)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.IsCatXong).HasColumnName("isCatXong");
            entity.Property(e => e.IsDanhSo).HasColumnName("isDanhSo");
            entity.Property(e => e.IsDanhSoXong).HasColumnName("isDanhSo_Xong");
            entity.Property(e => e.IsPhoiBo).HasColumnName("isPhoiBo");
            entity.Property(e => e.IsPhoiBoXong).HasColumnName("isPhoiBo_Xong");
            entity.Property(e => e.IsThayThan).HasColumnName("isThayThan");
            entity.Property(e => e.IsXacNhan).HasColumnName("isXacNhan");
            entity.Property(e => e.LoaiNguyenLieu).HasMaxLength(250);
            entity.Property(e => e.MaXeBtp)
                .HasMaxLength(50)
                .HasDefaultValue("*")
                .HasColumnName("MaXeBTP");
            entity.Property(e => e.MauSanPham).HasMaxLength(100);
            entity.Property(e => e.NgayCapNhatMaXe).HasColumnType("datetime");
            entity.Property(e => e.NgayDanhSo).HasColumnType("datetime");
            entity.Property(e => e.NgayPhoiBo).HasColumnType("datetime");
            entity.Property(e => e.NgayThayThan).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhan).HasColumnType("datetime");
            entity.Property(e => e.NguoiXacNhan).HasMaxLength(500);
            entity.Property(e => e.NhomPo).HasColumnName("NhomPO");
            entity.Property(e => e.Poids).HasColumnName("POIds");
            entity.Property(e => e.Size).HasMaxLength(250);
            entity.Property(e => e.SttbatDau).HasColumnName("STTBatDau");
            entity.Property(e => e.SttketThuc).HasColumnName("STTKetThuc");
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.TinhTrangBtp)
                .HasMaxLength(250)
                .HasColumnName("TinhTrangBTP");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<CuttingListDanhSoChiTietChuyenXacNhanDongBoChiTietIn>(entity =>
        {
            entity.ToTable("Cutting_ListDanhSo_ChiTiet_ChuyenXacNhanDongBo_ChiTietIn");

            entity.HasIndex(e => e.Id, "IX_Cutting_ListDanhSo_ChiTiet_ChuyenXacNhanDongBo_ChiTietIn").IsUnique();

            entity.HasIndex(e => e.Stt, "IX_Cutting_ListDanhSo_ChiTiet_ChuyenXacNhanDongBo_ChiTietIn_1").IsUnique();

            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.LoaiNguyenLieu).HasMaxLength(500);
            entity.Property(e => e.MauSanPham).HasMaxLength(500);
            entity.Property(e => e.NhomPo)
                .HasMaxLength(500)
                .HasColumnName("NhomPO");
            entity.Property(e => e.Poids)
                .HasMaxLength(500)
                .HasColumnName("POIds");
            entity.Property(e => e.Size).HasMaxLength(250);
            entity.Property(e => e.Stt)
                .HasMaxLength(100)
                .HasColumnName("STT");
        });

        modelBuilder.Entity<CuttingListDanhSoChiTietPo>(entity =>
        {
            entity.ToTable("CUTTING_ListDanhSo_ChiTiet_PO");

            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(150)
                .HasColumnName("PONo");
        });

        modelBuilder.Entity<CuttingPhieuGiacSoDo>(entity =>
        {
            entity.ToTable("CUTTING_PhieuGiacSoDo");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiTao).HasMaxLength(50);
            entity.Property(e => e.Poids)
                .HasMaxLength(100)
                .HasColumnName("POIds");
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
            entity.Property(e => e.SuDungRap).HasMaxLength(100);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("MoiTao");
        });

        modelBuilder.Entity<CuttingPhieuGiacSoDoChiTiet>(entity =>
        {
            entity.ToTable("CUTTING_PhieuGiacSoDo_ChiTiet");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Kho).HasMaxLength(50);
            entity.Property(e => e.NguoiLap).HasMaxLength(50);
            entity.Property(e => e.NguyenLieu).HasMaxLength(500);
            entity.Property(e => e.Size).HasMaxLength(100);
            entity.Property(e => e.SltungSoDo).HasColumnName("SLTungSoDo");
        });

        modelBuilder.Entity<CuttingPhieuHachToanBangKhaiBao>(entity =>
        {
            entity.ToTable("Cutting_PhieuHachToan_BangKhaiBao");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.LoaiNguyenLieu).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.Ponos)
                .HasMaxLength(500)
                .HasColumnName("PONOs");
            entity.Property(e => e.Size).HasMaxLength(500);
            entity.Property(e => e.Sttsize).HasColumnName("STTSize");
        });

        modelBuilder.Entity<CuttingPhieuHachToanThayThan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_CUTTING_PhieuHachToan_ThayThan_1");

            entity.ToTable("CUTTING_PhieuHachToan_ThayThan");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdPhieuHachToan).HasColumnName("idPhieuHachToan");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Poids).HasColumnName("POIds");
            entity.Property(e => e.Ponos).HasColumnName("PONOs");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<CuttingPhieuHoachToan>(entity =>
        {
            entity.HasKey(e => e.PhieuHoachToanId).HasName("PK_Cutting_PhieuHoachToan");

            entity.ToTable("CUTTING_PhieuHoachToan");

            entity.HasIndex(e => e.SoPhieu, "IX_CUTTING_PhieuHoachToan").IsUnique();

            entity.HasIndex(e => new { e.Dhid, e.LoaiNguyenLieu, e.NgayThang, e.IsCatXong, e.DaHoachToan }, "IX_CUTTING_PhieuHoachToan_1").IsDescending(true, false, true, false, false);

            entity.Property(e => e.Cbmhduyet)
                .HasMaxLength(500)
                .HasColumnName("CBMHDuyet");
            entity.Property(e => e.CoVocSoDo).HasMaxLength(250);
            entity.Property(e => e.DaDuyetCbmh)
                .HasDefaultValue(false)
                .HasColumnName("DaDuyetCBMH");
            entity.Property(e => e.DaHoachToan).HasDefaultValue(false);
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.IsCatBatDau)
                .HasDefaultValue(false)
                .HasColumnName("isCatBatDau");
            entity.Property(e => e.IsCatXong)
                .HasDefaultValue(false)
                .HasColumnName("isCatXong");
            entity.Property(e => e.IsComputer)
                .HasDefaultValue(true)
                .HasColumnName("isComputer");
            entity.Property(e => e.ListPo)
                .HasMaxLength(500)
                .HasColumnName("ListPO");
            entity.Property(e => e.LoaiNguyenLieu).HasMaxLength(250);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.NgatCatBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayCatXong).HasColumnType("datetime");
            entity.Property(e => e.NgayGioDuyet).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayThang).HasColumnType("datetime");
            entity.Property(e => e.NguoiCapNhatCatBatDau).HasMaxLength(500);
            entity.Property(e => e.NguoiCapNhatCatXong).HasMaxLength(500);
            entity.Property(e => e.NguoiHachToan).HasMaxLength(500);
            entity.Property(e => e.NhomSizeSoDo).HasMaxLength(500);
            entity.Property(e => e.PhanTramCoRut).HasMaxLength(500);
            entity.Property(e => e.PocoNuocXuat)
                .HasMaxLength(500)
                .HasColumnName("POCoNuocXuat");
            entity.Property(e => e.SoChungTu).HasMaxLength(500);
            entity.Property(e => e.SoPhieu)
                .HasMaxLength(50)
                .HasComputedColumnSql("(CONVERT([nvarchar](50),[PhieuHoachToanId]))", false);
            entity.Property(e => e.SoPhieuCu).HasMaxLength(50);
            entity.Property(e => e.Sttpht)
                .HasComputedColumnSql("(CONVERT([int],substring([ThuTuPhieu],(2),charindex('/',[ThuTuPhieu],(0))-(2))))", false)
                .HasColumnName("STTPHT");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.ThuTuPhieu).HasMaxLength(50);
            entity.Property(e => e.TinhTrang).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Tone).HasMaxLength(500);
            entity.Property(e => e.TongSoLop).HasDefaultValue(0);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(250)
                .HasDefaultValue("CHƯA TRẢI");
        });

        modelBuilder.Entity<CuttingPhieuHoachToanChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietPhieuHoachToanId);

            entity.ToTable("CUTTING_PhieuHoachToan_ChiTiet", tb =>
                {
                    tb.HasTrigger("CapNhatThongTinPhieuHachToan");
                    tb.HasTrigger("CapNhatThongTinPhieuHachToan_delete");
                    tb.HasTrigger("CapNhatThongTinPhieuHachToan_update");
                });

            entity.Property(e => e.Cbmhduyet)
                .HasMaxLength(500)
                .HasColumnName("CBMHDuyet");
            entity.Property(e => e.DaDuyetCbmh)
                .HasDefaultValue(false)
                .HasColumnName("DaDuyetCBMH");
            entity.Property(e => e.MaCay).HasMaxLength(150);
            entity.Property(e => e.MauLot).HasMaxLength(250);
            entity.Property(e => e.NgayGioDuyet).HasColumnType("datetime");
            entity.Property(e => e.NgayTaoCt)
                .HasColumnType("datetime")
                .HasColumnName("NgayTaoCT");
            entity.Property(e => e.NguyenCay).HasComment("(case when ((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))=(0) AND (isnull([Met],(0))-isnull([TieuHaoThucTe],(0)))>(14) then isnull([Met],(0))-isnull([TieuHaoThucTe],(0)) else (0) end)");
            entity.Property(e => e.NoiDungXuLyThieuVai).HasColumnType("ntext");
            entity.Property(e => e.SoBtp).HasColumnName("SoBTP");
            entity.Property(e => e.Thieu).HasComment("(case when ((((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))-isnull([Met],(0)))<(0) AND ((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))>(0) then (((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))-isnull([Met],(0)) else (0) end)");
            entity.Property(e => e.Thua).HasComment("(case when ((((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))-isnull([Met],(0)))>(0) AND ((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))>(0) then (((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))-isnull([Met],(0)) when ((((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))-isnull([Met],(0)))<=(14) AND ((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))=(0) then (((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))-isnull([Met],(0)) else (0) end)");
            entity.Property(e => e.ThucTe).HasComment("(((isnull([ThuHoiMot],(0))+isnull([ThuHoiHai],(0)))+isnull([ThuHoiBa],(0)))+isnull([TieuHaoThucTe],(0)))");

            entity.HasOne(d => d.PhieuHoachToan).WithMany(p => p.CuttingPhieuHoachToanChiTiets)
                .HasForeignKey(d => d.PhieuHoachToanId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CUTTING_PhieuHoachToan_ChiTiet_Cutting_PhieuHoachToan");
        });

        modelBuilder.Entity<CuttingPhieuHoachToanMau>(entity =>
        {
            entity.HasKey(e => e.IdMau);

            entity.ToTable("CUTTING_PhieuHoachToan_Mau", tb =>
                {
                    tb.HasTrigger("CapNhatThongTinPhieuHachToan_Mau_ThemMoi");
                    tb.HasTrigger("CapNhatThongTinPhieuHachToan_Mau_delete");
                    tb.HasTrigger("CapNhatThongTinPhieuHachToan_Mau_update");
                });

            entity.Property(e => e.IsGop).HasColumnName("isGOP");
            entity.Property(e => e.MauSanPham).HasMaxLength(150);
            entity.Property(e => e.NuocXuat).HasMaxLength(500);
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Poids)
                .HasMaxLength(500)
                .HasColumnName("POIds");
            entity.Property(e => e.Ponos)
                .HasMaxLength(500)
                .HasColumnName("PONOs");
            entity.Property(e => e.ToneMau).HasMaxLength(500);

            entity.HasOne(d => d.PhieuHoachToan).WithMany(p => p.CuttingPhieuHoachToanMaus)
                .HasForeignKey(d => d.PhieuHoachToanId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CUTTING_PhieuHoachToan_Mau_Cutting_PhieuHoachToan");
        });

        modelBuilder.Entity<CuttingPhieuHoachToanThayThanChiTiet>(entity =>
        {
            entity.ToTable("CUTTING_PhieuHoachToan_ThayThanChiTiet");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdPhieuHachToan).HasColumnName("idPhieuHachToan");
            entity.Property(e => e.IdPhieuThayThan).HasColumnName("idPhieuThayThan");
        });

        modelBuilder.Entity<CuttingPhieuXuatKhoBtp>(entity =>
        {
            entity.HasKey(e => e.PhieuXuatKhoBtpid);

            entity.ToTable("CUTTING_PhieuXuatKhoBTP");

            entity.Property(e => e.PhieuXuatKhoBtpid).HasColumnName("PhieuXuatKhoBTPId");
            entity.Property(e => e.Kid).HasColumnName("KID");
            entity.Property(e => e.KtgiamDoc)
                .HasMaxLength(50)
                .HasColumnName("KTGiamDoc");
            entity.Property(e => e.KtkeToan)
                .HasMaxLength(50)
                .HasColumnName("KTKeToan");
            entity.Property(e => e.KtthuKho)
                .HasMaxLength(50)
                .HasColumnName("KTThuKho");
            entity.Property(e => e.LyDoXuat).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaPhieuXuatKho).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayXuatKho).HasColumnType("datetime");
            entity.Property(e => e.NoiNhanHang).HasMaxLength(500);
            entity.Property(e => e.SoXe).HasMaxLength(50);
            entity.Property(e => e.TenNguoiNhanHang).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(150);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("MoiTao");
            entity.Property(e => e.TkidTao).HasColumnName("TKIdTao");
        });

        modelBuilder.Entity<CuttingPhieuXuatKhoBtpChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietId);

            entity.ToTable("CUTTING_PhieuXuatKhoBTP_ChiTiet");

            entity.Property(e => e.BarCode).HasMaxLength(250);
            entity.Property(e => e.PhieuXuatKhoBtpid).HasColumnName("PhieuXuatKhoBTPId");
        });

        modelBuilder.Entity<Databasechangelog>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DATABASECHANGELOG");

            entity.Property(e => e.Author)
                .HasMaxLength(255)
                .HasColumnName("AUTHOR");
            entity.Property(e => e.Comments)
                .HasMaxLength(255)
                .HasColumnName("COMMENTS");
            entity.Property(e => e.Contexts)
                .HasMaxLength(255)
                .HasColumnName("CONTEXTS");
            entity.Property(e => e.Dateexecuted)
                .HasPrecision(3)
                .HasColumnName("DATEEXECUTED");
            entity.Property(e => e.DeploymentId)
                .HasMaxLength(10)
                .HasColumnName("DEPLOYMENT_ID");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Exectype)
                .HasMaxLength(10)
                .HasColumnName("EXECTYPE");
            entity.Property(e => e.Filename)
                .HasMaxLength(255)
                .HasColumnName("FILENAME");
            entity.Property(e => e.Id)
                .HasMaxLength(255)
                .HasColumnName("ID");
            entity.Property(e => e.Labels)
                .HasMaxLength(255)
                .HasColumnName("LABELS");
            entity.Property(e => e.Liquibase)
                .HasMaxLength(20)
                .HasColumnName("LIQUIBASE");
            entity.Property(e => e.Md5sum)
                .HasMaxLength(35)
                .HasColumnName("MD5SUM");
            entity.Property(e => e.Orderexecuted).HasColumnName("ORDEREXECUTED");
            entity.Property(e => e.Tag)
                .HasMaxLength(255)
                .HasColumnName("TAG");
        });

        modelBuilder.Entity<Databasechangeloglock>(entity =>
        {
            entity.ToTable("DATABASECHANGELOGLOCK");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Locked).HasColumnName("LOCKED");
            entity.Property(e => e.Lockedby)
                .HasMaxLength(255)
                .HasColumnName("LOCKEDBY");
            entity.Property(e => e.Lockgranted)
                .HasPrecision(3)
                .HasColumnName("LOCKGRANTED");
        });

        modelBuilder.Entity<FgBaoCaoNxtHangNgay>(entity =>
        {
            entity.ToTable("FG_BaoCaoNXT_HangNgay");

            entity.Property(e => e.Ctpoid).HasColumnName("CTPOId");
            entity.Property(e => e.Gach).HasMaxLength(250);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(250)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.NhapTk).HasColumnName("NhapTK");
            entity.Property(e => e.Pono)
                .HasMaxLength(250)
                .HasColumnName("PONo");
            entity.Property(e => e.Pono1)
                .HasMaxLength(250)
                .HasColumnName("PONo1");
            entity.Property(e => e.Size).HasMaxLength(250);
            entity.Property(e => e.Td).HasColumnName("TD");
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenHangHoa).HasMaxLength(250);
            entity.Property(e => e.TenNgan).HasMaxLength(250);
            entity.Property(e => e.XuatTk).HasColumnName("XuatTK");
        });

        modelBuilder.Entity<FgDoKim>(entity =>
        {
            entity.HasKey(e => e.Dkid);

            entity.ToTable("FG_DoKim");

            entity.HasIndex(e => new { e.LanDo, e.LoaiDoKim, e.Bcid }, "IX_FG_DoKim").IsUnique();

            entity.Property(e => e.Dkid).HasColumnName("DKId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.KetQua).HasMaxLength(50);
            entity.Property(e => e.LoaiDoKim).HasMaxLength(50);
            entity.Property(e => e.MaMau).HasMaxLength(150);
            entity.Property(e => e.Mcid).HasColumnName("MCId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.ScanTime).HasColumnType("datetime");
            entity.Property(e => e.TenMay).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Bc).WithMany(p => p.FgDoKims)
                .HasForeignKey(d => d.Bcid)
                .HasConstraintName("FK_FG_DoKim_OMM_PackingList_ChiTiet_BarCode");

            entity.HasOne(d => d.Mc).WithMany(p => p.FgDoKims)
                .HasForeignKey(d => d.Mcid)
                .HasConstraintName("FK_FG_DoKim_Lib_MayDoKim");
        });

        modelBuilder.Entity<FgDoKim2020>(entity =>
        {
            entity.HasKey(e => e.Dkid);

            entity.ToTable("FG_DoKim_2020");

            entity.Property(e => e.Dkid)
                .ValueGeneratedNever()
                .HasColumnName("DKId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.KetQua).HasMaxLength(50);
            entity.Property(e => e.LoaiDoKim).HasMaxLength(50);
            entity.Property(e => e.MaMau).HasMaxLength(150);
            entity.Property(e => e.Mcid).HasColumnName("MCId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.ScanTime).HasColumnType("datetime");
            entity.Property(e => e.TenMay).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<FgDoKim2021>(entity =>
        {
            entity.HasKey(e => e.Dkid);

            entity.ToTable("FG_DoKim_2021");

            entity.Property(e => e.Dkid)
                .ValueGeneratedNever()
                .HasColumnName("DKId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.KetQua).HasMaxLength(50);
            entity.Property(e => e.LoaiDoKim).HasMaxLength(50);
            entity.Property(e => e.MaMau).HasMaxLength(150);
            entity.Property(e => e.Mcid).HasColumnName("MCId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.ScanTime).HasColumnType("datetime");
            entity.Property(e => e.TenMay).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<FgDoKim2022>(entity =>
        {
            entity.HasKey(e => e.Dkid);

            entity.ToTable("FG_DoKim_2022");

            entity.Property(e => e.Dkid)
                .ValueGeneratedNever()
                .HasColumnName("DKId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.KetQua).HasMaxLength(50);
            entity.Property(e => e.LoaiDoKim).HasMaxLength(50);
            entity.Property(e => e.MaMau).HasMaxLength(150);
            entity.Property(e => e.Mcid).HasColumnName("MCId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.ScanTime).HasColumnType("datetime");
            entity.Property(e => e.TenMay).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<FgKeHoachXuatHang>(entity =>
        {
            entity.ToTable("FG_KeHoachXuatHang");

            entity.Property(e => e.Cfa).HasColumnName("cfa");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Gach).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.NgayKiemFinal).HasColumnType("datetime");
            entity.Property(e => e.NgayXuatDuKien).HasColumnType("datetime");
            entity.Property(e => e.Pklid).HasColumnName("PKLId");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(500)
                .HasColumnName("PONo");
            entity.Property(e => e.TenCfa).HasColumnName("TenCFA");
            entity.Property(e => e.TenChuyen).HasMaxLength(500);
        });

        modelBuilder.Entity<FgNhapKhoTemSize>(entity =>
        {
            entity.HasKey(e => e.IdNhapKhoSbd);

            entity.ToTable("FG_NhapKhoTemSize");

            entity.Property(e => e.IdNhapKhoSbd).HasColumnName("idNhapKhoSBD");
            entity.Property(e => e.Barcode).HasMaxLength(250);
            entity.Property(e => e.ChuyenId).HasColumnName("ChuyenID");
            entity.Property(e => e.MaMau).HasMaxLength(150);
            entity.Property(e => e.NgayNhapKho).HasColumnType("datetime");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Sbdid).HasColumnName("SBDId");
            entity.Property(e => e.ScanTime).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<FgNhapXuatTon>(entity =>
        {
            entity.HasKey(e => e.Nxtid).HasName("PK_FG_NhapXuatTon_New");

            entity.ToTable("FG_NhapXuatTon");

            entity.Property(e => e.Nxtid).HasColumnName("NXTId");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.Ctnkid).HasColumnName("CTNKId");
            entity.Property(e => e.Ctxkid).HasColumnName("CTXKId");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Gach).HasMaxLength(500);
            entity.Property(e => e.KichThuocThung).HasMaxLength(250);
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.MaHangCum).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaMau).HasMaxLength(500);
            entity.Property(e => e.NgayKhoaPhieu).HasColumnType("datetime");
            entity.Property(e => e.NgayThangNx).HasColumnName("NgayThangNX");
            entity.Property(e => e.NguoiKhoaPhieu).HasMaxLength(250);
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.SoPhieuNx)
                .HasMaxLength(50)
                .HasColumnName("SoPhieuNX");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenViTri).HasMaxLength(500);
            entity.Property(e => e.TonCuoiKy).HasComputedColumnSql("(([TonDau]+[NhapTrongKy])-[XuatTrongKy])", false);
            entity.Property(e => e.Uccno)
                .HasMaxLength(250)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgNhapXuatTon2020>(entity =>
        {
            entity.HasKey(e => e.Nxtid);

            entity.ToTable("FG_NhapXuatTon_2020");

            entity.Property(e => e.Nxtid)
                .ValueGeneratedNever()
                .HasColumnName("NXTId");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.Ctnkid).HasColumnName("CTNKId");
            entity.Property(e => e.Ctxkid).HasColumnName("CTXKId");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Gach).HasMaxLength(500);
            entity.Property(e => e.KichThuocThung).HasMaxLength(250);
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.MaHangCum).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaMau).HasMaxLength(500);
            entity.Property(e => e.NgayKhoaPhieu).HasColumnType("datetime");
            entity.Property(e => e.NgayThangNx).HasColumnName("NgayThangNX");
            entity.Property(e => e.NguoiKhoaPhieu).HasMaxLength(250);
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.SoPhieuNx)
                .HasMaxLength(50)
                .HasColumnName("SoPhieuNX");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenViTri).HasMaxLength(500);
            entity.Property(e => e.TonCuoiKy).HasComputedColumnSql("(([TonDau]+[NhapTrongKy])-[XuatTrongKy])", false);
            entity.Property(e => e.Uccno)
                .HasMaxLength(250)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgNhapXuatTon2021>(entity =>
        {
            entity.HasKey(e => e.Nxtid);

            entity.ToTable("FG_NhapXuatTon_2021");

            entity.Property(e => e.Nxtid)
                .ValueGeneratedNever()
                .HasColumnName("NXTId");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.Ctnkid).HasColumnName("CTNKId");
            entity.Property(e => e.Ctxkid).HasColumnName("CTXKId");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Gach).HasMaxLength(500);
            entity.Property(e => e.KichThuocThung).HasMaxLength(250);
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.MaHangCum).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaMau).HasMaxLength(500);
            entity.Property(e => e.NgayKhoaPhieu).HasColumnType("datetime");
            entity.Property(e => e.NgayThangNx).HasColumnName("NgayThangNX");
            entity.Property(e => e.NguoiKhoaPhieu).HasMaxLength(250);
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.SoPhieuNx)
                .HasMaxLength(50)
                .HasColumnName("SoPhieuNX");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenViTri).HasMaxLength(500);
            entity.Property(e => e.TonCuoiKy).HasComputedColumnSql("(([TonDau]+[NhapTrongKy])-[XuatTrongKy])", false);
            entity.Property(e => e.Uccno)
                .HasMaxLength(250)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgNhapXuatTon2022>(entity =>
        {
            entity.HasKey(e => e.Nxtid);

            entity.ToTable("FG_NhapXuatTon_2022");

            entity.Property(e => e.Nxtid)
                .ValueGeneratedNever()
                .HasColumnName("NXTId");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.Ctnkid).HasColumnName("CTNKId");
            entity.Property(e => e.Ctxkid).HasColumnName("CTXKId");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Gach).HasMaxLength(500);
            entity.Property(e => e.KichThuocThung).HasMaxLength(250);
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.MaHangCum).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaMau).HasMaxLength(500);
            entity.Property(e => e.NgayKhoaPhieu).HasColumnType("datetime");
            entity.Property(e => e.NgayThangNx).HasColumnName("NgayThangNX");
            entity.Property(e => e.NguoiKhoaPhieu).HasMaxLength(250);
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.SoPhieuNx)
                .HasMaxLength(50)
                .HasColumnName("SoPhieuNX");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenViTri).HasMaxLength(500);
            entity.Property(e => e.TonCuoiKy).HasComputedColumnSql("(([TonDau]+[NhapTrongKy])-[XuatTrongKy])", false);
            entity.Property(e => e.Uccno)
                .HasMaxLength(250)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgNhapXuatTonBaoCaoNhapXuatTonHangNgayTable>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("FG_NhapXuatTon_BaoCaoNhapXuatTon_HangNgay_Table");

            entity.Property(e => e.Ctpoid).HasColumnName("CTPOId");
            entity.Property(e => e.Gach).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(50);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(250)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaMau).HasMaxLength(50);
            entity.Property(e => e.NgayThang).HasColumnType("datetime");
            entity.Property(e => e.NhapTk).HasColumnName("NhapTK");
            entity.Property(e => e.Pono)
                .HasMaxLength(250)
                .HasColumnName("PONo");
            entity.Property(e => e.Pono1)
                .HasMaxLength(250)
                .HasColumnName("PONo1");
            entity.Property(e => e.Size).HasMaxLength(50);
            entity.Property(e => e.Td).HasColumnName("TD");
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenHangHoa).HasMaxLength(500);
            entity.Property(e => e.TenNgan).HasMaxLength(250);
            entity.Property(e => e.XuatTk).HasColumnName("XuatTK");
        });

        modelBuilder.Entity<FgNhapXuatTonCurr>(entity =>
        {
            entity.HasKey(e => e.Nxtid).HasName("PK_FG_NhapXuatTon");

            entity.ToTable("FG_NhapXuatTon_curr");

            entity.Property(e => e.Nxtid).HasColumnName("NXTId");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.Ctnkid).HasColumnName("CTNKId");
            entity.Property(e => e.Ctxkid).HasColumnName("CTXKId");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Gach).HasMaxLength(500);
            entity.Property(e => e.KichThuocThung).HasMaxLength(250);
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.MaHangCum).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaMau).HasMaxLength(500);
            entity.Property(e => e.NgayKhoaPhieu).HasColumnType("datetime");
            entity.Property(e => e.NgayThangNx).HasColumnName("NgayThangNX");
            entity.Property(e => e.NguoiKhoaPhieu).HasMaxLength(250);
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.SoPhieuNx)
                .HasMaxLength(50)
                .HasColumnName("SoPhieuNX");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenViTri).HasMaxLength(500);
            entity.Property(e => e.TonCuoiKy).HasComputedColumnSql("(([TonDau]+[NhapTrongKy])-[XuatTrongKy])", false);
            entity.Property(e => e.Uccno)
                .HasMaxLength(250)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgNhapXuatTonOld>(entity =>
        {
            entity.HasKey(e => e.Nxtid);

            entity.ToTable("FG_NhapXuatTon_Old");

            entity.Property(e => e.Nxtid).HasColumnName("NXTId");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.Ctnkid).HasColumnName("CTNKId");
            entity.Property(e => e.Ctxkid).HasColumnName("CTXKId");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Gach).HasMaxLength(500);
            entity.Property(e => e.KichThuocThung).HasMaxLength(250);
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.MaHangCum).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaMau).HasMaxLength(500);
            entity.Property(e => e.NgayChuyenDuLieu).HasColumnType("datetime");
            entity.Property(e => e.NgayKhoaPhieu).HasColumnType("datetime");
            entity.Property(e => e.NgayThangNx).HasColumnName("NgayThangNX");
            entity.Property(e => e.NguoiChuyenDuLieu).HasMaxLength(250);
            entity.Property(e => e.NguoiKhoaPhieu).HasMaxLength(250);
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.SoPhieuNx)
                .HasMaxLength(50)
                .HasColumnName("SoPhieuNX");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenViTri).HasMaxLength(500);
            entity.Property(e => e.TonCuoiKy).HasComputedColumnSql("(([TonDau]+[NhapTrongKy])-[XuatTrongKy])", false);
            entity.Property(e => e.Uccno)
                .HasMaxLength(250)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgNhapXuatTonView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("FG_NhapXuatTon_View");

            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.Ctnkid).HasColumnName("CTNKId");
            entity.Property(e => e.Ctxkid).HasColumnName("CTXKId");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Gach).HasMaxLength(500);
            entity.Property(e => e.KichThuocThung).HasMaxLength(250);
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.MaHangCum).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaMau).HasMaxLength(500);
            entity.Property(e => e.NgayKhoaPhieu).HasColumnType("datetime");
            entity.Property(e => e.NgayThangNx).HasColumnName("NgayThangNX");
            entity.Property(e => e.NguoiKhoaPhieu).HasMaxLength(250);
            entity.Property(e => e.Nxtid).HasColumnName("NXTId");
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.SoPhieuNx)
                .HasMaxLength(50)
                .HasColumnName("SoPhieuNX");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenViTri).HasMaxLength(500);
            entity.Property(e => e.Uccno)
                .HasMaxLength(250)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgPhieuNhapKho>(entity =>
        {
            entity.HasKey(e => e.Nkid);

            entity.ToTable("FG_PhieuNhapKho");

            entity.HasIndex(e => e.SoPhieu, "IX_FG_PhieuNhapKho").IsUnique();

            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.NgayNhapKho).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
            entity.Property(e => e.SoPhieuKeToan).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TinhTrang).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.KidNavigation).WithMany(p => p.FgPhieuNhapKhos)
                .HasForeignKey(d => d.Kid)
                .HasConstraintName("FK_FG_PhieuNhapKho_Lib_DanhSachKho");
        });

        modelBuilder.Entity<FgPhieuNhapKhoChiTiet>(entity =>
        {
            entity.HasKey(e => e.Ctnkid).HasName("PK_FG_PhieuNhapKho_ChiTiet_New");

            entity.ToTable("FG_PhieuNhapKho_ChiTiet");

            entity.Property(e => e.Ctnkid).HasColumnName("CTNKId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.Nk).WithMany(p => p.FgPhieuNhapKhoChiTiets)
                .HasForeignKey(d => d.Nkid)
                .HasConstraintName("FK_FG_PhieuNhapKho_ChiTiet_New_FG_PhieuNhapKho");
        });

        modelBuilder.Entity<FgPhieuNhapKhoChiTiet2020>(entity =>
        {
            entity.HasKey(e => e.Ctnkid);

            entity.ToTable("FG_PhieuNhapKho_ChiTiet_2020");

            entity.Property(e => e.Ctnkid)
                .ValueGeneratedNever()
                .HasColumnName("CTNKId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgPhieuNhapKhoChiTiet2021>(entity =>
        {
            entity.HasKey(e => e.Ctnkid);

            entity.ToTable("FG_PhieuNhapKho_ChiTiet_2021");

            entity.Property(e => e.Ctnkid)
                .ValueGeneratedNever()
                .HasColumnName("CTNKId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgPhieuNhapKhoChiTiet2022>(entity =>
        {
            entity.HasKey(e => e.Ctnkid);

            entity.ToTable("FG_PhieuNhapKho_ChiTiet_2022");

            entity.Property(e => e.Ctnkid)
                .ValueGeneratedNever()
                .HasColumnName("CTNKId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgPhieuNhapKhoChiTietCurr>(entity =>
        {
            entity.HasKey(e => e.Ctnkid).HasName("PK_FG_PhieuNhapKho_ChiTiet");

            entity.ToTable("FG_PhieuNhapKho_ChiTiet_curr");

            entity.Property(e => e.Ctnkid).HasColumnName("CTNKId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.Bc).WithMany(p => p.FgPhieuNhapKhoChiTietCurrs)
                .HasForeignKey(d => d.Bcid)
                .HasConstraintName("FK_FG_PhieuNhapKho_ChiTiet_OMM_PackingList_ChiTiet_BarCode");
        });

        modelBuilder.Entity<FgPhieuNhapKhoChiTietView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("FG_PhieuNhapKho_ChiTiet_View");

            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Ctnkid).HasColumnName("CTNKId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgPhieuXuatKho>(entity =>
        {
            entity.HasKey(e => e.Xkid);

            entity.ToTable("FG_PhieuXuatKho");

            entity.HasIndex(e => e.SoPhieuXuat, "IX_FG_PhieuXuatKho").IsUnique();

            entity.Property(e => e.Xkid).HasColumnName("XKId");
            entity.Property(e => e.Gwcan).HasColumnName("GWCan");
            entity.Property(e => e.HoTenNguoiNhanHang).HasMaxLength(500);
            entity.Property(e => e.IsLechSoKg)
                .HasDefaultValue(0)
                .HasColumnName("isLechSoKG");
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.KtgiamDoc)
                .HasMaxLength(50)
                .HasColumnName("KTGiamDoc");
            entity.Property(e => e.KtkeToan)
                .HasMaxLength(50)
                .HasColumnName("KTKeToan");
            entity.Property(e => e.KtthuKho)
                .HasMaxLength(50)
                .HasColumnName("KTThuKho");
            entity.Property(e => e.NgayQuetXuat).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NoiGiaoHang).HasMaxLength(500);
            entity.Property(e => e.Nwcan).HasColumnName("NWCan");
            entity.Property(e => e.Nwchuan).HasColumnName("NWChuan");
            entity.Property(e => e.Qa).HasColumnName("QA");
            entity.Property(e => e.Qaduyet).HasColumnName("QADuyet");
            entity.Property(e => e.SoPhieuKeToan).HasMaxLength(50);
            entity.Property(e => e.SoPhieuXuat).HasMaxLength(50);
            entity.Property(e => e.SoSeal).HasMaxLength(250);
            entity.Property(e => e.SoXe).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiQuet).HasMaxLength(150);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TinhTrang).HasMaxLength(50);
            entity.Property(e => e.TinhTrangQuetXuat)
                .HasMaxLength(50)
                .HasDefaultValue("moitao");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidQuet).HasColumnName("TKIdQuet");
        });

        modelBuilder.Entity<FgPhieuXuatKhoChiTiet>(entity =>
        {
            entity.HasKey(e => e.Ctid).HasName("PK_FG_PhieuXuatKho_ChiTiet_New");

            entity.ToTable("FG_PhieuXuatKho_ChiTiet");

            entity.Property(e => e.Ctid).HasColumnName("CTId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Ctxid).HasColumnName("CTXId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.Ctx).WithMany(p => p.FgPhieuXuatKhoChiTiets)
                .HasForeignKey(d => d.Ctxid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_FG_PhieuXuatKho_ChiTiet_New_FG_PhieuXuatKho_MaHang");
        });

        modelBuilder.Entity<FgPhieuXuatKhoChiTiet2020>(entity =>
        {
            entity.HasKey(e => e.Ctid);

            entity.ToTable("FG_PhieuXuatKho_ChiTiet_2020");

            entity.Property(e => e.Ctid)
                .ValueGeneratedNever()
                .HasColumnName("CTId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Ctxid).HasColumnName("CTXId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgPhieuXuatKhoChiTiet2021>(entity =>
        {
            entity.HasKey(e => e.Ctid);

            entity.ToTable("FG_PhieuXuatKho_ChiTiet_2021");

            entity.Property(e => e.Ctid)
                .ValueGeneratedNever()
                .HasColumnName("CTId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Ctxid).HasColumnName("CTXId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgPhieuXuatKhoChiTiet2022>(entity =>
        {
            entity.HasKey(e => e.Ctid);

            entity.ToTable("FG_PhieuXuatKho_ChiTiet_2022");

            entity.Property(e => e.Ctid)
                .ValueGeneratedNever()
                .HasColumnName("CTId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Ctxid).HasColumnName("CTXId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgPhieuXuatKhoChiTietCurr>(entity =>
        {
            entity.HasKey(e => e.Ctid).HasName("PK_FG_PhieuXuatKho_ChiTiet");

            entity.ToTable("FG_PhieuXuatKho_ChiTiet_curr");

            entity.Property(e => e.Ctid).HasColumnName("CTId");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Ctxid).HasColumnName("CTXId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.Ctx).WithMany(p => p.FgPhieuXuatKhoChiTietCurrs)
                .HasForeignKey(d => d.Ctxid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_FG_PhieuXuatKho_ChiTiet_FG_PhieuXuatKho_MaHang");
        });

        modelBuilder.Entity<FgPhieuXuatKhoChiTietTam>(entity =>
        {
            entity.HasKey(e => e.CtidTam);

            entity.ToTable("FG_PhieuXuatKho_ChiTiet_Tam");

            entity.Property(e => e.CtidTam).HasColumnName("CTIdTam");
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
            entity.Property(e => e.Xkid).HasColumnName("XKId");

            entity.HasOne(d => d.Xk).WithMany(p => p.FgPhieuXuatKhoChiTietTams)
                .HasForeignKey(d => d.Xkid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_FG_PhieuXuatKho_ChiTiet_Tam_FG_PhieuXuatKho");
        });

        modelBuilder.Entity<FgPhieuXuatKhoChiTietView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("FG_PhieuXuatKho_ChiTiet_View");

            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Ctid).HasColumnName("CTId");
            entity.Property(e => e.Ctxid).HasColumnName("CTXId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<FgPhieuXuatKhoLog>(entity =>
        {
            entity.ToTable("FG_PhieuXuatKho_Log");

            entity.Property(e => e.Barcode).HasMaxLength(150);
            entity.Property(e => e.SoPhieuXuat).HasMaxLength(50);
            entity.Property(e => e.ThoiGian).HasColumnType("datetime");
        });

        modelBuilder.Entity<FgPhieuXuatKhoMaHang>(entity =>
        {
            entity.HasKey(e => e.Ctxid);

            entity.ToTable("FG_PhieuXuatKho_MaHang");

            entity.Property(e => e.Ctxid).HasColumnName("CTXId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Inv)
                .HasMaxLength(150)
                .HasColumnName("INV");
            entity.Property(e => e.Khtid).HasColumnName("KHTId");
            entity.Property(e => e.MaHang).HasMaxLength(100);
            entity.Property(e => e.MaHangCum).HasMaxLength(100);
            entity.Property(e => e.MaHangPhu).HasMaxLength(150);
            entity.Property(e => e.MaHangXuat).HasMaxLength(150);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NoiDongHang).HasMaxLength(250);
            entity.Property(e => e.Pklid).HasColumnName("PKLId");
            entity.Property(e => e.Pono)
                .HasMaxLength(150)
                .HasColumnName("PONo");
            entity.Property(e => e.Smid).HasColumnName("SMId");
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Xhid).HasColumnName("XHId");
            entity.Property(e => e.Xkid).HasColumnName("XKId");

            entity.HasOne(d => d.Xk).WithMany(p => p.FgPhieuXuatKhoMaHangs)
                .HasForeignKey(d => d.Xkid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_FG_PhieuXuatKho_MaHang_FG_PhieuXuatKho");
        });

        modelBuilder.Entity<FgPhieuXuatKhoPallet>(entity =>
        {
            entity.HasKey(e => e.Pid);

            entity.ToTable("FG_PhieuXuatKho_Pallet");

            entity.Property(e => e.Pid).HasColumnName("PID");
            entity.Property(e => e.MaRo).HasMaxLength(500);
            entity.Property(e => e.NgayQuet).HasColumnType("datetime");
            entity.Property(e => e.Pxkid).HasColumnName("PXKId");
            entity.Property(e => e.TenNguoiQuet).HasMaxLength(500);

            entity.HasOne(d => d.Pxk).WithMany(p => p.FgPhieuXuatKhoPallets)
                .HasForeignKey(d => d.Pxkid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_FG_PhieuXuatKho_Pallet_FG_PhieuXuatKho");

            entity.HasOne(d => d.Ro).WithMany(p => p.FgPhieuXuatKhoPallets)
                .HasForeignKey(d => d.RoId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_FG_PhieuXuatKho_Pallet_Lib_RO");
        });

        modelBuilder.Entity<FgQuanLyDoiXe>(entity =>
        {
            entity.ToTable("FG_QuanLyDoiXe");

            entity.Property(e => e.NgayRa).HasColumnType("datetime");
            entity.Property(e => e.NgayVao).HasColumnType("datetime");
            entity.Property(e => e.SoXe).HasMaxLength(500);
        });

        modelBuilder.Entity<FgwhPhanQuyenKho>(entity =>
        {
            entity.ToTable("FGWH_PhanQuyenKho");

            entity.HasIndex(e => new { e.KhoId, e.TkidPq }, "IX_FGWH_PhanQuyenKho").IsUnique();

            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidPq).HasColumnName("TKId_PQ");

            entity.HasOne(d => d.Kho).WithMany(p => p.FgwhPhanQuyenKhos)
                .HasForeignKey(d => d.KhoId)
                .HasConstraintName("FK_FGWH_PhanQuyenKho_Lib_DanhSachKho");
        });

        modelBuilder.Entity<HqChiThietPhieuHaiQuan>(entity =>
        {
            entity.HasKey(e => e.Cthqid);

            entity.ToTable("HQ_ChiThietPhieuHaiQuan");

            entity.Property(e => e.Cthqid).HasColumnName("CTHQId");
            entity.Property(e => e.DienGiai).HasMaxLength(250);
            entity.Property(e => e.DinhMucHq).HasColumnName("DinhMucHQ");
            entity.Property(e => e.DinhMucKh).HasColumnName("DinhMucKH");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Hqid).HasColumnName("HQId");
            entity.Property(e => e.Item).HasMaxLength(250);
            entity.Property(e => e.MaChungLoai).HasMaxLength(250);
            entity.Property(e => e.MaHq)
                .HasMaxLength(250)
                .HasColumnName("MaHQ");
            entity.Property(e => e.Nvid).HasColumnName("NVId");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(250)
                .HasColumnName("PONo");
            entity.Property(e => e.SltheoItem).HasColumnName("SLTheoItem");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<HqPhieuNhapHaiQuan>(entity =>
        {
            entity.HasKey(e => e.Hqid);

            entity.ToTable("HQ_PhieuNhapHaiQuan");

            entity.Property(e => e.Hqid).HasColumnName("HQId");
            entity.Property(e => e.ChungLoai).HasMaxLength(50);
            entity.Property(e => e.CumPo)
                .HasMaxLength(50)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.HopDong).HasMaxLength(250);
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.MaHang).HasMaxLength(50);
            entity.Property(e => e.MaPhieuHq)
                .HasMaxLength(250)
                .HasColumnName("MaPhieuHQ");
            entity.Property(e => e.NgayGiaoHang).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Nvid).HasColumnName("NVId");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TrangThai).HasMaxLength(50);
        });

        modelBuilder.Entity<HqSizeBreakDown>(entity =>
        {
            entity.HasKey(e => e.Hqsid);

            entity.ToTable("HQ_SizeBreakDown");

            entity.Property(e => e.Hqsid).HasColumnName("HQSId");
            entity.Property(e => e.Hqid).HasColumnName("HQId");
            entity.Property(e => e.Nvid).HasColumnName("NVId");
            entity.Property(e => e.Size).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<JhiAuthority>(entity =>
        {
            entity.HasKey(e => e.Name).HasName("PK_JHI_AUTHORITY");

            entity.ToTable("jhi_authority");

            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<JhiPersistentAuditEvent>(entity =>
        {
            entity.HasKey(e => e.EventId).HasName("PK_JHI_PERSISTENT_AUDIT_EVENT");

            entity.ToTable("jhi_persistent_audit_event");

            entity.HasIndex(e => new { e.Principal, e.EventDate }, "idx_persistent_audit_event");

            entity.Property(e => e.EventId)
                .ValueGeneratedNever()
                .HasColumnName("event_id");
            entity.Property(e => e.EventDate)
                .HasColumnType("datetime")
                .HasColumnName("event_date");
            entity.Property(e => e.EventType)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("event_type");
            entity.Property(e => e.Principal)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("principal");
        });

        modelBuilder.Entity<JhiPersistentAuditEvtDatum>(entity =>
        {
            entity.HasKey(e => new { e.EventId, e.Name }).HasName("PK__jhi_pers__945EE5D6B53FEDED");

            entity.ToTable("jhi_persistent_audit_evt_data");

            entity.HasIndex(e => e.EventId, "idx_persistent_audit_evt_data");

            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Value)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("value");

            entity.HasOne(d => d.Event).WithMany(p => p.JhiPersistentAuditEvtData)
                .HasForeignKey(d => d.EventId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_evt_pers_audit_evt_data");
        });

        modelBuilder.Entity<JhiUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_JHI_USER");

            entity.ToTable("jhi_user");

            entity.HasIndex(e => e.Email, "ux_user_email").IsUnique();

            entity.HasIndex(e => e.Login, "ux_user_login").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Activated).HasColumnName("activated");
            entity.Property(e => e.ActivationKey)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("activation_key");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.Email)
                .HasMaxLength(191)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("first_name");
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("image_url");
            entity.Property(e => e.LangKey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("lang_key");
            entity.Property(e => e.LastModifiedBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("last_modified_by");
            entity.Property(e => e.LastModifiedDate)
                .HasColumnType("datetime")
                .HasColumnName("last_modified_date");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("last_name");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("login");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("password_hash");
            entity.Property(e => e.ResetDate)
                .HasColumnType("datetime")
                .HasColumnName("reset_date");
            entity.Property(e => e.ResetKey)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("reset_key");

            entity.HasMany(d => d.AuthorityNames).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "JhiUserAuthority",
                    r => r.HasOne<JhiAuthority>().WithMany()
                        .HasForeignKey("AuthorityName")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_authority_name"),
                    l => l.HasOne<JhiUser>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_user_id"),
                    j =>
                    {
                        j.HasKey("UserId", "AuthorityName").HasName("PK__jhi_user__2874BC696035A4D0");
                        j.ToTable("jhi_user_authority");
                        j.IndexerProperty<long>("UserId").HasColumnName("user_id");
                        j.IndexerProperty<string>("AuthorityName")
                            .HasMaxLength(50)
                            .IsUnicode(false)
                            .HasColumnName("authority_name");
                    });
        });

        modelBuilder.Entity<KiemTraNhapKhoLog>(entity =>
        {
            entity.ToTable("Kiem_Tra_Nhap_Kho_Log");

            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.ChuyenId).HasColumnName("chuyen_id");
            entity.Property(e => e.Cumpo)
                .HasMaxLength(250)
                .HasColumnName("cumpo");
            entity.Property(e => e.Dhid).HasColumnName("DHid");
            entity.Property(e => e.MayRaLuyKeTemSize).HasColumnName("MayRaLuyKe_TemSize");
            entity.Property(e => e.NgayQuet).HasColumnType("datetime");
            entity.Property(e => e.SoLuongMayRaPos).HasColumnName("SoLuongMayRa_POS");
        });

        modelBuilder.Entity<LcdTrucQuanCatTienDoCat>(entity =>
        {
            entity.ToTable("LCD_TrucQuanCat_TienDoCat");

            entity.HasIndex(e => new { e.Dhid, e.NhomPo }, "IX_LCD_TrucQuanCat_TienDoCat");

            entity.Property(e => e.BtpchuaGiaoChuyen)
                .HasComputedColumnSql("(isnull([BTPDongBo],(0))-isnull([BTPGiaoChuyen],(0)))", false)
                .HasColumnName("BTPChuaGiaoChuyen");
            entity.Property(e => e.BtpdongBo).HasColumnName("BTPDongBo");
            entity.Property(e => e.BtpgiaoChuyen).HasColumnName("BTPGiaoChuyen");
            entity.Property(e => e.ChuaCat).HasComputedColumnSql("(isnull([Cat],(0))-[SoLuong])", false);
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.IsViewLcd).HasColumnName("isViewLCD");
            entity.Property(e => e.IsVisible)
                .HasDefaultValue(false)
                .HasColumnName("isVisible");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.Ngay).HasColumnType("datetime");
            entity.Property(e => e.NgayHoanThanh).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhomPo).HasMaxLength(250);
            entity.Property(e => e.PhanTramBtpdongBo)
                .HasComputedColumnSql("(round(([BTPDongBo]*(100))/[SoLuong],(0)))", false)
                .HasColumnName("PhanTramBTPDongBo");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<LibBangMaMau>(entity =>
        {
            entity.HasKey(e => e.MauId);

            entity.ToTable("Lib_BangMaMau");

            entity.Property(e => e.IdNhomMaMau).HasColumnName("idNhomMaMau");
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.TenMau).HasMaxLength(250);
        });

        modelBuilder.Entity<LibCacBuocTienDoSx>(entity =>
        {
            entity.HasKey(e => e.Bcbid);

            entity.ToTable("Lib_CacBuocTienDoSX");

            entity.Property(e => e.Bcbid).HasColumnName("BCBId");
            entity.Property(e => e.Email).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenBoPhan).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenTienDo).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibCacBuocTienDoSxChiTiet>(entity =>
        {
            entity.HasKey(e => e.Ctbid);

            entity.ToTable("Lib_CacBuocTienDoSX_ChiTiet");

            entity.Property(e => e.Ctbid).HasColumnName("CTBId");
            entity.Property(e => e.Bcbid).HasColumnName("BCBId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenChiTiet).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Bcb).WithMany(p => p.LibCacBuocTienDoSxChiTiets)
                .HasForeignKey(d => d.Bcbid)
                .HasConstraintName("FK_Lib_CacBuocTienDoSX_ChiTiet_Lib_CacBuocTienDoSX");
        });

        modelBuilder.Entity<LibCareNpl>(entity =>
        {
            entity.HasKey(e => e.CareId);

            entity.ToTable("Lib_CareNPL");

            entity.Property(e => e.KhidLocal).HasColumnName("KHId_Local");
            entity.Property(e => e.NhaMay).HasMaxLength(500);
            entity.Property(e => e.TenCare).HasMaxLength(250);
        });

        modelBuilder.Entity<LibCauTrucDiemLoi>(entity =>
        {
            entity.HasKey(e => e.Did);

            entity.ToTable("Lib_CauTrucDiemLoi");

            entity.Property(e => e.Did).HasColumnName("DId");
            entity.Property(e => e.DienGiai).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibChucVu>(entity =>
        {
            entity.HasKey(e => e.Cvid);

            entity.ToTable("Lib_ChucVu");

            entity.HasIndex(e => e.MaChucVu, "IX_Lib_ChucVu").IsUnique();

            entity.Property(e => e.Cvid).HasColumnName("CVId");
            entity.Property(e => e.MaChucVu).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenChucVu).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibChungLoaiMay>(entity =>
        {
            entity.HasKey(e => e.MaLoaiMay);

            entity.ToTable("Lib_ChungLoaiMay");

            entity.Property(e => e.MaLoaiMay).HasMaxLength(50);
            entity.Property(e => e.TenLoai).HasMaxLength(500);
        });

        modelBuilder.Entity<LibChungLoaiTp>(entity =>
        {
            entity.HasKey(e => e.Clid);

            entity.ToTable("Lib_ChungLoaiTP");

            entity.HasIndex(e => e.MaChungLoai, "IX_Lib_ChungLoaiTP").IsUnique();

            entity.Property(e => e.Clid).HasColumnName("CLId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.KhidLocal).HasColumnName("KHId_Local");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.MaNguyenLieu).HasMaxLength(50);
            entity.Property(e => e.Mvt)
                .HasMaxLength(500)
                .HasColumnName("MVT");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(500);
            entity.Property(e => e.TenChungLoaiTiengAnh).HasMaxLength(500);
            entity.Property(e => e.TenChungLoaiTiengViet).HasMaxLength(500);
            entity.Property(e => e.TenMvt)
                .HasMaxLength(500)
                .HasColumnName("TenMVT");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibChungLoaiTpChiTiet>(entity =>
        {
            entity.HasKey(e => e.Clctid);

            entity.ToTable("Lib_ChungLoaiTP_ChiTiet");

            entity.Property(e => e.Clctid).HasColumnName("CLCTId");
            entity.Property(e => e.ChildClid).HasColumnName("ChildCLId");
            entity.Property(e => e.Clid).HasColumnName("CLId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.KhidLocal).HasColumnName("KHId_Local");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(500);
            entity.Property(e => e.TenChungLoaiTiengAnh).HasMaxLength(500);
            entity.Property(e => e.TenChungLoaiTiengViet).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Cl).WithMany(p => p.LibChungLoaiTpChiTiets)
                .HasForeignKey(d => d.Clid)
                .HasConstraintName("FK_Lib_ChungLoaiTP_ChiTiet_Lib_ChungLoaiTP");
        });

        modelBuilder.Entity<LibChungLoaiVatTu>(entity =>
        {
            entity.HasKey(e => e.Clvtid);

            entity.ToTable("Lib_ChungLoaiVatTu");

            entity.HasIndex(e => e.MaChungLoai, "IX_Lib_ChungLoaiVatTu").IsUnique();

            entity.Property(e => e.Clvtid).HasColumnName("CLVTId");
            entity.Property(e => e.IsHoanThanh).HasColumnName("isHoanThanh");
            entity.Property(e => e.KhidLocal).HasColumnName("KHId_Local");
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(50)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.MaChungLoai).HasMaxLength(250);
            entity.Property(e => e.MaHoaKeToan).HasMaxLength(50);
            entity.Property(e => e.Mvt)
                .HasMaxLength(500)
                .HasColumnName("MVT");
            entity.Property(e => e.Mvt2)
                .HasMaxLength(500)
                .HasColumnName("MVT2");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(500);
            entity.Property(e => e.NhomChungLoai).HasMaxLength(500);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibCongDoanQuiTrinhCongNghe>(entity =>
        {
            entity.HasKey(e => e.MaCd);

            entity.ToTable("Lib_CongDoanQuiTrinhCongNghe");

            entity.Property(e => e.MaCd)
                .HasMaxLength(50)
                .HasColumnName("MaCD");
            entity.Property(e => e.MaNhomCd)
                .HasMaxLength(50)
                .HasColumnName("MaNhomCD");
            entity.Property(e => e.TenCongDoan).HasMaxLength(500);
        });

        modelBuilder.Entity<LibCongViecBoPhan>(entity =>
        {
            entity.HasKey(e => e.Covid);

            entity.ToTable("lib_CongViec_BoPhan");

            entity.Property(e => e.Covid).HasColumnName("COVId");
            entity.Property(e => e.MaCongViec).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenBoPhan).HasMaxLength(250);
            entity.Property(e => e.TenCongViec).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibContentNpl>(entity =>
        {
            entity.HasKey(e => e.ContentId);

            entity.ToTable("Lib_ContentNPL");

            entity.Property(e => e.KhidLocal).HasColumnName("KHId_Local");
            entity.Property(e => e.MaContent).HasMaxLength(250);
            entity.Property(e => e.NhaMay).HasMaxLength(500);
        });

        modelBuilder.Entity<LibCumChiTiet>(entity =>
        {
            entity.HasKey(e => e.Cctid);

            entity.ToTable("Lib_CumChiTiet");

            entity.Property(e => e.Cctid).HasColumnName("CCTId");
            entity.Property(e => e.MaCumChiTiet).HasMaxLength(250);
            entity.Property(e => e.TenCumChiTiet).HasMaxLength(250);
        });

        modelBuilder.Entity<LibCumChuyen>(entity =>
        {
            entity.HasKey(e => e.CumId);

            entity.ToTable("Lib_CumChuyen");

            entity.HasIndex(e => e.MaCum, "IX_Lib_CumChuyen").IsUnique();

            entity.Property(e => e.MaCum).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Pxid).HasColumnName("PXId");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenCum).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Px).WithMany(p => p.LibCumChuyens)
                .HasForeignKey(d => d.Pxid)
                .HasConstraintName("FK_Lib_CumChuyen_Lib_PhanXuong");
        });

        modelBuilder.Entity<LibDanhMucKhoKhaiHq>(entity =>
        {
            entity.ToTable("Lib_DanhMucKho_KhaiHQ");

            entity.Property(e => e.KhoCmMax).HasColumnName("Kho_Cm_Max");
            entity.Property(e => e.KhoCmMin).HasColumnName("Kho_Cm_Min");
            entity.Property(e => e.KhoIncMax).HasColumnName("Kho_Inc_Max");
            entity.Property(e => e.KhoIncMin).HasColumnName("Kho_Inc_Min");
            entity.Property(e => e.KiHieu).HasMaxLength(50);
            entity.Property(e => e.TenKho).HasMaxLength(50);
        });

        modelBuilder.Entity<LibDanhMucKhoKhuVuc>(entity =>
        {
            entity.ToTable("Lib_DanhMucKho_KhuVuc");

            entity.Property(e => e.Color).HasMaxLength(500);
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.TenKhuVuc).HasMaxLength(500);

            entity.HasOne(d => d.KidNavigation).WithMany(p => p.LibDanhMucKhoKhuVucs)
                .HasForeignKey(d => d.Kid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Lib_DanhMucKho_KhuVuc_Lib_DanhSachKho");
        });

        modelBuilder.Entity<LibDanhMucKhoNhaMay>(entity =>
        {
            entity.ToTable("Lib_DanhMucKhoNhaMay");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.IdHinhThucNx).HasColumnName("IdHinhThucNX");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isActive");
            entity.Property(e => e.MaKho).HasMaxLength(50);
            entity.Property(e => e.MaKhoCha).HasMaxLength(50);
            entity.Property(e => e.TenKho).HasMaxLength(50);
        });

        modelBuilder.Entity<LibDanhSachCongCu>(entity =>
        {
            entity.HasKey(e => e.CongCuId);

            entity.ToTable("Lib_DanhSachCongCu");

            entity.Property(e => e.MaCongCu).HasMaxLength(250);
            entity.Property(e => e.TenCongCu).HasMaxLength(250);
        });

        modelBuilder.Entity<LibDanhSachKho>(entity =>
        {
            entity.HasKey(e => e.Kid);

            entity.ToTable("Lib_DanhSachKho");

            entity.HasIndex(e => e.MaKho, "IX_Lib_DanhSachKho").IsUnique();

            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.LoaiKho).HasMaxLength(50);
            entity.Property(e => e.MaKho).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenKho).HasMaxLength(200);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenThuKho).HasMaxLength(200);
        });

        modelBuilder.Entity<LibDanhsachchungloaiBangmaucat>(entity =>
        {
            entity.ToTable("LIB_DANHSACHCHUNGLOAI_BANGMAUCAT");

            entity.Property(e => e.Clvtid).HasColumnName("CLVTId");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
        });

        modelBuilder.Entity<LibDanhsachchungloaiBangmaudonggoi>(entity =>
        {
            entity.ToTable("LIB_DANHSACHCHUNGLOAI_BANGMAUDONGGOI");

            entity.Property(e => e.Clvtid).HasColumnName("CLVTId");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
        });

        modelBuilder.Entity<LibDanhsachchungloaiBangmaumay>(entity =>
        {
            entity.ToTable("LIB_DANHSACHCHUNGLOAI_BANGMAUMAY");

            entity.Property(e => e.Clvtid).HasColumnName("CLVTId");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
        });

        modelBuilder.Entity<LibDanhsachchungloaiBangmaumayNhan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_DANHSACHCHUNGLOAI_BANGMAUMAY_NHAN");

            entity.ToTable("LIB_DANHSACHCHUNGLOAI_BANGMAUMAY_NHAN");

            entity.Property(e => e.Clvtid).HasColumnName("CLVTId");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
        });

        modelBuilder.Entity<LibDanhsachchungloaiBangmaunhanid>(entity =>
        {
            entity.ToTable("LIB_DANHSACHCHUNGLOAI_BANGMAUNHANID");

            entity.Property(e => e.Clvtid).HasColumnName("CLVTId");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
        });

        modelBuilder.Entity<LibDanhsachchungloaiBangmaunhanthanhphan>(entity =>
        {
            entity.ToTable("LIB_DANHSACHCHUNGLOAI_BANGMAUNHANTHANHPHAN");

            entity.Property(e => e.Clvtid).HasColumnName("CLVTId");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
        });

        modelBuilder.Entity<LibDanhsachchungloaiBangmauupc>(entity =>
        {
            entity.ToTable("LIB_DANHSACHCHUNGLOAI_BANGMAUUPC");

            entity.Property(e => e.Clvtid).HasColumnName("CLVTId");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
        });

        modelBuilder.Entity<LibDocumentsHopDongNhap>(entity =>
        {
            entity.HasKey(e => e.Tlid).HasName("PK_Lib_TaiLieu_HopDongNhap");

            entity.ToTable("Lib_Documents_HopDongNhap");

            entity.Property(e => e.Tlid).HasColumnName("TLId");
            entity.Property(e => e.Hdnid).HasColumnName("HDNId");
            entity.Property(e => e.LoaiFile).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);

            entity.HasOne(d => d.Hdn).WithMany(p => p.LibDocumentsHopDongNhaps)
                .HasForeignKey(d => d.Hdnid)
                .HasConstraintName("FK_Lib_TaiLieu_HopDongNhap_Lib_HopDongNhap");
        });

        modelBuilder.Entity<LibDocumentsHopDongXuat>(entity =>
        {
            entity.HasKey(e => e.Tlid);

            entity.ToTable("Lib_Documents_HopDongXuat");

            entity.Property(e => e.Tlid).HasColumnName("TLId");
            entity.Property(e => e.Hdxid).HasColumnName("HDXId");
            entity.Property(e => e.LoaiFile).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);

            entity.HasOne(d => d.Hdx).WithMany(p => p.LibDocumentsHopDongXuats)
                .HasForeignKey(d => d.Hdxid)
                .HasConstraintName("FK_Lib_Documents_HopDongXuat_Lib_HopDongXuat");
        });

        modelBuilder.Entity<LibDonViGiaCong>(entity =>
        {
            entity.HasKey(e => e.Dvgcid);

            entity.ToTable("Lib_DonViGiaCong");

            entity.Property(e => e.Dvgcid).HasColumnName("DVGCId");
            entity.Property(e => e.DiaChiDvgc)
                .HasMaxLength(500)
                .HasColumnName("DiaChiDVGC");
            entity.Property(e => e.MaDvgc)
                .HasMaxLength(50)
                .HasColumnName("MaDVGC");
            entity.Property(e => e.TenDvgc)
                .HasMaxLength(500)
                .HasColumnName("TenDVGC");
            entity.Property(e => e.TenVietTat).HasMaxLength(500);
        });

        modelBuilder.Entity<LibDonViGiaCongHopDong>(entity =>
        {
            entity.HasKey(e => e.HopDongGcid);

            entity.ToTable("Lib_DonViGiaCong_HopDong");

            entity.Property(e => e.HopDongGcid).HasColumnName("HopDongGCId");
            entity.Property(e => e.Dvgcid).HasColumnName("DVGCId");
            entity.Property(e => e.NgayHetHan).HasColumnType("datetime");
            entity.Property(e => e.SoHopDongGiaCong).HasMaxLength(100);
        });

        modelBuilder.Entity<LibDonViTinhNpl>(entity =>
        {
            entity.HasKey(e => e.Dvtid);

            entity.ToTable("Lib_DonViTinhNPL");

            entity.HasIndex(e => e.TenDvt, "IX_Lib_DonViTinhNPL").IsUnique();

            entity.Property(e => e.Dvtid).HasColumnName("DVTId");
            entity.Property(e => e.IsCheckKt).HasColumnName("IsCheckKT");
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenDvt)
                .HasMaxLength(50)
                .HasColumnName("TenDVT");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibDonViTinhNplQuyDoi>(entity =>
        {
            entity.ToTable("Lib_DonViTinhNPL_QuyDoi");

            entity.Property(e => e.TenDvchuyenDoi)
                .HasMaxLength(500)
                .HasColumnName("TenDVChuyenDoi");
            entity.Property(e => e.TenDvgoc)
                .HasMaxLength(500)
                .HasColumnName("TenDVGoc");
        });

        modelBuilder.Entity<LibDsloiKiemVai>(entity =>
        {
            entity.HasKey(e => e.Lid);

            entity.ToTable("Lib_DSLoi_KiemVai");

            entity.HasIndex(e => e.MaLoi, "IX_Lib_DSLoi_KiemVai").IsUnique();

            entity.Property(e => e.Lid).HasColumnName("LId");
            entity.Property(e => e.IsSoYard).HasColumnName("isSoYard");
            entity.Property(e => e.MaLoi).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Nid).HasColumnName("NId");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.NidNavigation).WithMany(p => p.LibDsloiKiemVais)
                .HasForeignKey(d => d.Nid)
                .HasConstraintName("FK_Lib_DSLoi_KiemVai_Lib_DSLoi_Nhom_KiemVai");
        });

        modelBuilder.Entity<LibDsloiNhomKiemVai>(entity =>
        {
            entity.HasKey(e => e.Nid);

            entity.ToTable("Lib_DSLoi_Nhom_KiemVai");

            entity.Property(e => e.Nid).HasColumnName("NId");
            entity.Property(e => e.MaNhom).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.TenNhom).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibDsloiPhuLieu>(entity =>
        {
            entity.ToTable("Lib_DSLoi_PhuLieu");

            entity.Property(e => e.MaLoi).HasMaxLength(50);
            entity.Property(e => e.TenLoi).HasMaxLength(500);
        });

        modelBuilder.Entity<LibDvtthanhPham>(entity =>
        {
            entity.HasKey(e => e.Dvttpid);

            entity.ToTable("Lib_DVTThanhPham");

            entity.HasIndex(e => e.Dvt, "IX_Lib_DVTThanhPham").IsUnique();

            entity.Property(e => e.Dvttpid).HasColumnName("DVTTPId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibFileAnhPhieuDieuTiet>(entity =>
        {
            entity.HasKey(e => e.Idanh);

            entity.ToTable("lib_FileAnhPhieuDieuTiet");

            entity.Property(e => e.Idanh).HasColumnName("IDAnh");
            entity.Property(e => e.KieuDuLieu).HasMaxLength(50);
            entity.Property(e => e.TenFile).HasMaxLength(250);
        });

        modelBuilder.Entity<LibFormTacNghiepChiaTo>(entity =>
        {
            entity.ToTable("Lib_FormTacNghiepChiaTo");

            entity.Property(e => e.ChungLoai).HasMaxLength(50);
            entity.Property(e => e.Chuyen).HasMaxLength(50);
            entity.Property(e => e.GiaCongNgoai).HasMaxLength(500);
            entity.Property(e => e.Khtid).HasColumnName("KHTId");
            entity.Property(e => e.MaHang).HasMaxLength(50);
            entity.Property(e => e.Mau).HasMaxLength(500);
            entity.Property(e => e.NgayDuKienVaoChuyen).HasMaxLength(50);
            entity.Property(e => e.NgayXuatHangCuaTo).HasMaxLength(50);
            entity.Property(e => e.Po)
                .HasMaxLength(50)
                .HasColumnName("PO");
            entity.Property(e => e.Size1).HasMaxLength(50);
            entity.Property(e => e.Size10).HasMaxLength(50);
            entity.Property(e => e.Size11).HasMaxLength(50);
            entity.Property(e => e.Size12).HasMaxLength(50);
            entity.Property(e => e.Size13).HasMaxLength(50);
            entity.Property(e => e.Size14).HasMaxLength(50);
            entity.Property(e => e.Size15).HasMaxLength(50);
            entity.Property(e => e.Size16).HasMaxLength(50);
            entity.Property(e => e.Size17).HasMaxLength(50);
            entity.Property(e => e.Size2).HasMaxLength(50);
            entity.Property(e => e.Size3).HasMaxLength(50);
            entity.Property(e => e.Size4).HasMaxLength(50);
            entity.Property(e => e.Size5).HasMaxLength(50);
            entity.Property(e => e.Size6).HasMaxLength(50);
            entity.Property(e => e.Size7).HasMaxLength(50);
            entity.Property(e => e.Size8).HasMaxLength(50);
            entity.Property(e => e.Size9).HasMaxLength(50);
            entity.Property(e => e.Stt)
                .HasMaxLength(50)
                .HasColumnName("STT");
            entity.Property(e => e.TongCong).HasMaxLength(50);
        });

        modelBuilder.Entity<LibGiaCongNgoai>(entity =>
        {
            entity.HasKey(e => e.Gcnid);

            entity.ToTable("Lib_GiaCongNgoai");

            entity.Property(e => e.Gcnid).HasColumnName("GCNId");
            entity.Property(e => e.KhidLocal).HasColumnName("KHId_Local");
            entity.Property(e => e.MaGiaCong).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(500);
            entity.Property(e => e.TenGiaCong).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibGiaCongNgoaiChiTiet>(entity =>
        {
            entity.ToTable("Lib_GiaCongNgoai_ChiTiet");

            entity.Property(e => e.KhidLocal).HasColumnName("KHId_Local");
            entity.Property(e => e.MaGiaCong).HasMaxLength(50);
            entity.Property(e => e.NhaMay).HasMaxLength(500);
            entity.Property(e => e.TenGiaCong).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
        });

        modelBuilder.Entity<LibHopDong>(entity =>
        {
            entity.HasKey(e => e.Hdid);

            entity.ToTable("Lib_HopDong");

            entity.HasIndex(e => e.SoHopDong, "IX_Lib_HopDong").IsUnique();

            entity.Property(e => e.Hdid).HasColumnName("HDId");
            entity.Property(e => e.KhidLocal).HasColumnName("KHId_Local");
            entity.Property(e => e.LoaiHopDong).HasMaxLength(50);
            entity.Property(e => e.NgayBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(500);
            entity.Property(e => e.Scid).HasColumnName("SCId");
            entity.Property(e => e.SoHopDong).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibHopDongNhap>(entity =>
        {
            entity.HasKey(e => e.Hdnid);

            entity.ToTable("Lib_HopDongNhap");

            entity.Property(e => e.Hdnid).HasColumnName("HDNId");
            entity.Property(e => e.DvttienTe)
                .HasMaxLength(50)
                .HasColumnName("DVTTienTe");
            entity.Property(e => e.FileType).HasMaxLength(50);
            entity.Property(e => e.Nccid).HasColumnName("NCCId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoHopDong).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Ncc).WithMany(p => p.LibHopDongNhaps)
                .HasForeignKey(d => d.Nccid)
                .HasConstraintName("FK_Lib_HopDongNhap_Lib_NhaCungCap");
        });

        modelBuilder.Entity<LibHopDongXuat>(entity =>
        {
            entity.HasKey(e => e.Hdxid);

            entity.ToTable("Lib_HopDongXuat");

            entity.HasIndex(e => e.SoHopDong, "IX_Lib_HopDongXuat").IsUnique();

            entity.Property(e => e.Hdxid).HasColumnName("HDXId");
            entity.Property(e => e.Dvtsp)
                .HasMaxLength(50)
                .HasColumnName("DVTSP");
            entity.Property(e => e.DvttienTe)
                .HasMaxLength(50)
                .HasColumnName("DVTTienTe");
            entity.Property(e => e.FileType).HasMaxLength(50);
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.LoaiHd)
                .HasMaxLength(50)
                .HasColumnName("LoaiHD");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoHopDong).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Kh).WithMany(p => p.LibHopDongXuats)
                .HasForeignKey(d => d.Khid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Lib_HopDongXuat_Lib_KhachHang");
        });

        modelBuilder.Entity<LibKhachHang>(entity =>
        {
            entity.HasKey(e => e.Khid);

            entity.ToTable("Lib_KhachHang");

            entity.HasIndex(e => e.MaKhachHang, "IX_Lib_KhachHang").IsUnique();

            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.CauHinhMaHangPo)
                .HasMaxLength(50)
                .HasColumnName("CauHinhMaHangPO");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.HinhAnh).HasColumnType("image");
            entity.Property(e => e.KhidLocal).HasColumnName("KHId_Local");
            entity.Property(e => e.MaKeToan).HasMaxLength(50);
            entity.Property(e => e.MaKhachHang).HasMaxLength(50);
            entity.Property(e => e.Mst)
                .HasMaxLength(50)
                .HasColumnName("MST");
            entity.Property(e => e.Mvt)
                .HasMaxLength(500)
                .HasColumnName("MVT");
            entity.Property(e => e.MvtNl)
                .HasMaxLength(500)
                .HasColumnName("MVT_NL");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(500);
            entity.Property(e => e.SoDienThoai).HasMaxLength(50);
            entity.Property(e => e.SoFax).HasMaxLength(50);
            entity.Property(e => e.SoTaiKhoan).HasMaxLength(250);
            entity.Property(e => e.Sttkh).HasColumnName("STTKH");
            entity.Property(e => e.TenDayDu).HasMaxLength(1000);
            entity.Property(e => e.TenNgan).HasMaxLength(250);
            entity.Property(e => e.TenNganHang).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Website).HasMaxLength(200);
            entity.Property(e => e.ZipCode).HasMaxLength(50);
        });

        modelBuilder.Entity<LibLoaiTangDinhMuc>(entity =>
        {
            entity.HasKey(e => e.LoaiTangDinhMucId);

            entity.ToTable("Lib_LoaiTangDinhMuc");

            entity.Property(e => e.TenLoai).HasMaxLength(500);
        });

        modelBuilder.Entity<LibLoaiVatChuaTrongKho>(entity =>
        {
            entity.ToTable("Lib_LoaiVatChuaTrongKho");

            entity.Property(e => e.MaLoai).HasMaxLength(50);
            entity.Property(e => e.TenLoai).HasMaxLength(150);
        });

        modelBuilder.Entity<LibLoiBtp>(entity =>
        {
            entity.HasKey(e => e.IdLoi);

            entity.ToTable("Lib_LoiBTP");

            entity.Property(e => e.TenLoiEn)
                .HasMaxLength(500)
                .HasColumnName("TenLoiEN");
            entity.Property(e => e.TenLoiVn)
                .HasMaxLength(500)
                .HasColumnName("TenLoiVN");
        });

        modelBuilder.Entity<LibMaMau>(entity =>
        {
            entity.HasKey(e => e.MauId);

            entity.ToTable("Lib_MaMau");

            entity.Property(e => e.KhidLocal).HasColumnName("KHId_Local");
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.NhaMay).HasMaxLength(500);
        });

        modelBuilder.Entity<LibMauSbd>(entity =>
        {
            entity.HasKey(e => e.Mid);

            entity.ToTable("Lib_Mau_SBD");

            entity.HasIndex(e => e.TenMau, "IX_Lib_Mau_SBD").IsUnique();

            entity.Property(e => e.Mid).HasColumnName("MId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenMau).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibMayDoKim>(entity =>
        {
            entity.HasKey(e => e.Mcid);

            entity.ToTable("Lib_MayDoKim");

            entity.HasIndex(e => e.MaMay, "IX_Lib_MayDoKim").IsUnique();

            entity.Property(e => e.Mcid).HasColumnName("MCId");
            entity.Property(e => e.MaMay).HasMaxLength(50);
            entity.Property(e => e.Model).HasMaxLength(500);
            entity.Property(e => e.Nccid).HasColumnName("NCCId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenMay).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibMayDoKimNpl>(entity =>
        {
            entity.HasKey(e => e.Mcid).HasName("PK_WH_MayDoKim");

            entity.ToTable("lib_MayDoKimNPL");

            entity.Property(e => e.Mcid).HasColumnName("MCId");
            entity.Property(e => e.HinhAnh).HasMaxLength(500);
            entity.Property(e => e.MaMay).HasMaxLength(50);
            entity.Property(e => e.Model).HasMaxLength(500);
            entity.Property(e => e.Nccid).HasColumnName("NCCId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenMay).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibNgayNghi>(entity =>
        {
            entity.HasKey(e => e.NgayNghiId);

            entity.ToTable("Lib_NgayNghi");

            entity.Property(e => e.NgayNghiId).ValueGeneratedNever();
            entity.Property(e => e.IsChecked).HasColumnName("isChecked");
            entity.Property(e => e.NgayThang).HasColumnType("datetime");
        });

        modelBuilder.Entity<LibNgayNghiChiTiet>(entity =>
        {
            entity.HasKey(e => e.Ndid);

            entity.ToTable("Lib_NgayNghi_ChiTiet");

            entity.Property(e => e.Ndid).HasColumnName("NDId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayThang).HasColumnType("datetime");
            entity.Property(e => e.Nid).HasColumnName("NId");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.NidNavigation).WithMany(p => p.LibNgayNghiChiTiets)
                .HasForeignKey(d => d.Nid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Lib_NgayNghi_ChiTiet_Lib_NgayNghi_Master");
        });

        modelBuilder.Entity<LibNgayNghiMaster>(entity =>
        {
            entity.HasKey(e => e.Nid);

            entity.ToTable("Lib_NgayNghi_Master");

            entity.HasIndex(e => e.Nam, "IX_Lib_NgayNghi_Master").IsUnique();

            entity.Property(e => e.Nid).HasColumnName("NId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NoiDung).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibNgonNguNpl>(entity =>
        {
            entity.HasKey(e => e.NgonNguId);

            entity.ToTable("Lib_NgonNguNPL");

            entity.Property(e => e.Item).HasMaxLength(250);
            entity.Property(e => e.KhidLocal).HasColumnName("KHId_Local");
            entity.Property(e => e.Ngaytao).HasColumnType("datetime");
            entity.Property(e => e.NgonNgu).HasMaxLength(250);
            entity.Property(e => e.NgonNguTiengAnh).HasMaxLength(250);
            entity.Property(e => e.NhaMay).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibNguyenPhuLieu>(entity =>
        {
            entity.HasKey(e => e.Vtid);

            entity.ToTable("Lib_NguyenPhuLieu");

            entity.Property(e => e.Vtid).HasColumnName("VTId");
            entity.Property(e => e.Care).HasMaxLength(250);
            entity.Property(e => e.ContentNpl)
                .HasMaxLength(250)
                .HasColumnName("ContentNPL");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.DienGiai).HasMaxLength(2000);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.KhoVatTu).HasMaxLength(250);
            entity.Property(e => e.LoaiHinh).HasMaxLength(50);
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(250)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.MaChungLoai).HasMaxLength(150);
            entity.Property(e => e.MaHhkeToan)
                .HasMaxLength(250)
                .HasColumnName("MaHHKeToan");
            entity.Property(e => e.MaHq)
                .HasMaxLength(250)
                .HasColumnName("MaHQ");
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(250);
            entity.Property(e => e.MauSanPham).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgonNgu).HasMaxLength(250);
            entity.Property(e => e.NhaMay).HasMaxLength(250);
            entity.Property(e => e.QuyCach).HasMaxLength(500);
            entity.Property(e => e.Size).HasMaxLength(250);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.ThanhPhan).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.ViTriNpl)
                .HasMaxLength(250)
                .HasColumnName("ViTriNPL");
            entity.Property(e => e.Vtcid).HasColumnName("VTCId");
            entity.Property(e => e.VtidLocal).HasColumnName("VTId_Local");
        });

        modelBuilder.Entity<LibNguyenPhuLieuChiTiet>(entity =>
        {
            entity.HasKey(e => e.Nplctid);

            entity.ToTable("Lib_NguyenPhuLieu_ChiTiet");

            entity.Property(e => e.Nplctid).HasColumnName("NPLCTId");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Nplcha).HasColumnName("NPLCha");
            entity.Property(e => e.Nplcon).HasColumnName("NPLCon");
            entity.Property(e => e.TenNplcha)
                .HasMaxLength(250)
                .HasColumnName("TenNPLCha");
        });

        modelBuilder.Entity<LibNguyenPhuLieuChuan>(entity =>
        {
            entity.HasKey(e => e.Vtcid);

            entity.ToTable("Lib_NguyenPhuLieuChuan");

            entity.Property(e => e.Vtcid).HasColumnName("VTCId");
            entity.Property(e => e.DienGiai).HasMaxLength(2000);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.KhoVatTu).HasMaxLength(250);
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(250)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.MaChungLoai).HasMaxLength(150);
            entity.Property(e => e.MaHq)
                .HasMaxLength(250)
                .HasColumnName("MaHQ");
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(250);
            entity.Property(e => e.MauSanPham).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.QuyCach).HasMaxLength(500);
            entity.Property(e => e.Size).HasMaxLength(250);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.ThanhPhan).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.ViTriNpl)
                .HasMaxLength(250)
                .HasColumnName("ViTriNPL");
        });

        modelBuilder.Entity<LibNguyenPhuLieuGiaFob>(entity =>
        {
            entity.ToTable("Lib_NguyenPhuLieu_Gia_FOB");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Invoice).HasMaxLength(500);
            entity.Property(e => e.LoaiChungTu).HasMaxLength(50);
            entity.Property(e => e.NgayChungTu).HasColumnType("datetime");
            entity.Property(e => e.SoChungTu).HasMaxLength(500);
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<LibNguyenPhuLieuGiaFobLog>(entity =>
        {
            entity.ToTable("Lib_NguyenPhuLieu_Gia_FOB_Log");

            entity.Property(e => e.DiaChiMac).HasMaxLength(250);
            entity.Property(e => e.GhiChu).HasMaxLength(250);
            entity.Property(e => e.LoaiChungTu).HasMaxLength(50);
            entity.Property(e => e.NgayThayDoi).HasColumnType("datetime");
            entity.Property(e => e.NguoiThayDoi).HasMaxLength(250);
            entity.Property(e => e.SoChungTu).HasMaxLength(250);
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<LibNhaCungCap>(entity =>
        {
            entity.HasKey(e => e.Nccid);

            entity.ToTable("Lib_NhaCungCap");

            entity.HasIndex(e => e.MaNcc, "IX_Lib_NhaCungCap").IsUnique();

            entity.Property(e => e.Nccid).HasColumnName("NCCId");
            entity.Property(e => e.DiaChi).HasMaxLength(1000);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.HinhAnh).HasColumnType("image");
            entity.Property(e => e.MaNcc)
                .HasMaxLength(50)
                .HasColumnName("MaNCC");
            entity.Property(e => e.Mst)
                .HasMaxLength(50)
                .HasColumnName("MST");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoDienThoai).HasMaxLength(50);
            entity.Property(e => e.SoTaiKhoan).HasMaxLength(250);
            entity.Property(e => e.TenDayDu).HasMaxLength(1000);
            entity.Property(e => e.TenNgan).HasMaxLength(200);
            entity.Property(e => e.TenNganHang).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Website).HasMaxLength(200);
        });

        modelBuilder.Entity<LibNhanVien>(entity =>
        {
            entity.HasKey(e => e.Nvid);

            entity.ToTable("Lib_NhanVien");

            entity.HasIndex(e => e.MaNhanVien, "IX_Lib_NhanVien").IsUnique();

            entity.Property(e => e.Nvid).HasColumnName("NVId");
            entity.Property(e => e.ChuKy).HasColumnType("image");
            entity.Property(e => e.Cmnd)
                .HasMaxLength(50)
                .HasColumnName("CMND");
            entity.Property(e => e.DiaChiThuongTru).HasMaxLength(500);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.GioiTinh).HasMaxLength(50);
            entity.Property(e => e.HinhAnh).HasColumnType("image");
            entity.Property(e => e.HinhIcon).HasColumnType("image");
            entity.Property(e => e.HoVaTenLot).HasMaxLength(200);
            entity.Property(e => e.MaNhanVien).HasMaxLength(50);
            entity.Property(e => e.NgayCapCmnd).HasColumnName("NgayCapCMND");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguyenQuan).HasMaxLength(500);
            entity.Property(e => e.SoDienThoai).HasMaxLength(50);
            entity.Property(e => e.SoNoiBo).HasMaxLength(50);
            entity.Property(e => e.Ten).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenTienTo)
                .HasMaxLength(50)
                .HasComment("Mr. , Ms. , ...");
            entity.Property(e => e.TonGiao).HasMaxLength(50);

            entity.HasOne(d => d.Pb).WithMany(p => p.LibNhanViens)
                .HasForeignKey(d => d.PbId)
                .HasConstraintName("FK_Lib_NhanVien_Lib_PhongBan");
        });

        modelBuilder.Entity<LibNhanVienChucVu>(entity =>
        {
            entity.HasKey(e => new { e.Nvid, e.Cvid });

            entity.ToTable("Lib_NhanVien_ChucVu");

            entity.Property(e => e.Nvid).HasColumnName("NVId");
            entity.Property(e => e.Cvid).HasColumnName("CVId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Cv).WithMany(p => p.LibNhanVienChucVus)
                .HasForeignKey(d => d.Cvid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Lib_NhanVien_ChucVu_Lib_ChucVu");

            entity.HasOne(d => d.Nv).WithMany(p => p.LibNhanVienChucVus)
                .HasForeignKey(d => d.Nvid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Lib_NhanVien_ChucVu_Lib_NhanVien");
        });

        modelBuilder.Entity<LibNhanVienTaiKhoan>(entity =>
        {
            entity.HasKey(e => e.Ueid);

            entity.ToTable("Lib_NhanVien_TaiKhoan");

            entity.Property(e => e.Ueid).HasColumnName("UEId");
            entity.Property(e => e.IsActived)
                .HasDefaultValue(false)
                .HasColumnName("isActived");
            entity.Property(e => e.NgayHetHan).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Nvid).HasColumnName("NVId");
            entity.Property(e => e.TenDangNhap).HasMaxLength(100);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Nv).WithMany(p => p.LibNhanVienTaiKhoans)
                .HasForeignKey(d => d.Nvid)
                .HasConstraintName("FK_Lib_NhanVien_TaiKhoan_Lib_NhanVien");

            entity.HasOne(d => d.TenDangNhapNavigation).WithMany(p => p.LibNhanVienTaiKhoans)
                .HasPrincipalKey(p => p.TenDangNhap)
                .HasForeignKey(d => d.TenDangNhap)
                .HasConstraintName("FK_Lib_NhanVien_TaiKhoan_Lib_NhanVien_TaiKhoan");
        });

        modelBuilder.Entity<LibNhomCat>(entity =>
        {
            entity.HasKey(e => e.NhomCatId);

            entity.ToTable("Lib_NhomCat");

            entity.Property(e => e.MaKeToan).HasMaxLength(50);
            entity.Property(e => e.TenNhom).HasMaxLength(50);
        });

        modelBuilder.Entity<LibNhomCatCumChuyen>(entity =>
        {
            entity.ToTable("Lib_NhomCat_CumChuyen");
        });

        modelBuilder.Entity<LibNhomCongDoan>(entity =>
        {
            entity.HasKey(e => e.MaNhomCd);

            entity.ToTable("Lib_NhomCongDoan");

            entity.Property(e => e.MaNhomCd)
                .HasMaxLength(50)
                .HasColumnName("MaNhomCD");
            entity.Property(e => e.NhomCongDoan).HasMaxLength(500);
        });

        modelBuilder.Entity<LibNhomMaMau>(entity =>
        {
            entity.HasKey(e => e.IdNhomMaMau).HasName("PK_Lib_LoaiMaMau");

            entity.ToTable("Lib_NhomMaMau");

            entity.Property(e => e.IdNhomMaMau).HasColumnName("idNhomMaMau");
            entity.Property(e => e.MoTa).HasMaxLength(100);
            entity.Property(e => e.TenNhomMaMau).HasMaxLength(50);
        });

        modelBuilder.Entity<LibNhomSize>(entity =>
        {
            entity.ToTable("Lib_NhomSize");

            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenSize).HasMaxLength(50);
        });

        modelBuilder.Entity<LibNuocXuat>(entity =>
        {
            entity.HasKey(e => e.Nxid);

            entity.ToTable("Lib_NuocXuat");

            entity.HasIndex(e => e.NuocXuat, "IX_Lib_NuocXuat").IsUnique();

            entity.Property(e => e.Nxid).HasColumnName("NXId");
            entity.Property(e => e.KhuVuc).HasMaxLength(500);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NuocXuat).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibPhanXuong>(entity =>
        {
            entity.HasKey(e => e.Pxid);

            entity.ToTable("Lib_PhanXuong");

            entity.HasIndex(e => new { e.MaPhanXuong, e.Xnid }, "IX_Lib_PhanXuong");

            entity.Property(e => e.Pxid).HasColumnName("PXId");
            entity.Property(e => e.MaPhanXuong).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.TenPhanXuong).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Xnid).HasColumnName("XNId");

            entity.HasOne(d => d.Xn).WithMany(p => p.LibPhanXuongs)
                .HasForeignKey(d => d.Xnid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Lib_PhanXuong_Lib_XiNghiep");
        });

        modelBuilder.Entity<LibPhongBan>(entity =>
        {
            entity.HasKey(e => e.PbId);

            entity.ToTable("Lib_PhongBan");

            entity.HasIndex(e => e.MaPhongBan, "IX_Lib_PhongBan").IsUnique();

            entity.Property(e => e.MaPhongBan).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.PhuTrach).HasMaxLength(200);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenPhongBan).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibRo>(entity =>
        {
            entity.HasKey(e => e.Rid);

            entity.ToTable("Lib_RO");

            entity.HasIndex(e => e.MaRo, "IX_Lib_RO").IsUnique();

            entity.Property(e => e.Rid).HasColumnName("RId");
            entity.Property(e => e.Kid).HasColumnName("KID");
            entity.Property(e => e.MaRo).HasMaxLength(50);
            entity.Property(e => e.NgayCan).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Stt)
                .HasComputedColumnSql("(CONVERT([int],right([MaRo],(5))))", false)
                .HasColumnName("STT");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenRo).HasMaxLength(500);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<LibShippingMark>(entity =>
        {
            entity.HasKey(e => e.Smid);

            entity.ToTable("Lib_ShippingMark");

            entity.Property(e => e.Smid).HasColumnName("SMId");
            entity.Property(e => e.MaShipping).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenNuoc).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibTaiKhoan>(entity =>
        {
            entity.HasKey(e => e.Uid);

            entity.ToTable("Lib_TaiKhoan");

            entity.HasIndex(e => e.TenDangNhap, "IX_Lib_TaiKhoan").IsUnique();

            entity.Property(e => e.Uid).HasColumnName("UId");
            entity.Property(e => e.IsHoanThanh)
                .HasDefaultValue(false)
                .HasColumnName("isHoanThanh");
            entity.Property(e => e.MaKichHoat).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenDangNhap).HasMaxLength(100);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasMany(d => d.Cns).WithMany(p => p.Tks)
                .UsingEntity<Dictionary<string, object>>(
                    "LibTaiKhoanChucNangModule",
                    r => r.HasOne<SysChucNangModule>().WithMany()
                        .HasForeignKey("Cnid")
                        .HasConstraintName("FK_Lib_TaiKhoan_ChucNangModule_SYS_ChucNangModule"),
                    l => l.HasOne<LibTaiKhoan>().WithMany()
                        .HasForeignKey("Tkid")
                        .HasConstraintName("FK_Lib_TaiKhoan_ChucNangModule_Lib_TaiKhoan"),
                    j =>
                    {
                        j.HasKey("Tkid", "Cnid");
                        j.ToTable("Lib_TaiKhoan_ChucNangModule");
                        j.IndexerProperty<long>("Tkid").HasColumnName("TKId");
                        j.IndexerProperty<long>("Cnid").HasColumnName("CNId");
                    });
        });

        modelBuilder.Entity<LibTaiKhoanChucNangChiTiet>(entity =>
        {
            entity.HasKey(e => new { e.Tkid, e.Cid });

            entity.ToTable("Lib_TaiKhoan_ChucNangChiTiet");

            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Cid).HasColumnName("CId");
        });

        modelBuilder.Entity<LibTaiKhoanChuyen>(entity =>
        {
            entity.HasKey(e => e.Pqcid).HasName("PK_lib_TaiKhoan_Chuyen");

            entity.ToTable("Lib_TaiKhoan_Chuyen");

            entity.Property(e => e.Pqcid).HasColumnName("PQCId");
            entity.Property(e => e.Qa).HasColumnName("QA");
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Chuyen).WithMany(p => p.LibTaiKhoanChuyens)
                .HasForeignKey(d => d.ChuyenId)
                .HasConstraintName("FK_Lib_TaiKhoan_Chuyen_Lib_CumChuyen");
        });

        modelBuilder.Entity<LibTaiKhoanDeviceToken>(entity =>
        {
            entity.ToTable("Lib_TaiKhoan_DeviceToken");

            entity.Property(e => e.Username).HasMaxLength(150);
        });

        modelBuilder.Entity<LibTaiKhoanModule>(entity =>
        {
            entity.HasKey(e => e.Mtkid);

            entity.ToTable("Lib_TaiKhoan_Module");

            entity.Property(e => e.Mtkid).HasColumnName("MTKId");
            entity.Property(e => e.Mid).HasColumnName("MId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.MidNavigation).WithMany(p => p.LibTaiKhoanModules)
                .HasForeignKey(d => d.Mid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Lib_TaiKhoan_Module_SYS_Module");

            entity.HasOne(d => d.Tk).WithMany(p => p.LibTaiKhoanModules)
                .HasForeignKey(d => d.Tkid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Lib_TaiKhoan_Module_Lib_TaiKhoan");
        });

        modelBuilder.Entity<LibTaiKhoanNhomCat>(entity =>
        {
            entity.HasKey(e => e.Pncid);

            entity.ToTable("lib_TaiKhoan_NhomCat");

            entity.Property(e => e.Pncid).HasColumnName("PNCId");
            entity.Property(e => e.TenNhom).HasMaxLength(50);
        });

        modelBuilder.Entity<LibTaiKhoanThongBao>(entity =>
        {
            entity.HasKey(e => e.Mid);

            entity.ToTable("Lib_TaiKhoan_ThongBao");

            entity.Property(e => e.Mid).HasColumnName("MID");
            entity.Property(e => e.CapDuyet).HasMaxLength(50);
            entity.Property(e => e.IdVanBan).HasMaxLength(50);
            entity.Property(e => e.LoaiVanBan).HasMaxLength(500);
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenDangNhap).HasMaxLength(500);
            entity.Property(e => e.TieuDe).HasMaxLength(500);
        });

        modelBuilder.Entity<LibTaiKhoanThongBaoHinhAnh>(entity =>
        {
            entity.ToTable("Lib_TaiKhoan_ThongBao_HinhAnh");

            entity.Property(e => e.ImageUrl).HasColumnName("imageUrl");
            entity.Property(e => e.Mid).HasColumnName("MID");
            entity.Property(e => e.Title).HasColumnName("title");
        });

        modelBuilder.Entity<LibTenCotDuLieuFoxpro>(entity =>
        {
            entity.ToTable("Lib_TenCotDuLieu_Foxpro");

            entity.Property(e => e.TenEgmf)
                .HasMaxLength(500)
                .HasColumnName("TenEGMF");
            entity.Property(e => e.TenFoxpro).HasMaxLength(500);
        });

        modelBuilder.Entity<LibThanhPhan>(entity =>
        {
            entity.HasKey(e => e.Tpid);

            entity.ToTable("Lib_ThanhPhan");

            entity.HasIndex(e => e.Tpid, "IX_Lib_ThanhPhan").IsUnique();

            entity.Property(e => e.Tpid).HasColumnName("TPId");
            entity.Property(e => e.Mvt)
                .HasMaxLength(500)
                .HasColumnName("MVT");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.ThanhPhan).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Tvt)
                .HasMaxLength(500)
                .HasColumnName("TVT");
        });

        modelBuilder.Entity<LibThuVienLoi>(entity =>
        {
            entity.HasKey(e => e.Lid);

            entity.ToTable("Lib_ThuVienLoi");

            entity.Property(e => e.Lid).HasColumnName("LId");
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(150)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.MaLoi).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenLoi).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibThungCarton>(entity =>
        {
            entity.ToTable("Lib_ThungCarton");

            entity.Property(e => e.Khid).HasColumnName("KHID");
            entity.Property(e => e.MaThung).HasMaxLength(50);
            entity.Property(e => e.NgayNhapHang).HasColumnType("datetime");
        });

        modelBuilder.Entity<LibThuvienhanghoaKetoan>(entity =>
        {
            entity.ToTable("LIB_THUVIENHANGHOA_KETOAN");

            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(500)
                .HasColumnName("DVT");
            entity.Property(e => e.MaHh)
                .HasMaxLength(500)
                .HasColumnName("MaHH");
        });

        modelBuilder.Entity<LibViTriBanCat>(entity =>
        {
            entity.ToTable("Lib_ViTriBanCat");

            entity.Property(e => e.TenBanCat).HasMaxLength(50);
        });

        modelBuilder.Entity<LibViTriBanCatNhanVienTrai>(entity =>
        {
            entity.ToTable("Lib_ViTriBanCat_NhanVienTrai");

            entity.Property(e => e.IsActived)
                .HasDefaultValue(false)
                .HasColumnName("isActived");
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.ViTriBan).WithMany(p => p.LibViTriBanCatNhanVienTrais)
                .HasForeignKey(d => d.ViTriBanId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Lib_ViTriBanCat_NhanVienTrai_Lib_ViTriBanCat");
        });

        modelBuilder.Entity<LibViTriDoKhoVai>(entity =>
        {
            entity.ToTable("Lib_ViTri_DoKhoVai");

            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibViTriKho>(entity =>
        {
            entity.HasKey(e => e.Vtid);

            entity.ToTable("Lib_ViTriKho");

            entity.Property(e => e.Vtid).HasColumnName("VTId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.IsVisible).HasColumnName("isVisible");
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.MaViTri).HasComputedColumnSql("([VTId])", false);
            entity.Property(e => e.MoTa).HasMaxLength(1000);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenViTri).HasMaxLength(200);
            entity.Property(e => e.TenViTriCha).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.ViTriTrenGui)
                .HasMaxLength(500)
                .HasColumnName("ViTriTrenGUI");

            entity.HasOne(d => d.KidNavigation).WithMany(p => p.LibViTriKhos)
                .HasForeignKey(d => d.Kid)
                .HasConstraintName("FK_Lib_ViTriKho_Lib_DanhSachKho");
        });

        modelBuilder.Entity<LibViTriKiemVai>(entity =>
        {
            entity.HasKey(e => e.Vtid);

            entity.ToTable("Lib_ViTri_KiemVai");

            entity.HasIndex(e => e.MaViTri, "IX_Lib_ViTri_KiemVai").IsUnique();

            entity.Property(e => e.Vtid).HasColumnName("VTId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.MaViTri).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.TenViTri).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibViTriNpl>(entity =>
        {
            entity.HasKey(e => e.Vtplid);

            entity.ToTable("Lib_ViTriNPL");

            entity.Property(e => e.Vtplid).HasColumnName("VTPLId");
            entity.Property(e => e.MaViTri).HasMaxLength(250);
            entity.Property(e => e.Nvid).HasColumnName("NVId");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.TenTiengAnh).HasMaxLength(250);
            entity.Property(e => e.TenViTri).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibXe>(entity =>
        {
            entity.HasKey(e => e.Xid);

            entity.ToTable("Lib_Xe");

            entity.HasIndex(e => e.SoXe, "IX_Lib_Xe").IsUnique();

            entity.Property(e => e.Xid).HasColumnName("XId");
            entity.Property(e => e.DvtsoKhoi)
                .HasMaxLength(50)
                .HasColumnName("DVTSoKhoi");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoXe).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LibXeHinhAnh>(entity =>
        {
            entity.ToTable("Lib_Xe_HinhAnh");

            entity.Property(e => e.HinhXe).HasColumnType("image");
            entity.Property(e => e.SoXe).HasMaxLength(50);
        });

        modelBuilder.Entity<LibXiNghiep>(entity =>
        {
            entity.HasKey(e => e.Xnid);

            entity.ToTable("Lib_XiNghiep");

            entity.HasIndex(e => e.MaXiNghiep, "IX_Lib_XiNghiep").IsUnique();

            entity.Property(e => e.Xnid).HasColumnName("XNId");
            entity.Property(e => e.MaXiNghiep).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.TenXiNghiep).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<LogisticGiaonhan>(entity =>
        {
            entity.HasKey(e => e.IdgiaoNhan).HasName("PK__LOGISTIC__2FEBA66AD1E272E8");

            entity.ToTable("LOGISTIC_GIAONHAN");

            entity.Property(e => e.IdgiaoNhan).HasColumnName("IDGiaoNhan");
            entity.Property(e => e.IdnhaCungUng).HasColumnName("IDNhaCungUng");
            entity.Property(e => e.IdtaiXe).HasColumnName("IDTaiXe");
            entity.Property(e => e.IdtrangThai).HasColumnName("IDTrangThai");
            entity.Property(e => e.Idxe).HasColumnName("IDXe");
            entity.Property(e => e.MaGiaoNhan).HasMaxLength(50);
            entity.Property(e => e.NgayGiao).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
        });

        modelBuilder.Entity<LogisticGiaonhanChitiet>(entity =>
        {
            entity.HasKey(e => e.IdgiaoNhanCt).HasName("PK__LOGISTIC__C9FAAC3E836C07A6");

            entity.ToTable("LOGISTIC_GIAONHAN_CHITIET");

            entity.Property(e => e.IdgiaoNhanCt).HasColumnName("IDGiaoNhanCT");
            entity.Property(e => e.ChungTu).HasMaxLength(500);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.IdgiaoNhan).HasColumnName("IDGiaoNhan");
            entity.Property(e => e.MaHang).HasMaxLength(250);
        });

        modelBuilder.Entity<LogisticNhacungung>(entity =>
        {
            entity.HasKey(e => e.IdcungUng).HasName("PK__LOGISTIC__61259B3C25B953F4");

            entity.ToTable("LOGISTIC_NHACUNGUNG");

            entity.Property(e => e.IdcungUng).HasColumnName("IDCungUng");
            entity.Property(e => e.MaNhaCungUng).HasMaxLength(50);
            entity.Property(e => e.TenNhaCungUng).HasMaxLength(500);
        });

        modelBuilder.Entity<LogisticTaixe>(entity =>
        {
            entity.HasKey(e => e.IdtaiXe).HasName("PK__LOGISTIC__75F1D8CB49CCEDCC");

            entity.ToTable("LOGISTIC_TAIXE");

            entity.Property(e => e.IdtaiXe).HasColumnName("IDTaiXe");
            entity.Property(e => e.HoTen).HasMaxLength(500);
            entity.Property(e => e.MaTaiXe).HasMaxLength(50);
        });

        modelBuilder.Entity<LogisticTrangthai>(entity =>
        {
            entity.HasKey(e => e.IdtrangThai).HasName("PK__LOGISTIC__55658600CC924C37");

            entity.ToTable("LOGISTIC_TRANGTHAI");

            entity.Property(e => e.IdtrangThai).HasColumnName("IDTrangThai");
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.TenTrangThai).HasMaxLength(250);
        });

        modelBuilder.Entity<MrpLcpDonDatHang>(entity =>
        {
            entity.HasKey(e => e.DonDatHangId);

            entity.ToTable("MRP_LCP_DonDatHang");

            entity.Property(e => e.ChuKyNguoiDuyet).HasColumnType("image");
            entity.Property(e => e.ChuKyNguoiTao).HasColumnType("image");
            entity.Property(e => e.Dhbtpid).HasColumnName("DHBTPId");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.Lcpid).HasColumnName("LCPId");
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(500)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.NgayDuyet).HasColumnType("datetime");
            entity.Property(e => e.NgayGiaoHang).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhomPo)
                .HasMaxLength(150)
                .HasColumnName("NhomPO");
            entity.Property(e => e.SoLcp)
                .HasMaxLength(50)
                .HasColumnName("SoLCP");
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
            entity.Property(e => e.TenNguoiDuyet).HasMaxLength(150);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(150);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("MoiTao");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidDuyet).HasColumnName("TKIdDuyet");
            entity.Property(e => e.Version).HasDefaultValue(0);
        });

        modelBuilder.Entity<MrpLcpDonDatHangChitiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietId);

            entity.ToTable("MRP_LCP_DonDatHang_Chitiet");

            entity.Property(e => e.Ctlcpid).HasColumnName("CTLCPId");
            entity.Property(e => e.Ddhpoid).HasColumnName("DDHPOId");
            entity.Property(e => e.DienGiai).HasMaxLength(2000);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(250)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.MaChungLoai).HasMaxLength(150);
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(250);
            entity.Property(e => e.MauSanPham).HasMaxLength(2000);
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
            entity.Property(e => e.QuyCach).HasMaxLength(500);
            entity.Property(e => e.Size).HasMaxLength(250);
            entity.Property(e => e.SoChungTu).HasMaxLength(250);
            entity.Property(e => e.SoLuongMauKhongTien).HasDefaultValue(0);
            entity.Property(e => e.TieuHao).HasComputedColumnSql("((isnull([TieuHao1],(0))+isnull([TieuHao2],(0)))+isnull([TieuHao3],(0)))", false);
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.Ddhpo).WithMany(p => p.MrpLcpDonDatHangChitiets)
                .HasForeignKey(d => d.Ddhpoid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_MRP_LCP_DonDatHang_Chitiet_MRP_LCP_DonDatHang_KHT");
        });

        modelBuilder.Entity<MrpLcpDonDatHangKht>(entity =>
        {
            entity.HasKey(e => e.Ddhpoid);

            entity.ToTable("MRP_LCP_DonDatHang_KHT");

            entity.HasIndex(e => e.DonDatHangId, "IX_MRP_LCP_DonDatHang_KHT").IsDescending();

            entity.HasIndex(e => e.Ctpoid, "IX_MRP_LCP_DonDatHang_KHT_1").IsDescending();

            entity.HasIndex(e => e.Polcpid, "IX_MRP_LCP_DonDatHang_KHT_2").IsDescending();

            entity.Property(e => e.Ddhpoid).HasColumnName("DDHPOId");
            entity.Property(e => e.Ctpoid).HasColumnName("CTPOId");
            entity.Property(e => e.Khtid).HasColumnName("KHTId");
            entity.Property(e => e.Lcpid).HasColumnName("LCPId");
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");

            entity.HasOne(d => d.DonDatHang).WithMany(p => p.MrpLcpDonDatHangKhts)
                .HasForeignKey(d => d.DonDatHangId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_MRP_LCP_DonDatHang_KHT_MRP_LCP_DonDatHang");
        });

        modelBuilder.Entity<MrpLcpDonDatHangMaster>(entity =>
        {
            entity.ToTable("MRP_LCP_DonDatHang_Master");
        });

        modelBuilder.Entity<MrpLcpDonDatHangSize>(entity =>
        {
            entity.HasKey(e => e.Ddhsbdid);

            entity.ToTable("MRP_LCP_DonDatHang_Size");

            entity.Property(e => e.Ddhsbdid).HasColumnName("DDHSBDId");
            entity.Property(e => e.Ddhpoid).HasColumnName("DDHPOId");
            entity.Property(e => e.LoaiMau).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
            entity.Property(e => e.TenMau).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Ddhpo).WithMany(p => p.MrpLcpDonDatHangSizes)
                .HasForeignKey(d => d.Ddhpoid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_MRP_LCP_DonDatHang_Size_MRP_LCP_DonDatHang_KHT");
        });

        modelBuilder.Entity<MrpLcpDonDatHangSizeTam>(entity =>
        {
            entity.HasKey(e => e.IdTam);

            entity.ToTable("MRP_LCP_DonDatHang_Size_Tam");

            entity.Property(e => e.IdTam).HasMaxLength(100);
            entity.Property(e => e.LoaiMau).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
            entity.Property(e => e.TenMau).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<MrpLcpKht>(entity =>
        {
            entity.HasKey(e => e.Polcpid);

            entity.ToTable("MRP_LCP_KHT");

            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
            entity.Property(e => e.Ctpoid).HasColumnName("CTPOId");
            entity.Property(e => e.Khtid).HasColumnName("KHTId");
            entity.Property(e => e.Lcpid).HasColumnName("LCPId");
        });

        modelBuilder.Entity<MrpLcpKhtChiTiet>(entity =>
        {
            entity.HasKey(e => e.Ctlcpid);

            entity.ToTable("MRP_LCP_KHT_ChiTiet");

            entity.Property(e => e.Ctlcpid).HasColumnName("CTLCPId");
            entity.Property(e => e.DienGiai).HasMaxLength(2000);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(250)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.MaChungLoai).HasMaxLength(150);
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(250);
            entity.Property(e => e.MauSanPham).HasMaxLength(2000);
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
            entity.Property(e => e.QuyCach).HasMaxLength(500);
            entity.Property(e => e.Size).HasMaxLength(250);
            entity.Property(e => e.SoChungTu).HasMaxLength(250);
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.Polcp).WithMany(p => p.MrpLcpKhtChiTiets)
                .HasForeignKey(d => d.Polcpid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_MRP_LCP_KHT_ChiTiet_MRP_LCP_KHT");
        });

        modelBuilder.Entity<MrpLcpKhtChiTietChungTu>(entity =>
        {
            entity.ToTable("MRP_LCP_KHT_ChiTiet_ChungTu");

            entity.Property(e => e.ChiTietLcpid).HasColumnName("ChiTietLCPId");
            entity.Property(e => e.Dot).HasMaxLength(250);
            entity.Property(e => e.Lcpid).HasColumnName("LCPId");
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<MrpLcpKhtSbd>(entity =>
        {
            entity.ToTable("MRP_LCP_KHT_SBD");

            entity.Property(e => e.LoaiMau).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
            entity.Property(e => e.TenMau).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Polcp).WithMany(p => p.MrpLcpKhtSbds)
                .HasForeignKey(d => d.Polcpid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_MRP_LCP_KHT_SBD_MRP_LCP_KHT");
        });

        modelBuilder.Entity<MrpLcpMaster>(entity =>
        {
            entity.HasKey(e => e.Lcpid);

            entity.ToTable("MRP_LCP_Master");

            entity.Property(e => e.Lcpid).HasColumnName("LCPId");
            entity.Property(e => e.ChuKyNguoiDuyet).HasColumnType("image");
            entity.Property(e => e.ChuKyNguoiTao).HasColumnType("image");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(500)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.NgayDuyet).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhomPo)
                .HasMaxLength(150)
                .HasColumnName("NhomPO");
            entity.Property(e => e.SoLcp)
                .HasMaxLength(50)
                .HasColumnName("SoLCP");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(150);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("MoiTao");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidDuyet).HasColumnName("TKIdDuyet");
            entity.Property(e => e.Version).HasDefaultValue(0);
        });

        modelBuilder.Entity<MrpLthKht>(entity =>
        {
            entity.HasKey(e => e.Polthid);

            entity.ToTable("MRP_LTH_KHT");

            entity.Property(e => e.Polthid).HasColumnName("POLTHId");
            entity.Property(e => e.Ctpoid).HasColumnName("CTPOId");
            entity.Property(e => e.Khtid).HasColumnName("KHTId");
            entity.Property(e => e.Lcpid).HasColumnName("LCPId");
            entity.Property(e => e.Lthid).HasColumnName("LTHId");
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
        });

        modelBuilder.Entity<MrpLthKhtChiTiet>(entity =>
        {
            entity.HasKey(e => e.Ctlthid);

            entity.ToTable("MRP_LTH_KHT_ChiTiet");

            entity.Property(e => e.Ctlthid).HasColumnName("CTLTHId");
            entity.Property(e => e.Ctlcpid).HasColumnName("CTLCPId");
            entity.Property(e => e.DienGiai).HasMaxLength(2000);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(250)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.MaChungLoai).HasMaxLength(150);
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(250);
            entity.Property(e => e.MauSanPham).HasMaxLength(2000);
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
            entity.Property(e => e.Polthid).HasColumnName("POLTHId");
            entity.Property(e => e.QuyCach).HasMaxLength(500);
            entity.Property(e => e.Size).HasMaxLength(250);
            entity.Property(e => e.SoChungTu).HasMaxLength(250);
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.Polth).WithMany(p => p.MrpLthKhtChiTiets)
                .HasForeignKey(d => d.Polthid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_MRP_LTH_KHT_ChiTiet_MRP_LTH_KHT");
        });

        modelBuilder.Entity<MrpLthKhtChiTietChungTu>(entity =>
        {
            entity.ToTable("MRP_LTH_KHT_ChiTiet_ChungTu");

            entity.Property(e => e.ChiTietLcpid).HasColumnName("ChiTietLCPId");
            entity.Property(e => e.ChiTietLthid).HasColumnName("ChiTietLTHId");
            entity.Property(e => e.Dot).HasMaxLength(250);
            entity.Property(e => e.Lcpid).HasColumnName("LCPId");
            entity.Property(e => e.Lthid).HasColumnName("LTHId");
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
            entity.Property(e => e.Polthid).HasColumnName("POLTHId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<MrpLthKhtSbd>(entity =>
        {
            entity.ToTable("MRP_LTH_KHT_SBD");

            entity.Property(e => e.LoaiMau).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
            entity.Property(e => e.Polthid).HasColumnName("POLTHId");
            entity.Property(e => e.TenMau).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Polth).WithMany(p => p.MrpLthKhtSbds)
                .HasForeignKey(d => d.Polthid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_MRP_LTH_KHT_SBD_MRP_LTH_KHT");
        });

        modelBuilder.Entity<MrpLthMaster>(entity =>
        {
            entity.HasKey(e => e.Lthid);

            entity.ToTable("MRP_LTH_Master");

            entity.Property(e => e.Lthid).HasColumnName("LTHId");
            entity.Property(e => e.ChuKyNguoiDuyet).HasColumnType("image");
            entity.Property(e => e.ChuKyNguoiTao).HasColumnType("image");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.Lcpid).HasColumnName("LCPId");
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(500)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.NgayDuyet).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayTaoLth)
                .HasColumnType("datetime")
                .HasColumnName("NgayTaoLTH");
            entity.Property(e => e.NguoiTaoLth).HasColumnName("NguoiTaoLTH");
            entity.Property(e => e.NhomPo)
                .HasMaxLength(150)
                .HasColumnName("NhomPO");
            entity.Property(e => e.SoLcp)
                .HasMaxLength(50)
                .HasColumnName("SoLCP");
            entity.Property(e => e.SoLth)
                .HasMaxLength(50)
                .HasColumnName("SoLTH");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(150);
            entity.Property(e => e.TenNguoiTaoLth)
                .HasMaxLength(150)
                .HasColumnName("TenNguoiTaoLTH");
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("MoiTao");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidDuyet).HasColumnName("TKIdDuyet");
            entity.Property(e => e.Version).HasDefaultValue(0);
        });

        modelBuilder.Entity<OmmBangMaHangThanhLy>(entity =>
        {
            entity.HasKey(e => e.BangId);

            entity.ToTable("OMM_BangMaHangThanhLy");

            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiTao)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<OmmBangMaHangThanhLyChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietId);

            entity.ToTable("OMM_BangMaHangThanhLy_ChiTiet");

            entity.Property(e => e.CanhBao)
                .HasMaxLength(15)
                .HasComputedColumnSql("(case when [NgayGuiThanhLy] IS NOT NULL AND [NgayGuiVe] IS NOT NULL then N'OK' when datediff(day,dateadd(day,(3),[NgayXuat]),getdate())>=(0) AND [NgayGuiThanhLy] IS NULL then N'GIẢI QUYẾT GẤP' when datediff(day,[NgayGuiThanhLy],getdate())>=(8) AND [NgayGuiThanhLy] IS NOT NULL AND [NgayGuiVe] IS NULL then N'ĐÒI THANH LÝ VỀ' else '' end)", false);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.NgayHanCuoiGuiThanhLy).HasComputedColumnSql("(dateadd(day,(3),[NgayXuat]))", false);
            entity.Property(e => e.SoNgayConLai).HasComputedColumnSql("(case when datediff(day,getdate(),dateadd(day,(3),[NgayXuat]))>=(0) then datediff(day,getdate(),dateadd(day,(3),[NgayXuat])) else (0) end)", false);

            entity.HasOne(d => d.Bang).WithMany(p => p.OmmBangMaHangThanhLyChiTiets)
                .HasForeignKey(d => d.BangId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_BangMaHangThanhLy_ChiTiet_OMM_BangMaHangThanhLy");
        });

        modelBuilder.Entity<OmmBangThanhLy>(entity =>
        {
            entity.HasKey(e => e.BangThanhLyId);

            entity.ToTable("OMM_BangThanhLy");

            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoHopDongBan).HasMaxLength(500);
            entity.Property(e => e.TenNguoiCapNhat).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
        });

        modelBuilder.Entity<OmmBangThanhLyChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietId);

            entity.ToTable("OMM_BangThanhLy_ChiTiet");

            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.HuongDeXuat).HasMaxLength(500);
            entity.Property(e => e.Item).HasMaxLength(500);
            entity.Property(e => e.MaChungLoai).HasMaxLength(500);
            entity.Property(e => e.MaMau).HasMaxLength(500);
            entity.Property(e => e.MaVatTuGhep).HasMaxLength(500);
            entity.Property(e => e.QuiCach).HasMaxLength(500);
            entity.Property(e => e.SoBangMau).HasMaxLength(50);
            entity.Property(e => e.ThanhLyThieu).HasComputedColumnSql("(case when (((isnull([SoLuongGiamDinh],(0))-isnull([TongTieuHao],(0)))-isnull([ThayThan],(0)))-isnull([TongDieuDong],(0)))<(0) then ((isnull([TongTieuHao],(0))+isnull([ThayThan],(0)))+isnull([TongDieuDong],(0)))-isnull([SoLuongGiamDinh],(0)) else (0) end)", false);
            entity.Property(e => e.ThanhLyThua).HasComputedColumnSql("(case when (((isnull([SoLuongGiamDinh],(0))-isnull([TongTieuHao],(0)))-isnull([ThayThan],(0)))-isnull([TongDieuDong],(0)))>(0) then round(((isnull([SoLuongGiamDinh],(0))-isnull([TongTieuHao],(0)))-isnull([ThayThan],(0)))-isnull([TongDieuDong],(0)),(2)) else (0) end)", false);
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.BangThanhLy).WithMany(p => p.OmmBangThanhLyChiTiets)
                .HasForeignKey(d => d.BangThanhLyId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_BangThanhLy_ChiTiet_OMM_BangThanhLy_ChiTiet");
        });

        modelBuilder.Entity<OmmBangThanhLyChiTietCay>(entity =>
        {
            entity.HasKey(e => e.ChiTietCayId);

            entity.ToTable("OMM_BangThanhLy_ChiTiet_Cay");

            entity.Property(e => e.Barcode)
                .HasMaxLength(4000)
                .HasComputedColumnSql("((('L'+right(CONVERT([nvarchar](4),datepart(year,getdate())),(2)))+CONVERT([nvarchar](2),format(datepart(month,getdate()),'00')))+format([ChiTietCayId],'00000000'))", false);
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Item).HasMaxLength(500);
            entity.Property(e => e.MaMau).HasMaxLength(500);
            entity.Property(e => e.MaVatTu).HasMaxLength(500);

            entity.HasOne(d => d.ChiTiet).WithMany(p => p.OmmBangThanhLyChiTietCays)
                .HasForeignKey(d => d.ChiTietId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_BangThanhLy_ChiTiet_Cay_OMM_BangThanhLy_ChiTiet");
        });

        modelBuilder.Entity<OmmBangThanhLyPo>(entity =>
        {
            entity.HasKey(e => e.ChiTietPoid);

            entity.ToTable("OMM_BangThanhLy_PO");

            entity.Property(e => e.ChiTietPoid).HasColumnName("ChiTietPOId");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");

            entity.HasOne(d => d.ChiTiet).WithMany(p => p.OmmBangThanhLyPos)
                .HasForeignKey(d => d.ChiTietId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_BangThanhLy_PO_OMM_BangThanhLy_ChiTiet");
        });

        modelBuilder.Entity<OmmBangTietKiem>(entity =>
        {
            entity.HasKey(e => e.BangTietKiemId);

            entity.ToTable("OMM_BangTietKiem");

            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoHopDongBan).HasMaxLength(500);
            entity.Property(e => e.TenNguoiCapNhat).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
        });

        modelBuilder.Entity<OmmBangTietKiemChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietId);

            entity.ToTable("OMM_BangTietKiem_ChiTiet");

            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.HuongDeXuat).HasMaxLength(500);
            entity.Property(e => e.Item).HasMaxLength(500);
            entity.Property(e => e.MaChungLoai).HasMaxLength(500);
            entity.Property(e => e.MaMau).HasMaxLength(500);
            entity.Property(e => e.MaVatTuGhep).HasMaxLength(500);
            entity.Property(e => e.QuiCach).HasMaxLength(500);
            entity.Property(e => e.SoBangMau).HasMaxLength(50);
            entity.Property(e => e.ThanhLyThieu).HasComputedColumnSql("(case when ((((isnull([SoLuongGiamDinh],(0))-isnull([TongTieuHao],(0)))-isnull([ThayThan],(0)))-isnull([TongCatVien],(0)))-isnull([TongKeoFilm],(0)))<(0) then round( -((1)*((((isnull([SoLuongGiamDinh],(0))-isnull([TongTieuHao],(0)))-isnull([ThayThan],(0)))-isnull([TongCatVien],(0)))-isnull([TongKeoFilm],(0)))),(2)) else (0) end)", false);
            entity.Property(e => e.ThanhLyThua).HasComputedColumnSql("(case when ((((isnull([SoLuongGiamDinh],(0))-isnull([TongTieuHao],(0)))-isnull([ThayThan],(0)))-isnull([TongCatVien],(0)))-isnull([TongKeoFilm],(0)))>(0) then round((((isnull([SoLuongGiamDinh],(0))-isnull([TongTieuHao],(0)))-isnull([ThayThan],(0)))-isnull([TongCatVien],(0)))-isnull([TongKeoFilm],(0)),(2)) else (0) end)", false);
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.BangTietKiem).WithMany(p => p.OmmBangTietKiemChiTiets)
                .HasForeignKey(d => d.BangTietKiemId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_BangTietKiem_ChiTiet_OMM_BangTietKiem_ChiTiet");
        });

        modelBuilder.Entity<OmmBangTietKiemChiTietCay>(entity =>
        {
            entity.HasKey(e => e.ChiTietCayId);

            entity.ToTable("OMM_BangTietKiem_ChiTiet_Cay");

            entity.Property(e => e.Barcode)
                .HasMaxLength(4000)
                .HasComputedColumnSql("((('K'+right(CONVERT([nvarchar](4),datepart(year,getdate())),(2)))+CONVERT([nvarchar](2),format(datepart(month,getdate()),'00')))+format([ChiTietCayId],'00000000'))", false);

            entity.HasOne(d => d.ChiTiet).WithMany(p => p.OmmBangTietKiemChiTietCays)
                .HasForeignKey(d => d.ChiTietId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_BangTietKiem_ChiTiet_Cay_OMM_BangTietKiem_ChiTiet");
        });

        modelBuilder.Entity<OmmBangTietKiemPo>(entity =>
        {
            entity.HasKey(e => e.ChiTietPoid);

            entity.ToTable("OMM_BangTietKiem_PO");

            entity.Property(e => e.ChiTietPoid).HasColumnName("ChiTietPOId");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(50)
                .HasColumnName("PONo");

            entity.HasOne(d => d.ChiTiet).WithMany(p => p.OmmBangTietKiemPos)
                .HasForeignKey(d => d.ChiTietId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_BangTietKiem_PO_OMM_BangTietKiem_ChiTiet");
        });

        modelBuilder.Entity<OmmDonHang>(entity =>
        {
            entity.HasKey(e => e.Dhid);

            entity.ToTable("OMM_DonHang");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.CauHinhMaHangPo)
                .HasMaxLength(50)
                .HasColumnName("CauHinhMaHangPO");
            entity.Property(e => e.Clid).HasColumnName("CLId");
            entity.Property(e => e.CumMaHang).HasMaxLength(500);
            entity.Property(e => e.CusSam).HasColumnName("CusSAM");
            entity.Property(e => e.DhidLocal).HasColumnName("DHId_Local");
            entity.Property(e => e.DonGiaUsd).HasColumnName("DonGiaUSD");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.GiaCongNgoai).HasMaxLength(500);
            entity.Property(e => e.Hdid).HasColumnName("HDId");
            entity.Property(e => e.HopDongGiaCong).HasMaxLength(250);
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(500);
            entity.Property(e => e.Style).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Kh).WithMany(p => p.OmmDonHangs)
                .HasForeignKey(d => d.Khid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_DonHang_Lib_KhachHang");
        });

        modelBuilder.Entity<OmmDonHangChungTu>(entity =>
        {
            entity.ToTable("OMM_DonHang_ChungTu");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Dot).HasMaxLength(250);
            entity.Property(e => e.Invoice).HasMaxLength(250);
            entity.Property(e => e.LoaiChungTu).HasMaxLength(50);
            entity.Property(e => e.Nam).HasMaxLength(50);
            entity.Property(e => e.NgayChungTu).HasColumnType("datetime");
            entity.Property(e => e.SoChungTu).HasMaxLength(50);
        });

        modelBuilder.Entity<OmmDonHangDinhMucChuanChiTiet>(entity =>
        {
            entity.HasKey(e => e.Dmcctid);

            entity.ToTable("OMM_DonHang_DinhMucChuanChiTiet");

            entity.Property(e => e.Dmcctid).HasColumnName("DMCCTId");
            entity.Property(e => e.Care).HasMaxLength(250);
            entity.Property(e => e.Clid).HasColumnName("CLId");
            entity.Property(e => e.ContentNpl)
                .HasMaxLength(250)
                .HasColumnName("ContentNPL");
            entity.Property(e => e.DienGiai).HasMaxLength(2000);
            entity.Property(e => e.Dmcid).HasColumnName("DMCId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.KhoVatTu).HasMaxLength(250);
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(250)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.MaChungLoai).HasMaxLength(150);
            entity.Property(e => e.MaHq)
                .HasMaxLength(250)
                .HasColumnName("MaHQ");
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgonNgu).HasMaxLength(250);
            entity.Property(e => e.Poctid).HasColumnName("POCTId");
            entity.Property(e => e.QuyCach).HasMaxLength(500);
            entity.Property(e => e.Size).HasMaxLength(250);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.ThanhPhan).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.Dmc).WithMany(p => p.OmmDonHangDinhMucChuanChiTiets)
                .HasForeignKey(d => d.Dmcid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_DonHang_DinhMucChuanChiTiet_OMM_DonHang_PhienBanDinhMuc");
        });

        modelBuilder.Entity<OmmDonHangDmct>(entity =>
        {
            entity.ToTable("OMM_DonHang_DMCT");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.IdLocal).HasColumnName("Id_Local");
            entity.Property(e => e.IsDungChung).HasColumnName("isDungChung");
            entity.Property(e => e.IsLock).HasColumnName("isLock");
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(150);
            entity.Property(e => e.MauSanPham).HasMaxLength(500);
            entity.Property(e => e.NhaMay).HasMaxLength(150);
            entity.Property(e => e.NhomSizeSoDo).HasMaxLength(500);
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Sttsize).HasColumnName("STTSize");
            entity.Property(e => e.TenSize).HasMaxLength(50);
        });

        modelBuilder.Entity<OmmDonHangDmctDungChung>(entity =>
        {
            entity.ToTable("OMM_DonHang_DMCT_DungChung");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.TenChungLoai).HasMaxLength(50);
        });

        modelBuilder.Entity<OmmDonHangDmctDungChungMauSanPham>(entity =>
        {
            entity.ToTable("OMM_DonHang_DMCT_DungChung_MauSanPham");

            entity.Property(e => e.MauSanPham).HasMaxLength(500);

            entity.HasOne(d => d.IdTiLeNavigation).WithMany(p => p.OmmDonHangDmctDungChungMauSanPhams)
                .HasForeignKey(d => d.IdTiLe)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_DonHang_DMCT_DungChung_MauSanPham_OMM_DonHang_DMCT_DungChung");
        });

        modelBuilder.Entity<OmmDonHangDmctDungChungMauSanPhamPo>(entity =>
        {
            entity.ToTable("OMM_DonHang_DMCT_DungChung_MauSanPham_PO");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.MauSanPham).HasMaxLength(500);
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(500)
                .HasColumnName("PONo");
        });

        modelBuilder.Entity<OmmDonHangDmctDungChungTiLeSize>(entity =>
        {
            entity.ToTable("OMM_DonHang_DMCT_DungChung_TiLeSize");

            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenSize).HasMaxLength(50);

            entity.HasOne(d => d.IdDungChungNavigation).WithMany(p => p.OmmDonHangDmctDungChungTiLeSizes)
                .HasForeignKey(d => d.IdDungChung)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_DonHang_DMCT_DungChung_TiLeSize_OMM_DonHang_DMCT_DungChung");
        });

        modelBuilder.Entity<OmmDonHangDonGium>(entity =>
        {
            entity.ToTable("OMM_DonHang_DonGia");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
        });

        modelBuilder.Entity<OmmDonHangGium>(entity =>
        {
            entity.HasKey(e => e.DdhgiaId);

            entity.ToTable("OMM_DonHang_Gia");

            entity.Property(e => e.DdhgiaId).HasColumnName("DDHGiaId");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.TienTeBan).HasMaxLength(50);
            entity.Property(e => e.TienTeXuong).HasMaxLength(50);
        });

        modelBuilder.Entity<OmmDonHangNangLucGiaCong>(entity =>
        {
            entity.ToTable("OMM_DonHang_NangLucGiaCong");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Dvgcid)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("DVGCId");
            entity.Property(e => e.MaHang).HasMaxLength(500);

            entity.HasOne(d => d.Dh).WithMany(p => p.OmmDonHangNangLucGiaCongs)
                .HasForeignKey(d => d.Dhid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_DonHang_NangLucGiaCong_OMM_DonHang");
        });

        modelBuilder.Entity<OmmDonHangNhaCungCapTheoItemCumPo>(entity =>
        {
            entity.ToTable("OMM_DonHang_NhaCungCapTheoItemCumPO");

            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Item).HasMaxLength(500);
            entity.Property(e => e.Nccid).HasColumnName("NCCId");

            entity.HasOne(d => d.Dh).WithMany(p => p.OmmDonHangNhaCungCapTheoItemCumPos)
                .HasForeignKey(d => d.Dhid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_DonHang_NhaCungCapTheoItemCumPO_OMM_DonHang");

            entity.HasOne(d => d.Ncc).WithMany(p => p.OmmDonHangNhaCungCapTheoItemCumPos)
                .HasForeignKey(d => d.Nccid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_DonHang_NhaCungCapTheoItemCumPO_Lib_NhaCungCap");
        });

        modelBuilder.Entity<OmmDonHangPhienBanDinhMuc>(entity =>
        {
            entity.HasKey(e => e.Dmcid);

            entity.ToTable("OMM_DonHang_PhienBanDinhMuc");

            entity.Property(e => e.Dmcid).HasColumnName("DMCId");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Dh).WithMany(p => p.OmmDonHangPhienBanDinhMucs)
                .HasForeignKey(d => d.Dhid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_DonHang_PhienBanDinhMuc_OMM_DonHang");
        });

        modelBuilder.Entity<OmmDonHangSize>(entity =>
        {
            entity.HasKey(e => e.Sid);

            entity.ToTable("OMM_DonHang_Size");

            entity.HasIndex(e => new { e.Dhid, e.TenSize }, "IX_OMM_DonHang_Size").IsUnique();

            entity.Property(e => e.Sid).HasColumnName("SId");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(200);
            entity.Property(e => e.SidLocal).HasColumnName("SId_Local");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(100);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Dh).WithMany(p => p.OmmDonHangSizes)
                .HasForeignKey(d => d.Dhid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_DonHang_Size_OMM_DonHang");
        });

        modelBuilder.Entity<OmmKeHoachThang>(entity =>
        {
            entity.HasKey(e => e.Khtid);

            entity.ToTable("OMM_KeHoachThang", tb => tb.HasTrigger("CAPNHATNGAYNGHI"));

            entity.Property(e => e.Khtid).HasColumnName("KHTId");
            entity.Property(e => e.ActiveMobile).HasDefaultValue(0);
            entity.Property(e => e.Ctpoid).HasColumnName("CTPOId");
            entity.Property(e => e.DaChiaTacNghiepChiaTo).HasDefaultValue(0);
            entity.Property(e => e.DaDongBoNpl)
                .HasDefaultValue(false)
                .HasColumnName("DaDongBoNPL");
            entity.Property(e => e.DaNhanBangMauGoc).HasComment("Đã nhận bảng màu gốc");
            entity.Property(e => e.GhiChu).HasComment("Ghi chú");
            entity.Property(e => e.IsGoc).HasColumnName("isGoc");
            entity.Property(e => e.IsMayMau)
                .HasComment("Có may mẫu")
                .HasColumnName("isMayMau");
            entity.Property(e => e.LoaiPhanBo).HasDefaultValue(0);
            entity.Property(e => e.Mua)
                .HasMaxLength(500)
                .HasComment("Mùa");
            entity.Property(e => e.NangLucSxchuyen).HasColumnName("NangLucSXChuyen");
            entity.Property(e => e.NgayCatKeHoachBatDau)
                .HasComputedColumnSql("(dateadd(minute,((60)*(24))*( -([SoNgay]+[SoNgayNghiCatBD])),[NgayVaoChuyenKeHoachBatDau]))", false)
                .HasColumnType("datetime");
            entity.Property(e => e.NgayCatKeHoachKetThuc)
                .HasComputedColumnSql("(dateadd(minute,((60)*(24))*(( -([SoNgay]+[SoNgayNghiCatKT]))+[SoNgaySX]/(2)),[NgayVaoChuyenKeHoachBatDau]))", false)
                .HasColumnType("datetime");
            entity.Property(e => e.NgayDongBoThucTe).HasColumnType("datetime");
            entity.Property(e => e.NgayMayKeHoachBatDau)
                .HasComputedColumnSql("(dateadd(minute,((60)*(24))*((1)+[SoNgayNghiMayBD]),[NgayVaoChuyenKeHoachBatDau]))", false)
                .HasColumnType("datetime");
            entity.Property(e => e.NgayMayKeHoachKetThuc)
                .HasComputedColumnSql("(dateadd(minute,((60)*(24))*((([SoNgaySX]+(1))+[SoNgayNghi])+[SoNgayNghiMayKT]),[NgayVaoChuyenKeHoachBatDau]))", false)
                .HasColumnType("datetime");
            entity.Property(e => e.NgayNhapKhoKeHoachBatDau)
                .HasComputedColumnSql("(dateadd(minute,((1)+[SoNgayNghiMayBD])*((60)*(24)),[NgayVaoChuyenKeHoachBatDau]))", false)
                .HasColumnType("datetime");
            entity.Property(e => e.NgayNhapKhoKeHoachKetThuc)
                .HasComputedColumnSql("(dateadd(minute,((60)*(24))*(((([SoNgaySX]+(2))+[SoNgayNghi])+[SoNgayNghiMayKT])+[SoNgayNghiNhapKhoKT]),[NgayVaoChuyenKeHoachBatDau]))", false)
                .HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayVaoChuyenKeHoachBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayVaoChuyenKeHoachKetThuc)
                .HasComputedColumnSql("(dateadd(minute,((60)*(24))*([SoNgaySX]+isnull([SoNgayNghi],(0))),[NgayVaoChuyenKeHoachBatDau]))", false)
                .HasColumnType("datetime");
            entity.Property(e => e.NgayXuatHangHangCuoi).HasColumnType("datetime");
            entity.Property(e => e.NgayXuatHangThucTe).HasComputedColumnSql("(datediff(day,dateadd(minute,((60)*(24))*((([SoNgaySX]+isnull([SoNgayNghi],(0)))+isnull([SoNgayNghiMayKT],(0)))+(2)),[NgayVaoChuyenKeHoachBatDau]),isnull([NgayXuatHangHangCuoi],[NgayXuatHangYeuCau])))", false);
            entity.Property(e => e.NgayXuatHangYeuCau).HasColumnType("datetime");
            entity.Property(e => e.SoLuongTpdaNhap).HasColumnName("SoLuongTPDaNhap");
            entity.Property(e => e.SoNgayNghi).HasDefaultValue(0);
            entity.Property(e => e.SoNgayNghiCatBd)
                .HasDefaultValue(0)
                .HasColumnName("SoNgayNghiCatBD");
            entity.Property(e => e.SoNgayNghiCatKt)
                .HasDefaultValue(0)
                .HasColumnName("SoNgayNghiCatKT");
            entity.Property(e => e.SoNgayNghiMayBd)
                .HasDefaultValue(0)
                .HasColumnName("SoNgayNghiMayBD");
            entity.Property(e => e.SoNgayNghiMayKt)
                .HasDefaultValue(0)
                .HasColumnName("SoNgayNghiMayKT");
            entity.Property(e => e.SoNgayNghiNhapKhoKt)
                .HasDefaultValue(0)
                .HasColumnName("SoNgayNghiNhapKhoKT");
            entity.Property(e => e.SoNgaySx).HasColumnName("SoNgaySX");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TinhTrang).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TrangThai).HasMaxLength(250);

            entity.HasOne(d => d.Chuyen).WithMany(p => p.OmmKeHoachThangs)
                .HasForeignKey(d => d.ChuyenId)
                .HasConstraintName("FK_OMM_KeHoachThang_Lib_CumChuyen");

            entity.HasOne(d => d.Ctpo).WithMany(p => p.OmmKeHoachThangs)
                .HasForeignKey(d => d.Ctpoid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_KeHoachThang_OMM_PO_ChiTiet");
        });

        modelBuilder.Entity<OmmKeHoachThangGiaoUsd>(entity =>
        {
            entity.ToTable("OMM_KeHoachThang_GiaoUSD");

            entity.Property(e => e.GiaTriUsd)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("GiaTriUSD");
            entity.Property(e => e.ThangSanXuat).HasColumnType("datetime");
        });

        modelBuilder.Entity<OmmKeHoachThangSbd>(entity =>
        {
            entity.HasKey(e => e.Skid);

            entity.ToTable("OMM_KeHoachThang_SBD");

            entity.Property(e => e.Skid).HasColumnName("SKId");
            entity.Property(e => e.Khtid).HasColumnName("KHTId");
            entity.Property(e => e.LoaiMau).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenMau).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.ThaoTacNhap).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<OmmKeHoachThangSbdVersion>(entity =>
        {
            entity.HasKey(e => e.SkidVer);

            entity.ToTable("OMM_KeHoachThang_SBD_Version");

            entity.Property(e => e.SkidVer).HasColumnName("SKId_Ver");
            entity.Property(e => e.Khtid).HasColumnName("KHTId");
            entity.Property(e => e.KhtidVer).HasColumnName("KHTId_Ver");
            entity.Property(e => e.LoaiMau).HasMaxLength(50);
            entity.Property(e => e.NgayBanHanh).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiBanHanh).HasMaxLength(500);
            entity.Property(e => e.Skid).HasColumnName("SKId");
            entity.Property(e => e.TenMau).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.ThaoTacNhap).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.KhtidVerNavigation).WithMany(p => p.OmmKeHoachThangSbdVersions)
                .HasForeignKey(d => d.KhtidVer)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_KeHoachThang_SBD_Version_OMM_KeHoachThang_Version");
        });

        modelBuilder.Entity<OmmKeHoachThangVersion>(entity =>
        {
            entity.HasKey(e => e.KhtidVer);

            entity.ToTable("OMM_KeHoachThang_Version");

            entity.Property(e => e.KhtidVer).HasColumnName("KHTId_Ver");
            entity.Property(e => e.Clid).HasColumnName("CLId");
            entity.Property(e => e.DaDongBoNpl).HasColumnName("DaDongBoNPL");
            entity.Property(e => e.DonDatHang).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(500)
                .HasColumnName("DVT");
            entity.Property(e => e.GiaCongNgoai).HasMaxLength(50);
            entity.Property(e => e.IsMayMau).HasColumnName("isMayMau");
            entity.Property(e => e.Khtid).HasColumnName("KHTId");
            entity.Property(e => e.MaChungLoai).HasMaxLength(500);
            entity.Property(e => e.MaGiaCongNgoai).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaKhachHang).HasMaxLength(500);
            entity.Property(e => e.NangLucSxchuyen).HasColumnName("NangLucSXChuyen");
            entity.Property(e => e.NgayBanHanh).HasColumnType("datetime");
            entity.Property(e => e.NgayCatKeHoachBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayCatKeHoachKetThuc).HasColumnType("datetime");
            entity.Property(e => e.NgayDongBoDuKien).HasColumnType("datetime");
            entity.Property(e => e.NgayDongBoThucTeVt).HasColumnName("NgayDongBoThucTeVT");
            entity.Property(e => e.NgayMayKeHoachBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayMayKeHoachKetThuc).HasColumnType("datetime");
            entity.Property(e => e.NgayNhapKhoKeHoachBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayNhapKhoKeHoachKetThuc).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayVaoChuyenKeHoachBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayVaoChuyenKeHoachKetThuc).HasColumnType("datetime");
            entity.Property(e => e.NgayXuatHangHangCuoi).HasColumnType("datetime");
            entity.Property(e => e.NgayXuatHangYeuCau).HasColumnType("datetime");
            entity.Property(e => e.NguoiBanHanh).HasMaxLength(500);
            entity.Property(e => e.Poctid).HasColumnName("POCTId");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Pono)
                .HasMaxLength(500)
                .HasColumnName("PONo");
            entity.Property(e => e.SoLuongKh).HasColumnName("SoLuongKH");
            entity.Property(e => e.SoLuongTpchuaSanXuat).HasColumnName("SoLuongTPChuaSanXuat");
            entity.Property(e => e.SoLuongTpdaNhap).HasColumnName("SoLuongTPDaNhap");
            entity.Property(e => e.SoNgayNghiCatBd).HasColumnName("SoNgayNghiCatBD");
            entity.Property(e => e.SoNgayNghiCatKt).HasColumnName("SoNgayNghiCatKT");
            entity.Property(e => e.SoNgayNghiMayBd).HasColumnName("SoNgayNghiMayBD");
            entity.Property(e => e.SoNgayNghiMayKt).HasColumnName("SoNgayNghiMayKT");
            entity.Property(e => e.SoNgaySx).HasColumnName("SoNgaySX");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenChungLoaiTiengAnh).HasMaxLength(500);
            entity.Property(e => e.TenNgan).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.TienDoCbsx).HasColumnName("TienDoCBSX");
            entity.Property(e => e.TinhTrang).HasMaxLength(500);
            entity.Property(e => e.TrangThai).HasMaxLength(500);

            entity.HasOne(d => d.Kht).WithMany(p => p.OmmKeHoachThangVersions)
                .HasForeignKey(d => d.Khtid)
                .HasConstraintName("FK_OMM_KeHoachThang_Version_OMM_KeHoachThang");
        });

        modelBuilder.Entity<OmmKeHoachThangXuatExcel>(entity =>
        {
            entity.ToTable("OMM_KeHoachThang_XuatExcel");

            entity.Property(e => e.FileName).HasMaxLength(500);
            entity.Property(e => e.LoaiDuLieu).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TieuDeEn)
                .HasMaxLength(500)
                .HasColumnName("TieuDeEN");
            entity.Property(e => e.TieuDeVn)
                .HasMaxLength(500)
                .HasColumnName("TieuDeVN");
        });

        modelBuilder.Entity<OmmLenhCapPhat>(entity =>
        {
            entity.HasKey(e => e.Lcpid);

            entity.ToTable("OMM_LenhCapPhat");

            entity.HasIndex(e => e.SoLcp, "IX_OMM_LenhCapPhat").IsUnique();

            entity.Property(e => e.Lcpid).HasColumnName("LCPId");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoLcp)
                .HasMaxLength(50)
                .HasColumnName("SoLCP");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Dh).WithMany(p => p.OmmLenhCapPhats)
                .HasForeignKey(d => d.Dhid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_LenhCapPhat_OMM_DonHang");
        });

        modelBuilder.Entity<OmmLenhCapPhatChiTiet>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("OMM_LenhCapPhat_ChiTiet");

            entity.Property(e => e.Lcpctid)
                .ValueGeneratedOnAdd()
                .HasColumnName("LCPCTId");
            entity.Property(e => e.Lcpid).HasColumnName("LCPId");
            entity.Property(e => e.MaVatTu).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<OmmLenhDatFilmKeo>(entity =>
        {
            entity.HasKey(e => e.LenhId);

            entity.ToTable("OMM_LenhDatFilmKeo");

            entity.Property(e => e.Cbmh).HasColumnName("CBMH");
            entity.Property(e => e.Cbmhduyet).HasColumnName("CBMHDuyet");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Dvgcid).HasColumnName("DVGCId");
            entity.Property(e => e.HopDongGcid).HasColumnName("HopDongGCId");
            entity.Property(e => e.KtgiamDoc)
                .HasMaxLength(50)
                .HasColumnName("KTGiamDoc");
            entity.Property(e => e.Kttphong)
                .HasMaxLength(50)
                .HasColumnName("KTTPhong");
            entity.Property(e => e.LoaiLenhDieuDong).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhomPo)
                .HasMaxLength(500)
                .HasColumnName("NhomPO");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("MoiTao");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Tphong).HasColumnName("TPhong");
            entity.Property(e => e.TphongDuyet).HasColumnName("TPhongDuyet");
        });

        modelBuilder.Entity<OmmLenhDatFilmKeoChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietId);

            entity.ToTable("OMM_LenhDatFilmKeo_ChiTiet");

            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(100);
            entity.Property(e => e.SoLuongVatTu).HasComputedColumnSql("([DinhMucVien]*[SoLuongSanPham])", false);
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.Lenh).WithMany(p => p.OmmLenhDatFilmKeoChiTiets)
                .HasForeignKey(d => d.LenhId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_LenhDatFilmKeo_ChiTiet_OMM_LenhDatFilmKeo");
        });

        modelBuilder.Entity<OmmLenhDieuDongCatVien>(entity =>
        {
            entity.HasKey(e => e.LenhDieuDongVienId);

            entity.ToTable("OMM_LenhDieuDongCatVien");

            entity.Property(e => e.Cbmh).HasColumnName("CBMH");
            entity.Property(e => e.Cbmhduyet).HasColumnName("CBMHDuyet");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Dvgcid).HasColumnName("DVGCId");
            entity.Property(e => e.HopDongGcid).HasColumnName("HopDongGCId");
            entity.Property(e => e.KtgiamDoc)
                .HasMaxLength(50)
                .HasColumnName("KTGiamDoc");
            entity.Property(e => e.Kttphong)
                .HasMaxLength(50)
                .HasColumnName("KTTPhong");
            entity.Property(e => e.MaChungLoai).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhomPo)
                .HasMaxLength(500)
                .HasColumnName("NhomPO");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("MoiTao");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Tphong).HasColumnName("TPhong");
            entity.Property(e => e.TphongDuyet).HasColumnName("TPhongDuyet");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<OmmLenhDieuDongCatVienChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietId);

            entity.ToTable("OMM_LenhDieuDongCatVien_ChiTiet");

            entity.Property(e => e.CanhSoi).HasMaxLength(50);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(100);
            entity.Property(e => e.Lot)
                .HasMaxLength(500)
                .HasColumnName("LOT");
            entity.Property(e => e.PhanTram).HasDefaultValue(2.0);
            entity.Property(e => e.SoLuongVatTu).HasComputedColumnSql("(([DinhMucVien]*((1)+[PhanTram]/(100)))*[SoLuongSanPham])", false);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.LenhDieuDongVien).WithMany(p => p.OmmLenhDieuDongCatVienChiTiets)
                .HasForeignKey(d => d.LenhDieuDongVienId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_LenhDieuDongCatVien_ChiTiet_OMM_LenhDieuDongCatVien");
        });

        modelBuilder.Entity<OmmPackingList>(entity =>
        {
            entity.HasKey(e => e.Pklid);

            entity.ToTable("OMM_PackingList");

            entity.HasIndex(e => new { e.MaHangPo, e.Gach, e.Khid }, "IX_OMM_PackingList").IsUnique();

            entity.Property(e => e.Pklid).HasColumnName("PKLId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Gach).HasMaxLength(50);
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.MaHangCum).HasMaxLength(250);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(250)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NuocXuat).HasMaxLength(250);
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.PoshipmentDoKim)
                .HasMaxLength(250)
                .HasColumnName("POShipment_DoKim");
            entity.Property(e => e.TenHangHoa).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TrangThai).HasMaxLength(50);
        });

        modelBuilder.Entity<OmmPackingListChiTiet>(entity =>
        {
            entity.HasKey(e => e.Ctpklid);

            entity.ToTable("OMM_PackingList_ChiTiet");

            entity.Property(e => e.Ctpklid).HasColumnName("CTPKLId");
            entity.Property(e => e.Ctns).HasColumnName("CTNS");
            entity.Property(e => e.Gpklid).HasColumnName("GPKLId");
            entity.Property(e => e.KichThuocThung).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Pklid).HasColumnName("PKLId");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Gpkl).WithMany(p => p.OmmPackingListChiTiets)
                .HasForeignKey(d => d.Gpklid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_PackingList_ChiTiet_OMM_PackingList_Group");
        });

        modelBuilder.Entity<OmmPackingListChiTietBarCode>(entity =>
        {
            entity.HasKey(e => e.Bcid).HasName("PK_OMM_PackingList_ChiTiet_BarCode_New");

            entity.ToTable("OMM_PackingList_ChiTiet_BarCode");

            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.DaDanThung).HasDefaultValue(false);
            entity.Property(e => e.Gpklid).HasColumnName("GPKLId");
            entity.Property(e => e.IsCanMau)
                .HasDefaultValue(false)
                .HasColumnName("isCanMau");
            entity.Property(e => e.KhtidMoi).HasColumnName("KHTIdMoi");
            entity.Property(e => e.MaRo).HasMaxLength(50);
            entity.Property(e => e.MaThung).HasMaxLength(50);
            entity.Property(e => e.NgayCapNhatKgMau).HasColumnType("datetime");
            entity.Property(e => e.NgayDanThung).HasColumnType("datetime");
            entity.Property(e => e.NgayMapUcc)
                .HasColumnType("datetime")
                .HasColumnName("NgayMapUCC");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiCapNhatKgMau).HasMaxLength(50);
            entity.Property(e => e.NguoiMapUcc).HasColumnName("NguoiMapUCC");
            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.SoKg).HasDefaultValue(0.0);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiMapUcc)
                .HasMaxLength(250)
                .HasColumnName("TenNguoiMapUCC");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(150);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidMapUcc).HasColumnName("TKIdMapUCC");
            entity.Property(e => e.TongCtns).HasColumnName("TongCTNS");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Xkid).HasColumnName("XKId");

            entity.HasOne(d => d.Gpkl).WithMany(p => p.OmmPackingListChiTietBarCodes)
                .HasForeignKey(d => d.Gpklid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_PackingList_ChiTiet_BarCode_New_OMM_PackingList_Group");
        });

        modelBuilder.Entity<OmmPackingListChiTietBarCode2020>(entity =>
        {
            entity.HasKey(e => e.Bcid);

            entity.ToTable("OMM_PackingList_ChiTiet_BarCode_2020");

            entity.Property(e => e.Bcid)
                .ValueGeneratedNever()
                .HasColumnName("BCId");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.DaDanThung).HasDefaultValue(false);
            entity.Property(e => e.Gpklid).HasColumnName("GPKLId");
            entity.Property(e => e.IsCanMau)
                .HasDefaultValue(false)
                .HasColumnName("isCanMau");
            entity.Property(e => e.MaRo).HasMaxLength(50);
            entity.Property(e => e.NgayDanThung).HasColumnType("datetime");
            entity.Property(e => e.NgayMapUcc)
                .HasColumnType("datetime")
                .HasColumnName("NgayMapUCC");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiMapUcc).HasColumnName("NguoiMapUCC");
            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.SoKg).HasDefaultValue(0.0);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiMapUcc)
                .HasMaxLength(250)
                .HasColumnName("TenNguoiMapUCC");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(150);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidMapUcc).HasColumnName("TKIdMapUCC");
            entity.Property(e => e.TongCtns).HasColumnName("TongCTNS");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Xkid).HasColumnName("XKId");
        });

        modelBuilder.Entity<OmmPackingListChiTietBarCode2021>(entity =>
        {
            entity.HasKey(e => e.Bcid);

            entity.ToTable("OMM_PackingList_ChiTiet_BarCode_2021");

            entity.Property(e => e.Bcid)
                .ValueGeneratedNever()
                .HasColumnName("BCId");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.DaDanThung).HasDefaultValue(false);
            entity.Property(e => e.Gpklid).HasColumnName("GPKLId");
            entity.Property(e => e.IsCanMau)
                .HasDefaultValue(false)
                .HasColumnName("isCanMau");
            entity.Property(e => e.MaRo).HasMaxLength(50);
            entity.Property(e => e.NgayDanThung).HasColumnType("datetime");
            entity.Property(e => e.NgayMapUcc)
                .HasColumnType("datetime")
                .HasColumnName("NgayMapUCC");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiMapUcc).HasColumnName("NguoiMapUCC");
            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.SoKg).HasDefaultValue(0.0);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiMapUcc)
                .HasMaxLength(250)
                .HasColumnName("TenNguoiMapUCC");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(150);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidMapUcc).HasColumnName("TKIdMapUCC");
            entity.Property(e => e.TongCtns).HasColumnName("TongCTNS");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Xkid).HasColumnName("XKId");
        });

        modelBuilder.Entity<OmmPackingListChiTietBarCode2022>(entity =>
        {
            entity.HasKey(e => e.Bcid);

            entity.ToTable("OMM_PackingList_ChiTiet_BarCode_2022");

            entity.Property(e => e.Bcid)
                .ValueGeneratedNever()
                .HasColumnName("BCId");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.DaDanThung).HasDefaultValue(false);
            entity.Property(e => e.Gpklid).HasColumnName("GPKLId");
            entity.Property(e => e.IsCanMau)
                .HasDefaultValue(false)
                .HasColumnName("isCanMau");
            entity.Property(e => e.MaRo).HasMaxLength(50);
            entity.Property(e => e.NgayDanThung).HasColumnType("datetime");
            entity.Property(e => e.NgayMapUcc)
                .HasColumnType("datetime")
                .HasColumnName("NgayMapUCC");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiMapUcc).HasColumnName("NguoiMapUCC");
            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.SoKg).HasDefaultValue(0.0);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiMapUcc)
                .HasMaxLength(250)
                .HasColumnName("TenNguoiMapUCC");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(150);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidMapUcc).HasColumnName("TKIdMapUCC");
            entity.Property(e => e.TongCtns).HasColumnName("TongCTNS");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Xkid).HasColumnName("XKId");
        });

        modelBuilder.Entity<OmmPackingListChiTietBarCodeCurr>(entity =>
        {
            entity.HasKey(e => e.Bcid).HasName("PK_OMM_PackingList_ChiTiet_BarCode");

            entity.ToTable("OMM_PackingList_ChiTiet_BarCode_Curr");

            entity.HasIndex(e => e.Barcode, "IX_OMM_PackingList_ChiTiet_BarCode").IsUnique();

            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.DaDanThung).HasDefaultValue(false);
            entity.Property(e => e.Gpklid).HasColumnName("GPKLId");
            entity.Property(e => e.IsCanMau)
                .HasDefaultValue(false)
                .HasColumnName("isCanMau");
            entity.Property(e => e.KhtidMoi).HasColumnName("KHTIdMoi");
            entity.Property(e => e.MaRo).HasMaxLength(50);
            entity.Property(e => e.NgayDanThung).HasColumnType("datetime");
            entity.Property(e => e.NgayMapUcc)
                .HasColumnType("datetime")
                .HasColumnName("NgayMapUCC");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiMapUcc).HasColumnName("NguoiMapUCC");
            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.SoKg).HasDefaultValue(0.0);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiMapUcc)
                .HasMaxLength(250)
                .HasColumnName("TenNguoiMapUCC");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(150);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidMapUcc).HasColumnName("TKIdMapUCC");
            entity.Property(e => e.TongCtns).HasColumnName("TongCTNS");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Xkid).HasColumnName("XKId");

            entity.HasOne(d => d.Gpkl).WithMany(p => p.OmmPackingListChiTietBarCodeCurrs)
                .HasForeignKey(d => d.Gpklid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_PackingList_ChiTiet_BarCode_OMM_PackingList_Group");
        });

        modelBuilder.Entity<OmmPackingListChiTietBarCodeView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("OMM_PackingList_ChiTiet_BarCode_View");

            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.Bcid).HasColumnName("BCId");
            entity.Property(e => e.Gpklid).HasColumnName("GPKLId");
            entity.Property(e => e.IsCanMau).HasColumnName("isCanMau");
            entity.Property(e => e.MaRo).HasMaxLength(50);
            entity.Property(e => e.NgayDanThung).HasColumnType("datetime");
            entity.Property(e => e.NgayMapUcc)
                .HasColumnType("datetime")
                .HasColumnName("NgayMapUCC");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiMapUcc).HasColumnName("NguoiMapUCC");
            entity.Property(e => e.Nkid).HasColumnName("NKId");
            entity.Property(e => e.PalletXuat).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiMapUcc)
                .HasMaxLength(250)
                .HasColumnName("TenNguoiMapUCC");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(150);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidMapUcc).HasColumnName("TKIdMapUCC");
            entity.Property(e => e.TongCtns).HasColumnName("TongCTNS");
            entity.Property(e => e.Uccno)
                .HasMaxLength(50)
                .HasColumnName("UCCNo");
            entity.Property(e => e.Xkid).HasColumnName("XKId");
        });

        modelBuilder.Entity<OmmPackingListGroup>(entity =>
        {
            entity.HasKey(e => e.Gpklid);

            entity.ToTable("OMM_PackingList_Group");

            entity.Property(e => e.Gpklid).HasColumnName("GPKLId");
            entity.Property(e => e.Gw).HasColumnName("GW");
            entity.Property(e => e.KichThuocThung).HasMaxLength(50);
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Nw).HasColumnName("NW");
            entity.Property(e => e.Pklid).HasColumnName("PKLId");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Pkl).WithMany(p => p.OmmPackingListGroups)
                .HasForeignKey(d => d.Pklid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_PackingList_Group_OMM_PackingList");
        });

        modelBuilder.Entity<OmmPo>(entity =>
        {
            entity.HasKey(e => e.Poid);

            entity.ToTable("OMM_PO", tb => tb.HasTrigger("CapNhatNgayXuatHangDuKien"));

            entity.HasIndex(e => new { e.Dhid, e.NhomPo, e.Poid }, "IX_OMM_PO").IsDescending(true, false, true);

            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Care).HasMaxLength(250);
            entity.Property(e => e.Dan).HasMaxLength(250);
            entity.Property(e => e.DauCach).HasMaxLength(50);
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.DonDatHang).HasMaxLength(500);
            entity.Property(e => e.DungSaiPhanBo).HasDefaultValue(30);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Ghach).HasMaxLength(250);
            entity.Property(e => e.GiaCongNgoai).HasMaxLength(500);
            entity.Property(e => e.IsHachToan)
                .HasDefaultValue(false)
                .HasColumnName("isHachToan");
            entity.Property(e => e.IsMoKhoaMau).HasColumnName("isMoKhoaMau");
            entity.Property(e => e.IsSanXuatXong).HasColumnName("isSanXuatXong");
            entity.Property(e => e.KhoaBdm).HasColumnName("KhoaBDM");
            entity.Property(e => e.KhoaSbd).HasColumnName("KhoaSBD");
            entity.Property(e => e.KhoaSbdNuocXuatCat)
                .HasDefaultValue(false)
                .HasColumnName("KhoaSBD_NuocXuatCat");
            entity.Property(e => e.KhoaSbdNuocXuatGoc)
                .HasDefaultValue(false)
                .HasColumnName("KhoaSBD_NuocXuatGoc");
            entity.Property(e => e.KhoaSbdgoc).HasColumnName("KhoaSBDGoc");
            entity.Property(e => e.Kich).HasMaxLength(250);
            entity.Property(e => e.LoaiMau).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(250)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaMau).HasMaxLength(500);
            entity.Property(e => e.MaMauGoc).HasMaxLength(500);
            entity.Property(e => e.Mua).HasMaxLength(250);
            entity.Property(e => e.NgayChuanBiSx)
                .HasColumnType("datetime")
                .HasColumnName("NgayChuanBiSX");
            entity.Property(e => e.NgayHachToan).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgonNgu).HasMaxLength(500);
            entity.Property(e => e.NhaMay).HasMaxLength(250);
            entity.Property(e => e.NhomPo)
                .HasMaxLength(150)
                .HasColumnName("NhomPO");
            entity.Property(e => e.NuocXuat).HasMaxLength(500);
            entity.Property(e => e.PoidLocal).HasColumnName("POId_Local");
            entity.Property(e => e.Pono)
                .HasMaxLength(250)
                .HasColumnName("PONo");
            entity.Property(e => e.SoHopDong).HasMaxLength(250);
            entity.Property(e => e.SoLuongKh).HasColumnName("SoLuongKH");
            entity.Property(e => e.SoLuongSbd).HasColumnName("SoLuongSBD");
            entity.Property(e => e.SoLuongTpdaNhap).HasColumnName("SoLuongTPDaNhap");
            entity.Property(e => e.Style).HasMaxLength(300);
            entity.Property(e => e.TenNguoiHachToan).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenTienTo).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TrangThai).HasMaxLength(150);
        });

        modelBuilder.Entity<OmmPoBangDinhMuc>(entity =>
        {
            entity.HasKey(e => e.Pdmid);

            entity.ToTable("OMM_PO_BangDinhMuc");

            entity.HasIndex(e => new { e.Poid, e.Poctid, e.Vtcid, e.Vtid }, "IX_OMM_PO_BangDinhMuc").IsDescending();

            entity.HasIndex(e => new { e.MaMau, e.MaChungLoai, e.Item }, "IX_OMM_PO_BangDinhMuc_1");

            entity.Property(e => e.Pdmid).HasColumnName("PDMId");
            entity.Property(e => e.Care).HasMaxLength(250);
            entity.Property(e => e.ContentNpl)
                .HasMaxLength(250)
                .HasColumnName("ContentNPL");
            entity.Property(e => e.DienGiai).HasMaxLength(2000);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.IsCheckDinhMuc).HasColumnName("isCheckDinhMuc");
            entity.Property(e => e.IsCheckPhoiChi).HasColumnName("isCheckPhoiChi");
            entity.Property(e => e.IsCheckPhoiMau).HasColumnName("isCheckPhoiMau");
            entity.Property(e => e.IsCheckViTri).HasColumnName("isCheckViTri");
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.KhoVatTu).HasMaxLength(250);
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(250)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.MaChungLoai).HasMaxLength(150);
            entity.Property(e => e.MaHq)
                .HasMaxLength(250)
                .HasColumnName("MaHQ");
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(250);
            entity.Property(e => e.NgayDongBoDuKien).HasColumnType("datetime");
            entity.Property(e => e.NgayDongBoThucTe).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgonNgu).HasMaxLength(250);
            entity.Property(e => e.PhanTramTh).HasColumnName("PhanTramTH");
            entity.Property(e => e.PhoiSize).HasMaxLength(250);
            entity.Property(e => e.Poctid).HasColumnName("POCTId");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.QuyCach).HasMaxLength(500);
            entity.Property(e => e.Size).HasMaxLength(250);
            entity.Property(e => e.SoPhienBanBanHanh).HasMaxLength(50);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.ThanhPhan).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TongThcoPhanTram).HasColumnName("TongTHCoPhanTram");
            entity.Property(e => e.Vtcid).HasColumnName("VTCId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<OmmPoBangDinhMucBangMauCheck>(entity =>
        {
            entity.HasKey(e => e.BangMauCheckId);

            entity.ToTable("OMM_PO_BangDinhMuc_BangMauCheck");

            entity.Property(e => e.Care).HasMaxLength(250);
            entity.Property(e => e.ContentNpl)
                .HasMaxLength(250)
                .HasColumnName("ContentNPL");
            entity.Property(e => e.DienGiai).HasMaxLength(2000);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.KhoVatTu).HasMaxLength(250);
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(250)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.MaChungLoai).HasMaxLength(150);
            entity.Property(e => e.MaHq)
                .HasMaxLength(250)
                .HasColumnName("MaHQ");
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(250);
            entity.Property(e => e.NgayDongBoDuKien).HasColumnType("datetime");
            entity.Property(e => e.NgayDongBoThucTe).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgonNgu).HasMaxLength(250);
            entity.Property(e => e.PhanTramTh).HasColumnName("PhanTramTH");
            entity.Property(e => e.Poctid).HasColumnName("POCTId");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.QuyCach).HasMaxLength(500);
            entity.Property(e => e.Size).HasMaxLength(250);
            entity.Property(e => e.SoPhienBanBanHanh).HasMaxLength(50);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.ThanhPhan).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TongThcoPhanTram).HasColumnName("TongTHCoPhanTram");
            entity.Property(e => e.Vtcid).HasColumnName("VTCId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<OmmPoBangDinhMucChi>(entity =>
        {
            entity.ToTable("OMM_PO_BangDinhMuc_Chi");

            entity.Property(e => e.Ctpoid).HasColumnName("CTPOId");
            entity.Property(e => e.Nplcha).HasColumnName("NPLCha");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.VtidChi).HasColumnName("VTId_Chi");
            entity.Property(e => e.VtidNpl).HasColumnName("VTIdNPL");
        });

        modelBuilder.Entity<OmmPoBangDinhMucChiMauSanPham>(entity =>
        {
            entity.ToTable("OMM_PO_BangDinhMuc_Chi_MauSanPham");

            entity.Property(e => e.MauSanPham).HasMaxLength(500);
        });

        modelBuilder.Entity<OmmPoBangDinhMucChiTiet>(entity =>
        {
            entity.HasKey(e => e.Dmct);

            entity.ToTable("OMM_PO_BangDinhMuc_ChiTiet");

            entity.Property(e => e.Dmct).HasColumnName("DMCT");
            entity.Property(e => e.Ctpoid).HasColumnName("CTPOId");
            entity.Property(e => e.DmctLocal).HasColumnName("DMCT_Local");
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.KhongTinhDm).HasColumnName("KhongTinhDM");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(150);
            entity.Property(e => e.MauSanPham).HasMaxLength(500);
            entity.Property(e => e.NhaMay).HasMaxLength(150);
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Sttsize).HasColumnName("STTSize");
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.TongCong).HasComputedColumnSql("(case when [KhongTinhDM]=(1) then (0) else case when [SoLop]=(0) then ((([DinhMucSoDo]*[SanLuong])*[PhanTram])/[TiLe])/[QuyDoi] else ((([DinhMucSoDo]*[SoLop])*[PhanTram])*[TiLe])/[QuyDoi] end end)", false);
        });

        modelBuilder.Entity<OmmPoBangDinhMucThayDoiDinhMuc>(entity =>
        {
            entity.ToTable("OMM_PO_BangDinhMuc_ThayDoiDinhMuc");

            entity.Property(e => e.Ctlcpid).HasColumnName("CTLCPId");
            entity.Property(e => e.Lcpid).HasColumnName("LCPId");
            entity.Property(e => e.NgayDuyet).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayTrinhDuyet).HasColumnType("datetime");
            entity.Property(e => e.Pdmid).HasColumnName("PDMId");
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
            entity.Property(e => e.TenNguoiDuyet).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.TkidNguoiDuyet).HasColumnName("TKIdNguoiDuyet");
            entity.Property(e => e.TkidNguoiTao).HasColumnName("TKIdNguoiTao");
            entity.Property(e => e.Vtid).HasColumnName("VTID");
        });

        modelBuilder.Entity<OmmPoChiTiet>(entity =>
        {
            entity.HasKey(e => e.Poctid);

            entity.ToTable("OMM_PO_ChiTiet");

            entity.Property(e => e.Poctid).HasColumnName("POCTId");
            entity.Property(e => e.Clid).HasColumnName("CLId");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.NgayChuanBiSx)
                .HasColumnType("datetime")
                .HasColumnName("NgayChuanBiSX");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(250);
            entity.Property(e => e.PoctidLocal).HasColumnName("POCTId_Local");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.SoHopDong).HasMaxLength(250);
            entity.Property(e => e.SoLuongKh).HasColumnName("SoLuongKH");
            entity.Property(e => e.SoLuongSbd).HasColumnName("SoLuongSBD");
            entity.Property(e => e.SoLuongTpdaNhap).HasColumnName("SoLuongTPDaNhap");
            entity.Property(e => e.TenChungLoaiTiengAnh).HasMaxLength(2000);
            entity.Property(e => e.TenChungLoaiTiengViet).HasMaxLength(2000);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<OmmPoChiTietSizeBreakDown>(entity =>
        {
            entity.HasKey(e => e.SbdchiTietId);

            entity.ToTable("OMM_PO_ChiTiet_SizeBreakDown");

            entity.Property(e => e.SbdchiTietId).HasColumnName("SBDChiTietId");
            entity.Property(e => e.LoaiMau).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Poctid).HasColumnName("POCTId");
            entity.Property(e => e.TenMau).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Poct).WithMany(p => p.OmmPoChiTietSizeBreakDowns)
                .HasForeignKey(d => d.Poctid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_OMM_PO_ChiTiet_SizeBreakDown_OMM_PO_ChiTiet");
        });

        modelBuilder.Entity<OmmPoChuanBiSanXuat>(entity =>
        {
            entity.HasKey(e => e.Pobid);

            entity.ToTable("OMM_PO_ChuanBiSanXuat");

            entity.Property(e => e.Pobid).HasColumnName("POBId");
            entity.Property(e => e.Bcbid).HasColumnName("BCBId");
            entity.Property(e => e.Khtid).HasColumnName("KHTId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.PhanTramHt).HasColumnName("PhanTramHT");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.TenBuoc).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<OmmPoChuanBiSanXuatCt>(entity =>
        {
            entity.HasKey(e => e.Pobctid);

            entity.ToTable("OMM_PO_ChuanBiSanXuatCT");

            entity.Property(e => e.Pobctid).HasColumnName("POBCTId");
            entity.Property(e => e.Ctbid).HasColumnName("CTBId");
            entity.Property(e => e.NgayHoanThanh).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Pobid).HasColumnName("POBId");
            entity.Property(e => e.TenBuocCt)
                .HasMaxLength(250)
                .HasColumnName("TenBuocCT");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<OmmPoSize>(entity =>
        {
            entity.HasKey(e => e.Sid);

            entity.ToTable("OMM_PO_Size");

            entity.Property(e => e.Sid).HasColumnName("SId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(100);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<OmmPoSizeBreakDown>(entity =>
        {
            entity.HasKey(e => e.Sbdid);

            entity.ToTable("OMM_PO_SizeBreakDown");

            entity.HasIndex(e => new { e.TenSize, e.Poid, e.LoaiMau, e.TenMau }, "IX_OMM_PO_SizeBreakDown").IsUnique();

            entity.Property(e => e.Sbdid).HasColumnName("SBDId");
            entity.Property(e => e.CodeMau).HasMaxLength(250);
            entity.Property(e => e.Dan).HasMaxLength(50);
            entity.Property(e => e.Gach).HasMaxLength(50);
            entity.Property(e => e.LoaiMau).HasMaxLength(50);
            entity.Property(e => e.MauSo).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Popkl)
                .HasMaxLength(250)
                .HasColumnName("POPKL");
            entity.Property(e => e.TenMau).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<OmmPoSizeBreakDownGoc>(entity =>
        {
            entity.HasKey(e => e.Sbdid);

            entity.ToTable("OMM_PO_SizeBreakDown_Goc");

            entity.Property(e => e.Sbdid).HasColumnName("SBDId");
            entity.Property(e => e.CodeMau).HasMaxLength(250);
            entity.Property(e => e.Dan).HasMaxLength(250);
            entity.Property(e => e.Gach).HasMaxLength(250);
            entity.Property(e => e.LoaiMau).HasMaxLength(50);
            entity.Property(e => e.MauSo).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Popkl)
                .HasMaxLength(250)
                .HasColumnName("POPKL");
            entity.Property(e => e.TenMau).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<OmmPoSizeBreakDownGopSanLuong>(entity =>
        {
            entity.ToTable("OMM_PO_SizeBreakDown_GopSanLuong");

            entity.HasIndex(e => new { e.Poid, e.MauSanPham, e.MaGhepVatTu }, "IX_OMM_PO_SizeBreakDown_GopSanLuong").IsUnique();

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.MaGhepVatTu).HasMaxLength(150);
            entity.Property(e => e.MauGop).HasMaxLength(500);
            entity.Property(e => e.MauSanPham).HasMaxLength(250);
            entity.Property(e => e.NhomHachToan).HasMaxLength(500);
            entity.Property(e => e.Pogop)
                .HasMaxLength(500)
                .HasColumnName("POGop");
            entity.Property(e => e.Poid).HasColumnName("POId");
        });

        modelBuilder.Entity<OmmPoSizeBreakDownGopSoDo>(entity =>
        {
            entity.ToTable("OMM_PO_SizeBreakDown_GopSoDo");

            entity.Property(e => e.MaChungLoai).HasMaxLength(250);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(500);
            entity.Property(e => e.MauSanPhamGoc).HasMaxLength(500);
            entity.Property(e => e.MauSanPhamGopVao).HasMaxLength(500);
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Poids).HasColumnName("POIds");
            entity.Property(e => e.SoDoGoc).HasMaxLength(250);
            entity.Property(e => e.SoDoGopVao).HasMaxLength(250);
            entity.Property(e => e.ThoiGian).HasColumnType("datetime");
        });

        modelBuilder.Entity<OmmPoSizeBreakDownNuocXuatCat>(entity =>
        {
            entity.HasKey(e => e.Sbdid);

            entity.ToTable("OMM_PO_SizeBreakDown_NuocXuat_Cat");

            entity.Property(e => e.Sbdid).HasColumnName("SBDId");
            entity.Property(e => e.LoaiMau).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.TenMau).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<OmmPoSizeBreakDownNuocXuatGoc>(entity =>
        {
            entity.HasKey(e => e.Sbdid);

            entity.ToTable("OMM_PO_SizeBreakDown_NuocXuat_Goc");

            entity.Property(e => e.Sbdid).HasColumnName("SBDId");
            entity.Property(e => e.LoaiMau).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.TenMau).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<OmmPoSizeGoc>(entity =>
        {
            entity.HasKey(e => e.Tsid);

            entity.ToTable("OMM_PO_Size_Goc");

            entity.Property(e => e.Tsid).HasColumnName("TSId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.TenSize).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<PhieuKiemChatLuongTraiVaiCatDetail>(entity =>
        {
            entity.ToTable("PhieuKiemChatLuongTraiVaiCat_Detail");

            entity.Property(e => e.ChiTietKiem).HasMaxLength(250);
            entity.Property(e => e.DauBam).HasMaxLength(250);
            entity.Property(e => e.DoBangPhan).HasMaxLength(250);
            entity.Property(e => e.HinhVaiMau).HasMaxLength(500);
            entity.Property(e => e.Item).HasMaxLength(250);
            entity.Property(e => e.LaCuoi).HasMaxLength(250);
            entity.Property(e => e.LaDau).HasMaxLength(250);
            entity.Property(e => e.LaGiua).HasMaxLength(250);
            entity.Property(e => e.LoangMau).HasMaxLength(250);
            entity.Property(e => e.Loi).HasMaxLength(250);
            entity.Property(e => e.Mau).HasMaxLength(250);
        });

        modelBuilder.Entity<PhieuKiemChatLuongTraiVaiCatMaster>(entity =>
        {
            entity.ToTable("PhieuKiemChatLuongTraiVaiCat_Master");

            entity.Property(e => e.HuongTraiVai).HasMaxLength(250);
            entity.Property(e => e.NgayCat).HasColumnType("datetime");
            entity.Property(e => e.NgayKiemTra).HasColumnType("datetime");
            entity.Property(e => e.NguoiKiemTra).HasMaxLength(250);
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
        });

        modelBuilder.Entity<QmDoKhoVai>(entity =>
        {
            entity.HasKey(e => e.KhoId);

            entity.ToTable("QM_DoKhoVai");

            entity.HasIndex(e => new { e.Ctid, e.ViTri }, "IX_QM_DoKhoVai").IsUnique();

            entity.Property(e => e.Ctid).HasColumnName("CTId");
            entity.Property(e => e.KhoCm).HasColumnName("KhoCM");
            entity.Property(e => e.KhoIdLocal).HasColumnName("KhoId_Local");
            entity.Property(e => e.KhoIn).HasColumnName("KhoIN");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(150);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.ViTri).HasMaxLength(250);

            entity.HasOne(d => d.Ct).WithMany(p => p.QmDoKhoVais)
                .HasForeignKey(d => d.Ctid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_QM_DoKhoVai_QM_PhieuKiemVai_CayVai");
        });

        modelBuilder.Entity<QmHinhAnh>(entity =>
        {
            entity.HasKey(e => e.Haid).HasName("PK_Lib_HinhAnh");

            entity.ToTable("QM_HinhAnh");

            entity.Property(e => e.Haid).HasColumnName("HAId");
            entity.Property(e => e.Ctlid).HasColumnName("CTLId");
            entity.Property(e => e.HinhAnh).HasColumnType("image");
            entity.Property(e => e.IsShow).HasColumnName("isShow");
            entity.Property(e => e.LoaiFile).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<QmPhieuKiemVai>(entity =>
        {
            entity.HasKey(e => e.Pkvid);

            entity.ToTable("QM_PhieuKiemVai");

            entity.HasIndex(e => new { e.SoPhieuKiem, e.Dhid, e.CumPo, e.Nccid, e.Khid, e.Clid, e.Item }, "IX_QM_PhieuKiemVai")
                .IsUnique()
                .IsDescending(false, true, false, true, true, true, false);

            entity.Property(e => e.Pkvid).HasColumnName("PKVId");
            entity.Property(e => e.ChungLoai).HasMaxLength(50);
            entity.Property(e => e.ChungTu).HasMaxLength(250);
            entity.Property(e => e.Clid).HasColumnName("CLId");
            entity.Property(e => e.CumPo)
                .HasMaxLength(50)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Item).HasMaxLength(250);
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.Nccid).HasColumnName("NCCId");
            entity.Property(e => e.NgayKiemVai).HasColumnType("datetime");
            entity.Property(e => e.NgayNhanVai).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(150);
            entity.Property(e => e.NhanVienKiem).HasMaxLength(500);
            entity.Property(e => e.PkvidLocal).HasColumnName("PKVId_Local");
            entity.Property(e => e.SoLuongKiem).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SoLuongNhan).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SoPhieuKiem).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TrangThai).HasMaxLength(150);

            entity.HasOne(d => d.Kh).WithMany(p => p.QmPhieuKiemVais)
                .HasForeignKey(d => d.Khid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_QM_PhieuKiemVai_Lib_KhachHang");
        });

        modelBuilder.Entity<QmPhieuKiemVaiCayChiTiet>(entity =>
        {
            entity.HasKey(e => e.Ctlid);

            entity.ToTable("QM_PhieuKiemVai_Cay_ChiTiet");

            entity.HasIndex(e => new { e.Ctid, e.MaLoi, e.NgayTao }, "IX_QM_PhieuKiemVai_Cay_ChiTiet").IsDescending(true, false, false);

            entity.Property(e => e.Ctlid).HasColumnName("CTLId");
            entity.Property(e => e.Ctid).HasColumnName("CTId");
            entity.Property(e => e.CtlidLocal).HasColumnName("CTLId_Local");
            entity.Property(e => e.Lid).HasColumnName("LId");
            entity.Property(e => e.MaLoi).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(150);
            entity.Property(e => e.TenLoi).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.ViTriKiem).HasMaxLength(500);

            entity.HasOne(d => d.Ct).WithMany(p => p.QmPhieuKiemVaiCayChiTiets)
                .HasForeignKey(d => d.Ctid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_QM_PhieuKiemVai_Cay_ChiTiet_QM_PhieuKiemVai_CayVai");

            entity.HasOne(d => d.LidNavigation).WithMany(p => p.QmPhieuKiemVaiCayChiTiets)
                .HasForeignKey(d => d.Lid)
                .HasConstraintName("FK_QM_PhieuKiemVai_Cay_ChiTiet_Lib_DSLoi_KiemVai");
        });

        modelBuilder.Entity<QmPhieuKiemVaiCayVai>(entity =>
        {
            entity.HasKey(e => e.Ctid);

            entity.ToTable("QM_PhieuKiemVai_CayVai");

            entity.HasIndex(e => new { e.CayId, e.Pkvid, e.Vtid }, "IX_QM_PhieuKiemVai_CayVai").IsDescending();

            entity.Property(e => e.Ctid).HasColumnName("CTId");
            entity.Property(e => e.ChungTu).HasMaxLength(500);
            entity.Property(e => e.CtidLocal).HasColumnName("CTId_Local");
            entity.Property(e => e.KhoVaiTenTem).HasMaxLength(50);
            entity.Property(e => e.KhoVaiThucTe).HasMaxLength(50);
            entity.Property(e => e.Lot).HasMaxLength(500);
            entity.Property(e => e.MaCayVai).HasMaxLength(50);
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.MaNpl)
                .HasMaxLength(50)
                .HasColumnName("MaNPL");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(150);
            entity.Property(e => e.Pkvid).HasColumnName("PKVId");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.TenNpl).HasColumnName("TenNPL");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.Pkv).WithMany(p => p.QmPhieuKiemVaiCayVais)
                .HasForeignKey(d => d.Pkvid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_QM_PhieuKiemVai_CayVai_QM_PhieuKiemVai");
        });

        modelBuilder.Entity<QmPhieuKiemVaiChiTietCachTinhLoi>(entity =>
        {
            entity.ToTable("QM_PhieuKiemVai_ChiTiet_CachTinhLoi");

            entity.Property(e => e.TenLoi).HasMaxLength(500);
            entity.Property(e => e.ViTri).HasMaxLength(500);
        });

        modelBuilder.Entity<RdBangTinhDinhMucPhuLieuChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietId);

            entity.ToTable("RD_BangTinhDinhMucPhuLieu_ChiTiet");

            entity.Property(e => e.ChieuDaiChiTietCoPhanTram).HasComputedColumnSql("(round([ChieuDaiChiTiet]*[PhanTramCoRut],(2)))", false);
            entity.Property(e => e.DinhMucThucTe).HasComputedColumnSql("(round(([SoLuongChiTiet]*[ChieuDaiChiTiet])*[PhanTramCoRut],(2)))", false);
            entity.Property(e => e.Dvt)
                .HasMaxLength(500)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(500);
            entity.Property(e => e.MaChungLoai).HasMaxLength(500);
            entity.Property(e => e.QuiCach).HasMaxLength(500);
            entity.Property(e => e.QuyDoiMrt)
                .HasComputedColumnSql("(round(case when [DVT]='MTR' then (([SoLuongChiTiet]*[ChieuDaiChiTiet])*[PhanTramCoRut])/(100) when [DVT]='YDS' then ((([SoLuongChiTiet]*[ChieuDaiChiTiet])*[PhanTramCoRut])/(100))/(0.9144) when [DVT]='GRS' then (([SoLuongChiTiet]*[ChieuDaiChiTiet])*[PhanTramCoRut])/(((144)*(0.9144))*(100)) else ([SoLuongChiTiet]*[ChieuDaiChiTiet])*[PhanTramCoRut] end,(3)))", false)
                .HasColumnName("QuyDoiMRT");
            entity.Property(e => e.Size).HasMaxLength(500);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.ViTriSuDung).HasMaxLength(500);

            entity.HasOne(d => d.Phieu).WithMany(p => p.RdBangTinhDinhMucPhuLieuChiTiets)
                .HasForeignKey(d => d.PhieuId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_RD_BangTinhDinhMucPhuLieu_ChiTiet_RD_PhieuTinhDinhMucPhuLieu");
        });

        modelBuilder.Entity<RdBangmauFile>(entity =>
        {
            entity.HasKey(e => e.BangMauId);

            entity.ToTable("RD_BANGMAU_FILE");

            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.LoaiBangMau).HasMaxLength(500);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoPhieu).HasMaxLength(500);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
        });

        modelBuilder.Entity<RdChiTietPhieuDieuTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietPhieuDieuTietId);

            entity.ToTable("RD_ChiTietPhieuDieuTiet");

            entity.Property(e => e.ChiTietKiemBtp)
                .HasMaxLength(150)
                .HasColumnName("ChiTietKiemBTP");
            entity.Property(e => e.ChiTietPhieuDieuTietIdLocal).HasColumnName("ChiTietPhieuDieuTietId_Local");
            entity.Property(e => e.CumCatVien).HasMaxLength(250);
            entity.Property(e => e.CumChiTiet).HasMaxLength(250);
            entity.Property(e => e.IsCatVien)
                .HasDefaultValue(false)
                .HasColumnName("isCatVien");
            entity.Property(e => e.IsGiaCongNgoai).HasColumnName("isGiaCongNgoai");
            entity.Property(e => e.IsXaVai).HasColumnName("isXaVai");
            entity.Property(e => e.Item).HasMaxLength(100);
            entity.Property(e => e.KiHieu).HasMaxLength(50);
            entity.Property(e => e.MaChungLoaiTp)
                .HasMaxLength(50)
                .HasColumnName("MaChungLoaiTP");
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(500);
            entity.Property(e => e.NhaMay).HasMaxLength(150);
            entity.Property(e => e.QuyCach).HasMaxLength(250);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenChiTiet).HasMaxLength(500);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.PhieuDieuTiet).WithMany(p => p.RdChiTietPhieuDieuTiets)
                .HasForeignKey(d => d.PhieuDieuTietId)
                .HasConstraintName("FK_RD_ChiTietPhieuDieuTiet_RD_PhieuDieuTiet");
        });

        modelBuilder.Entity<RdChiTietPhieuDinhMucVien>(entity =>
        {
            entity.HasKey(e => e.ChiTietDinhMucVienId);

            entity.ToTable("RD_ChiTietPhieuDinhMucVien");

            entity.Property(e => e.CanhSoi).HasMaxLength(50);
            entity.Property(e => e.CongDauRaVao5cm).HasComputedColumnSql("([ChieuDaiChiTiet]+[DauRaVao])", false);
            entity.Property(e => e.DauRaVao).HasDefaultValue(5.0);
            entity.Property(e => e.Item).HasMaxLength(100);
            entity.Property(e => e.KhongSuDungMoiNoiValueLonHon)
                .HasComputedColumnSql("(case when [CanhSoi]=N'Xéo' then CONVERT([real],[KhoVai]-(12))/[ToBan] else CONVERT([real],[KhoVai]-(6))/[ToBan] end)", false)
                .HasColumnName("KhongSuDungMoiNoi_ValueLonHon");
            entity.Property(e => e.KhongSuDungMoiNoiValueNhoHon)
                .HasComputedColumnSql("(((CONVERT([real],[TB])/case when [CanhSoi]=N'Xéo' then CONVERT([real],[KhoVai]-(12))/[ToBan] else CONVERT([real],[KhoVai]-(6))/[ToBan] end)/(100))/(0.9144))", false)
                .HasColumnName("KhongSuDungMoiNoi_ValueNhoHon");
            entity.Property(e => e.QuiCach)
                .HasMaxLength(138)
                .HasComputedColumnSql("((isnull(N'Canh sợi '+[CanhSoi],N'')+isnull((N', To bản '+CONVERT([nvarchar](50),[ToBan]))+N' cm',N''))+isnull(case when [SuDungMoiNoi]=(1) then N', Sử dụng mối nối' else '' end,N''))", false);
            entity.Property(e => e.Size).HasMaxLength(50);
            entity.Property(e => e.SizeBq)
                .HasMaxLength(50)
                .HasColumnName("SizeBQ");
            entity.Property(e => e.SuDungMoiNoiValue)
                .HasComputedColumnSql("(case when [SuDungMoiNoi]=(1) then ([ChieuDaiChiTiet]+[DauRaVao])*[SoLuong]  end)", false)
                .HasColumnName("SuDungMoiNoi_Value");
            entity.Property(e => e.Tb).HasColumnName("TB");
            entity.Property(e => e.TenChiTiet).HasMaxLength(500);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.TongChieuDaicm).HasComputedColumnSql("(([ChieuDaiChiTiet]+(5))*[SoLuong])", false);
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.PhieuDinhMucVien).WithMany(p => p.RdChiTietPhieuDinhMucViens)
                .HasForeignKey(d => d.PhieuDinhMucVienId)
                .HasConstraintName("FK_RD_ChiTietPhieuDinhMucVien_RD_PhieuDinhMucVien");
        });

        modelBuilder.Entity<RdChiTietPhieuYeuCauThietBi>(entity =>
        {
            entity.HasKey(e => e.Cttbid);

            entity.ToTable("RD_ChiTietPhieuYeuCauThietBi");

            entity.Property(e => e.Cttbid).HasColumnName("CTTBId");
            entity.Property(e => e.GhiChu).HasMaxLength(250);
            entity.Property(e => e.GiamSl).HasColumnName("GiamSL");
            entity.Property(e => e.HienTrang).HasMaxLength(50);
            entity.Property(e => e.MaMay).HasMaxLength(250);
            entity.Property(e => e.Pycid).HasColumnName("PYCId");
            entity.Property(e => e.QuiCach).HasMaxLength(50);
            entity.Property(e => e.QuiCachCongCu).HasMaxLength(250);
            entity.Property(e => e.Slcan).HasColumnName("SLCan");
            entity.Property(e => e.TangSl).HasColumnName("TangSL");
            entity.Property(e => e.TenCongCu).HasMaxLength(250);
            entity.Property(e => e.TenMay).HasMaxLength(250);
            entity.Property(e => e.TongSlkim).HasColumnName("TongSLKim");
            entity.Property(e => e.ViTri).HasMaxLength(50);
        });

        modelBuilder.Entity<RdChiTietQuiTrinhCongNghe>(entity =>
        {
            entity.HasKey(e => e.ChiTietQtid);

            entity.ToTable("RD_ChiTietQuiTrinhCongNghe");

            entity.Property(e => e.ChiTietQtid).HasColumnName("ChiTietQTId");
            entity.Property(e => e.MaCd)
                .HasMaxLength(50)
                .HasColumnName("MaCD");
            entity.Property(e => e.MaLoaiMay).HasMaxLength(50);
            entity.Property(e => e.Qtid).HasColumnName("QTId");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenCongDoan).HasMaxLength(500);
            entity.Property(e => e.TenLoaiMay).HasMaxLength(500);

            entity.HasOne(d => d.Qt).WithMany(p => p.RdChiTietQuiTrinhCongNghes)
                .HasForeignKey(d => d.Qtid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_RD_ChiTietQuiTrinhCongNghe_RD_QuiTrinhCongNghe");
        });

        modelBuilder.Entity<RdPhieuDatThietBi>(entity =>
        {
            entity.HasKey(e => e.Pycid);

            entity.ToTable("RD_PhieuDatThietBi");

            entity.Property(e => e.Pycid).HasColumnName("PYCId");
            entity.Property(e => e.Chuyen).HasMaxLength(50);
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.DonHang).HasMaxLength(250);
            entity.Property(e => e.MaPhieu).HasMaxLength(250);
            entity.Property(e => e.NgayDat).HasColumnType("datetime");
            entity.Property(e => e.NgayGiao).HasColumnType("datetime");
            entity.Property(e => e.NgayTaoPhieu).HasColumnType("datetime");
            entity.Property(e => e.NgayTra).HasColumnType("datetime");
            entity.Property(e => e.NguoiTao).HasMaxLength(250);
            entity.Property(e => e.Qtid).HasColumnName("QTId");
        });

        modelBuilder.Entity<RdPhieuDieuTiet>(entity =>
        {
            entity.HasKey(e => e.PhieuDieuTietId);

            entity.ToTable("RD_PhieuDieuTiet");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.MaHang).HasMaxLength(100);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhaMay).HasMaxLength(150);
            entity.Property(e => e.PhieuDieuTietIdLocal).HasColumnName("PhieuDieuTietId_Local");
            entity.Property(e => e.Rap).HasMaxLength(100);
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(100);
            entity.Property(e => e.TinhTrang).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<RdPhieuDinhMucChi>(entity =>
        {
            entity.HasKey(e => e.PhieuId);

            entity.ToTable("RD_PhieuDinhMucChi");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.KhachHang).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.NgayBanHanh).HasColumnType("datetime");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiBanHanh).HasMaxLength(500);
            entity.Property(e => e.NguoiTao).HasMaxLength(500);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("Mới Tạo");
        });

        modelBuilder.Entity<RdPhieuDinhMucChiChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietId);

            entity.ToTable("RD_PhieuDinhMucChi_ChiTiet");

            entity.Property(e => e.Item).HasMaxLength(500);
            entity.Property(e => e.MaChungLoai).HasMaxLength(500);
            entity.Property(e => e.MaChungLoaiPhoi).HasMaxLength(500);
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.TenChungLoaiPhoi).HasMaxLength(500);

            entity.HasOne(d => d.Phieu).WithMany(p => p.RdPhieuDinhMucChiChiTiets)
                .HasForeignKey(d => d.PhieuId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_RD_PhieuDinhMucChi_ChiTiet_RD_PhieuDinhMucChi");
        });

        modelBuilder.Entity<RdPhieuDinhMucVien>(entity =>
        {
            entity.HasKey(e => e.PhieuDinhMucVienId);

            entity.ToTable("RD_PhieuDinhMucVien");

            entity.Property(e => e.CumPo)
                .HasMaxLength(250)
                .HasDefaultValue("")
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.MaHang).HasMaxLength(100);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Rap).HasMaxLength(100);
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(100);
            entity.Property(e => e.TinhTrang).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Vtid)
                .HasDefaultValue(-1L)
                .HasColumnName("VTId");
        });

        modelBuilder.Entity<RdPhieuTinhDinhMucPhuLieu>(entity =>
        {
            entity.HasKey(e => e.PhieuId);

            entity.ToTable("RD_PhieuTinhDinhMucPhuLieu");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.KhachHang).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.NgayBanHanh).HasColumnType("datetime");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiBanHanh).HasMaxLength(500);
            entity.Property(e => e.NguoiTao).HasMaxLength(500);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("Mới Tạo");
        });

        modelBuilder.Entity<RdQuiTrinhCongNghe>(entity =>
        {
            entity.HasKey(e => e.Qtid);

            entity.ToTable("RD_QuiTrinhCongNghe");

            entity.Property(e => e.Qtid).HasColumnName("QTId");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.MaHang).HasMaxLength(100);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Nhom).HasMaxLength(150);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(100);
            entity.Property(e => e.TinhTrang).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.Version).HasDefaultValue(1);
        });

        modelBuilder.Entity<SigpCauhinh>(entity =>
        {
            entity.ToTable("SIGP_CAUHINH");

            entity.Property(e => e.IpSigpServer)
                .HasMaxLength(2500)
                .HasColumnName("IP_SIGP_SERVER");
            entity.Property(e => e.KiTuDau).HasMaxLength(50);
            entity.Property(e => e.Prefix).HasMaxLength(50);
            entity.Property(e => e.TenDonVi).HasMaxLength(250);
        });

        modelBuilder.Entity<SmFinalKh>(entity =>
        {
            entity.HasKey(e => e.Fid);

            entity.ToTable("SM_FinalKH");

            entity.Property(e => e.Fid).HasColumnName("FId");
            entity.Property(e => e.Logo).HasMaxLength(50);
            entity.Property(e => e.MaHangXuat).HasMaxLength(500);
            entity.Property(e => e.NangSuatTbkh).HasColumnName("NangSuatTBKH");
            entity.Property(e => e.NangSuatTbthucTe).HasColumnName("NangSuatTBThucTe");
            entity.Property(e => e.NgayNhanUcc).HasColumnName("NgayNhanUCC");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayXacNhanFa).HasColumnName("NgayXacNhanFA");
            entity.Property(e => e.NhaMayXacNhanNgayKiemFa).HasColumnName("NhaMayXacNhanNgayKiemFA");
            entity.Property(e => e.NoiDen).HasMaxLength(250);
            entity.Property(e => e.StyleNo).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<SmLichShipment>(entity =>
        {
            entity.HasKey(e => e.Sid);

            entity.ToTable("SM_LichShipment");

            entity.Property(e => e.Sid).HasColumnName("SId");
            entity.Property(e => e.Cbm).HasColumnName("CBM");
            entity.Property(e => e.Inv)
                .HasMaxLength(50)
                .HasColumnName("INV");
            entity.Property(e => e.MaHangXuat).HasMaxLength(50);
            entity.Property(e => e.MaKhach).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NoiDen).HasMaxLength(50);
            entity.Property(e => e.NoiDongThung).HasMaxLength(500);
            entity.Property(e => e.Po)
                .HasMaxLength(50)
                .HasColumnName("PO");
            entity.Property(e => e.StyleNo).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<SmThongTinXuatHang>(entity =>
        {
            entity.HasKey(e => e.Smid);

            entity.ToTable("SM_ThongTinXuatHang");

            entity.Property(e => e.Smid).HasColumnName("SMId");
            entity.Property(e => e.BookingNo).HasMaxLength(50);
            entity.Property(e => e.Inv)
                .HasMaxLength(50)
                .HasColumnName("INV");
            entity.Property(e => e.MaHangPhu).HasMaxLength(50);
            entity.Property(e => e.MaHangXuat).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NoiDongHang).HasMaxLength(50);
            entity.Property(e => e.Po)
                .HasMaxLength(50)
                .HasColumnName("PO");
            entity.Property(e => e.SoKg).HasColumnName("SoKG");
            entity.Property(e => e.SoPhieuXuat).HasMaxLength(50);
            entity.Property(e => e.SoSeal).HasMaxLength(500);
            entity.Property(e => e.SoXe).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.ThiTruong).HasMaxLength(50);
            entity.Property(e => e.TinhTrang).HasMaxLength(50);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<SysChucNangChiTiet>(entity =>
        {
            entity.HasKey(e => e.Cid);

            entity.ToTable("SYS_ChucNangChiTiet");

            entity.Property(e => e.Cid).HasColumnName("CId");
            entity.Property(e => e.Cnid).HasColumnName("CNId");
            entity.Property(e => e.HinhAnh).HasMaxLength(500);
            entity.Property(e => e.PhimTat).HasMaxLength(50);
            entity.Property(e => e.SuKien).HasMaxLength(250);
            entity.Property(e => e.TenChucNang).HasMaxLength(250);
            entity.Property(e => e.TenForm).HasMaxLength(500);
            entity.Property(e => e.TenNut).HasMaxLength(250);

            entity.HasOne(d => d.Cn).WithMany(p => p.SysChucNangChiTiets)
                .HasForeignKey(d => d.Cnid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_SYS_ChucNangChiTiet_SYS_ChucNangModule");
        });

        modelBuilder.Entity<SysChucNangModule>(entity =>
        {
            entity.HasKey(e => e.Cnid);

            entity.ToTable("SYS_ChucNangModule");

            entity.Property(e => e.Cnid).HasColumnName("CNId");
            entity.Property(e => e.Icon).HasMaxLength(150);
            entity.Property(e => e.Mid).HasColumnName("MId");
            entity.Property(e => e.SuKien).HasMaxLength(500);
            entity.Property(e => e.TenChucNang).HasMaxLength(500);
            entity.Property(e => e.TenFormChinh).HasMaxLength(250);
            entity.Property(e => e.TenNut).HasMaxLength(250);
        });

        modelBuilder.Entity<SysModule>(entity =>
        {
            entity.HasKey(e => e.Mid);

            entity.ToTable("SYS_Module");

            entity.Property(e => e.Mid).HasColumnName("MId");
            entity.Property(e => e.TenNut).HasMaxLength(200);
        });

        modelBuilder.Entity<SysThongTinCongTy>(entity =>
        {
            entity.HasKey(e => e.Scid);

            entity.ToTable("SYS_ThongTinCongTy");

            entity.Property(e => e.Scid).HasColumnName("SCId");
            entity.Property(e => e.DiaChiCongTy).HasMaxLength(1000);
            entity.Property(e => e.Logo).HasColumnType("image");
            entity.Property(e => e.Mst)
                .HasMaxLength(50)
                .HasColumnName("MST");
            entity.Property(e => e.SoTaiKhoan).HasMaxLength(150);
            entity.Property(e => e.TaiKhoanNganHang).HasMaxLength(1000);
            entity.Property(e => e.TenCongTy).HasMaxLength(500);
        });

        modelBuilder.Entity<TblNhapxuattonTheomahangPo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TBL_NHAPXUATTON_THEOMAHANG_PO");

            entity.Property(e => e.DanhSachPo)
                .HasMaxLength(500)
                .HasColumnName("DanhSachPO");
            entity.Property(e => e.Dvt)
                .HasMaxLength(500)
                .HasColumnName("DVT");
            entity.Property(e => e.HinhThuc).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaHangCumPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangCumPO");
            entity.Property(e => e.MaKeToan).HasMaxLength(500);
            entity.Property(e => e.MaVatTu).HasMaxLength(500);
            entity.Property(e => e.MaVietTien).HasMaxLength(1500);
            entity.Property(e => e.NoiTon).HasMaxLength(500);
            entity.Property(e => e.Slnhap).HasColumnName("SLNhap");
            entity.Property(e => e.Slxuat).HasColumnName("SLXuat");
            entity.Property(e => e.TenVatTu).HasMaxLength(500);
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<TcBoPhanDuocKiem>(entity =>
        {
            entity.HasKey(e => e.IdboPhan).HasName("PK__TC_BO_PH__0E503FF58D4B920C");

            entity.ToTable("TC_BO_PHAN_DUOC_KIEM");

            entity.Property(e => e.IdboPhan).HasColumnName("IDBoPhan");
            entity.Property(e => e.MaBoPhan).HasMaxLength(50);
            entity.Property(e => e.TenDayDu).HasMaxLength(250);
            entity.Property(e => e.TenVietTat).HasMaxLength(150);
        });

        modelBuilder.Entity<TcBoPhanKiem>(entity =>
        {
            entity.HasKey(e => e.IdboPhan).HasName("PK__TC_BO_PH__0E503FF5D2EC08B4");

            entity.ToTable("TC_BO_PHAN_KIEM");

            entity.Property(e => e.IdboPhan).HasColumnName("IDBoPhan");
            entity.Property(e => e.Color).HasMaxLength(500);
            entity.Property(e => e.IdcongThucKiem).HasColumnName("IDCongThucKiem");
            entity.Property(e => e.MaBoPhan).HasMaxLength(50);
            entity.Property(e => e.TenDayDu).HasMaxLength(250);
            entity.Property(e => e.TenVietTat).HasMaxLength(150);
        });

        modelBuilder.Entity<TcBoPhanKiemNhanVien>(entity =>
        {
            entity.HasKey(e => e.Idbpknv).HasName("PK__TC_BO_PH__EC2DDD0BAC210FDD");

            entity.ToTable("TC_BO_PHAN_KIEM_NHAN_VIEN");

            entity.Property(e => e.Idbpknv).HasColumnName("IDBPKNV");
            entity.Property(e => e.IdboPhan).HasColumnName("IDBoPhan");
            entity.Property(e => e.IdnhanVien).HasColumnName("IDNhanVien");

            entity.HasOne(d => d.IdboPhanNavigation).WithMany(p => p.TcBoPhanKiemNhanViens)
                .HasForeignKey(d => d.IdboPhan)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_TC_BO_PHAN_KIEM_NHAN_VIEN_TC_BO_PHAN_KIEM");
        });

        modelBuilder.Entity<TcBoPhanXiNghiep>(entity =>
        {
            entity.HasKey(e => e.Idbpxn);

            entity.ToTable("TC_BO_PHAN_XI_NGHIEP");

            entity.Property(e => e.Idbpxn).HasColumnName("IDBPXN");
            entity.Property(e => e.IdboPhanDuocKiem).HasColumnName("IDBoPhanDuocKiem");
            entity.Property(e => e.IdxiNghiep).HasColumnName("IDXiNghiep");
            entity.Property(e => e.MaBoPhan).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenBoPhan).HasMaxLength(250);
        });

        modelBuilder.Entity<TcCongThucKiem>(entity =>
        {
            entity.HasKey(e => e.IdcongThuc).HasName("PK__TC_CONG___620C064637FBDC41");

            entity.ToTable("TC_CONG_THUC_KIEM");

            entity.Property(e => e.IdcongThuc).HasColumnName("IDCongThuc");
            entity.Property(e => e.Tag)
                .HasMaxLength(50)
                .HasColumnName("tag");
            entity.Property(e => e.TenCongThuc).HasMaxLength(500);
        });

        modelBuilder.Entity<TcLoaiTieuChuan>(entity =>
        {
            entity.HasKey(e => e.IdloaiTieuChuan).HasName("PK__TC_LOAI___3E4A7F89A77523D9");

            entity.ToTable("TC_LOAI_TIEU_CHUAN");

            entity.Property(e => e.IdloaiTieuChuan).HasColumnName("IDLoaiTieuChuan");
            entity.Property(e => e.MaLoaiTieuChuan).HasMaxLength(50);
            entity.Property(e => e.TenDayDu).HasMaxLength(350);
            entity.Property(e => e.TenVietTat).HasMaxLength(150);
        });

        modelBuilder.Entity<TcPhieuKiemTraBoPhan>(entity =>
        {
            entity.HasKey(e => e.Idphieu).HasName("PK__TC_PHIEU__8C53393BCA275080");

            entity.ToTable("TC_PHIEU_KIEM_TRA_BO_PHAN");

            entity.Property(e => e.Idphieu).HasColumnName("IDPhieu");
            entity.Property(e => e.IdboPhanDuocKiem).HasColumnName("IDBoPhanDuocKiem");
            entity.Property(e => e.IdboPhanKiem).HasColumnName("IDBoPhanKiem");
            entity.Property(e => e.IdboPhanXiNghiep).HasColumnName("IDBoPhanXiNghiep");
            entity.Property(e => e.IdnguoiKiem).HasColumnName("IDNguoiKiem");
            entity.Property(e => e.IdxiNghiep).HasColumnName("IDXiNghiep");
            entity.Property(e => e.MaSoPhieu).HasMaxLength(50);
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NgayLap).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
        });

        modelBuilder.Entity<TcPhieuKiemTraBoPhanCt>(entity =>
        {
            entity.HasKey(e => e.IdphieuCt).HasName("PK__TC_PHIEU__869A48044BD701C4");

            entity.ToTable("TC_PHIEU_KIEM_TRA_BO_PHAN_CT");

            entity.Property(e => e.IdphieuCt).HasColumnName("IDPhieuCT");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.IdboPhanKiem).HasColumnName("IDBoPhanKiem");
            entity.Property(e => e.IdloaiTieuChuan).HasColumnName("IDLoaiTieuChuan");
            entity.Property(e => e.IdnguoiKiem).HasColumnName("IDNguoiKiem");
            entity.Property(e => e.Idphieu).HasColumnName("IDPhieu");
            entity.Property(e => e.IdtieuChuan).HasColumnName("IDTieuChuan");
            entity.Property(e => e.IdtrangThai).HasColumnName("IDTrangThai");
            entity.Property(e => e.IdtrangThaiKt).HasColumnName("IDTrangThaiKT");
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NgayKhacPhuc).HasColumnType("datetime");
            entity.Property(e => e.NgayKiemTra).HasColumnType("datetime");
            entity.Property(e => e.Stt).HasColumnName("STT");

            entity.HasOne(d => d.IdphieuNavigation).WithMany(p => p.TcPhieuKiemTraBoPhanCts)
                .HasForeignKey(d => d.Idphieu)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_TC_PHIEU_KIEM_TRA_BO_PHAN_CT_TC_PHIEU_KIEM_TRA_BO_PHAN");
        });

        modelBuilder.Entity<TcPhieuKiemTraBoPhanCtHinhAnh>(entity =>
        {
            entity.HasKey(e => e.Idhinh).HasName("PK__TC_PHIEU__92BDF0DFA34793E9");

            entity.ToTable("TC_PHIEU_KIEM_TRA_BO_PHAN_CT_HINH_ANH");

            entity.Property(e => e.Idhinh).HasColumnName("IDHinh");
            entity.Property(e => e.GhiChu).HasMaxLength(250);
            entity.Property(e => e.IdphieuCt).HasColumnName("IDPhieuCT");
            entity.Property(e => e.LoaiFile).HasMaxLength(250);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);

            entity.HasOne(d => d.IdphieuCtNavigation).WithMany(p => p.TcPhieuKiemTraBoPhanCtHinhAnhs)
                .HasForeignKey(d => d.IdphieuCt)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_TC_PHIEU_KIEM_TRA_BO_PHAN_CT_HINH_ANH_TC_PHIEU_KIEM_TRA_BO_PHAN_CT");
        });

        modelBuilder.Entity<TcTieuChuan>(entity =>
        {
            entity.HasKey(e => e.IdtieuChuan).HasName("PK__TC_TIEU___F34F612C0BD37658");

            entity.ToTable("TC_TIEU_CHUAN");

            entity.Property(e => e.IdtieuChuan).HasColumnName("IDTieuChuan");
            entity.Property(e => e.IdloaiTieuChuan).HasColumnName("IDLoaiTieuChuan");
            entity.Property(e => e.MaTieuChuan).HasMaxLength(50);
        });

        modelBuilder.Entity<TcTieuChuanKiemSoatBanHanh>(entity =>
        {
            entity.HasKey(e => e.Idtcksbh);

            entity.ToTable("TC_TIEU_CHUAN_KIEM_SOAT_BAN_HANH");

            entity.Property(e => e.Idtcksbh).HasColumnName("IDTCKSBH");
            entity.Property(e => e.NgayDuyet).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
        });

        modelBuilder.Entity<TcTieuChuanKiemSoatMau>(entity =>
        {
            entity.HasKey(e => e.Idtcks).HasName("PK__TC_TIEU___99EEA57ADCB296D1");

            entity.ToTable("TC_TIEU_CHUAN_KIEM_SOAT_MAU");

            entity.Property(e => e.Idtcks).HasColumnName("IDTCKS");
            entity.Property(e => e.IdboPhanKiem).HasColumnName("IDBoPhanKiem");
            entity.Property(e => e.IdloaiTieuChuan).HasColumnName("IDLoaiTieuChuan");
            entity.Property(e => e.Idtcksbh).HasColumnName("IDTCKSBH");
            entity.Property(e => e.IdtieuChuan).HasColumnName("IDTieuChuan");
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Stt).HasColumnName("STT");
        });

        modelBuilder.Entity<TcTieuChuanKiemSoatMauBpkiem>(entity =>
        {
            entity.HasKey(e => e.Idtckskiem).HasName("PK__TC_TIEU___7C4D8F2A032EB3FC");

            entity.ToTable("TC_TIEU_CHUAN_KIEM_SOAT_MAU_BPKIEM");

            entity.Property(e => e.Idtckskiem).HasColumnName("IDTCKSKiem");
            entity.Property(e => e.IdboPhanDuocKiem).HasColumnName("IDBoPhanDuocKiem");
            entity.Property(e => e.Idtcks).HasColumnName("IDTCKS");
        });

        modelBuilder.Entity<TcTinhtrangPhieu>(entity =>
        {
            entity.HasKey(e => e.LabelId);

            entity.ToTable("TC_TINHTRANG_PHIEU");

            entity.Property(e => e.LabelId).ValueGeneratedNever();
            entity.Property(e => e.DisplayName).HasMaxLength(500);
        });

        modelBuilder.Entity<TcTrangThai>(entity =>
        {
            entity.HasKey(e => e.IdtrangThai).HasName("PK__TC_TRANG__55658600D6469936");

            entity.ToTable("TC_TRANG_THAI");

            entity.Property(e => e.IdtrangThai)
                .ValueGeneratedNever()
                .HasColumnName("IDTrangThai");
            entity.Property(e => e.Tag)
                .HasMaxLength(150)
                .HasColumnName("tag");
            entity.Property(e => e.TenTrangThai).HasMaxLength(250);
        });

        modelBuilder.Entity<TcXiNghiep>(entity =>
        {
            entity.HasKey(e => e.IdxiNghiep);

            entity.ToTable("TC_XI_NGHIEP");

            entity.Property(e => e.IdxiNghiep).HasColumnName("IDXiNghiep");
            entity.Property(e => e.MaXiNghiep).HasMaxLength(50);
            entity.Property(e => e.TenXiNghiep).HasMaxLength(250);
        });

        modelBuilder.Entity<Test>(entity =>
        {
            entity.HasKey(e => e.Col1).HasName("PK__test__357D0D3E28673ED8");

            entity.ToTable("test");

            entity.HasIndex(e => e.Col2, "IX_test_col2");

            entity.HasIndex(e => e.Col3, "IX_test_col3");

            entity.Property(e => e.Col1)
                .ValueGeneratedNever()
                .HasColumnName("col1");
            entity.Property(e => e.Col2)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("col2");
            entity.Property(e => e.Col3)
                .HasMaxLength(5)
                .IsUnicode(false)
                .UseCollation("SQL_Latin1_General_CP1_CS_AS")
                .HasColumnName("col3");
        });

        modelBuilder.Entity<ViewAccount>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("view_Account");

            entity.Property(e => e.AccountId)
                .ValueGeneratedOnAdd()
                .HasColumnName("AccountID");
            entity.Property(e => e.MaKichHoat).HasMaxLength(250);
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        modelBuilder.Entity<ViewNhanVien>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("view_NhanVien");

            entity.Property(e => e.Eid)
                .ValueGeneratedOnAdd()
                .HasColumnName("EID");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.EmpNo).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.FullName).HasMaxLength(251);
            entity.Property(e => e.LastName).HasMaxLength(200);
            entity.Property(e => e.Mobile).HasMaxLength(50);
        });

        modelBuilder.Entity<ViewPhongBan>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("view_PhongBan");

            entity.Property(e => e.MaPhongBan).HasMaxLength(50);
            entity.Property(e => e.TenNguoiPhuTrach).HasMaxLength(251);
            entity.Property(e => e.TenPhongBan).HasMaxLength(200);
        });

        modelBuilder.Entity<ViewTrangThaiBoPhanKiem>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("view_TrangThaiBoPhanKiem");

            entity.Property(e => e.IdtrangThai).HasColumnName("IDTrangThai");
            entity.Property(e => e.Tag)
                .HasMaxLength(150)
                .HasColumnName("tag");
            entity.Property(e => e.TenTrangThai).HasMaxLength(250);
        });

        modelBuilder.Entity<ViewXiNghiep>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("view_XiNghiep");

            entity.Property(e => e.IdxiNghiep)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDXiNghiep");
            entity.Property(e => e.MaXiNghiep).HasMaxLength(50);
            entity.Property(e => e.TenXiNghiep).HasMaxLength(250);
        });

        modelBuilder.Entity<WhChiTietBangDinhMucPhanBo>(entity =>
        {
            entity.HasKey(e => e.PbId);

            entity.ToTable("WH_ChiTietBangDinhMuc_PhanBo");

            entity.Property(e => e.Ctpgdid).HasColumnName("CTPGDId");
            entity.Property(e => e.Poid).HasColumnName("POId");
            entity.Property(e => e.Slpb).HasColumnName("SLPB");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<WhChiTietPhieuDoiChieu>(entity =>
        {
            entity.HasKey(e => e.IdChiTiet);

            entity.ToTable("WH_ChiTietPhieuDoiChieu");

            entity.Property(e => e.ChungTu).HasMaxLength(500);
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.NhomPo)
                .HasMaxLength(500)
                .HasColumnName("NhomPO");
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.PhieuDoiChieu).WithMany(p => p.WhChiTietPhieuDoiChieus)
                .HasForeignKey(d => d.PhieuDoiChieuId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_WH_ChiTietPhieuDoiChieu_WH_PhieuDoiChieu");
        });

        modelBuilder.Entity<WhChiTietPhieuGiamDinh>(entity =>
        {
            entity.HasKey(e => e.Ctpgdid);

            entity.ToTable("WH_ChiTietPhieuGiamDinh");

            entity.HasIndex(e => new { e.Nccid, e.Pgdid, e.Vtid, e.MaNpl }, "IX_WH_ChiTietPhieuGiamDinh").IsDescending(true, true, true, false);

            entity.Property(e => e.Ctpgdid).HasColumnName("CTPGDId");
            entity.Property(e => e.ChungTu).HasMaxLength(500);
            entity.Property(e => e.Fa)
                .HasMaxLength(500)
                .HasColumnName("FA");
            entity.Property(e => e.IdChungTuFob).HasColumnName("idChungTuFOB");
            entity.Property(e => e.Kho).HasMaxLength(500);
            entity.Property(e => e.KhoInch).HasMaxLength(500);
            entity.Property(e => e.Lot).HasMaxLength(500);
            entity.Property(e => e.MaNpl)
                .HasMaxLength(50)
                .HasColumnName("MaNPL");
            entity.Property(e => e.MaVietThinh).HasMaxLength(50);
            entity.Property(e => e.Nccid).HasColumnName("NCCId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Pgdid).HasColumnName("PGDId");
            entity.Property(e => e.Pklist).HasColumnName("PKList");
            entity.Property(e => e.Pono)
                .HasMaxLength(250)
                .HasColumnName("PONo");
            entity.Property(e => e.Sldat).HasColumnName("SLDat");
            entity.Property(e => e.Slkdat).HasColumnName("SLKDat");
            entity.Property(e => e.Slkiem).HasColumnName("SLKiem");
            entity.Property(e => e.SoKien).HasMaxLength(250);
            entity.Property(e => e.SoKienKeToan).HasColumnName("SoKien_KeToan");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.TenNpl)
                .HasMaxLength(500)
                .HasColumnName("TenNPL");
            entity.Property(e => e.ThieuThuaKeToan)
                .HasComputedColumnSql("([TongGiamDinh_KeToan]-[TongGiamDinh])", false)
                .HasColumnName("ThieuThua_KeToan");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidKeToan).HasColumnName("TKId_KeToan");
            entity.Property(e => e.TongGiamDinhKeToan).HasColumnName("TongGiamDinh_KeToan");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
            entity.Property(e => e.XuatVietTien).HasMaxLength(250);
        });

        modelBuilder.Entity<WhChiTietPhieuGiamDinhCay>(entity =>
        {
            entity.HasKey(e => e.CayId);

            entity.ToTable("WH_ChiTietPhieuGiamDinh_Cay");

            entity.HasIndex(e => e.MaCay, "IX_WH_ChiTietPhieuGiamDinh_Cay")
                .IsUnique()
                .IsDescending();

            entity.HasIndex(e => e.Ctpgdid, "IX_WH_ChiTietPhieuGiamDinh_Cay_1").IsDescending();

            entity.Property(e => e.Ctpgdid).HasColumnName("CTPGDId");
            entity.Property(e => e.MaCay).HasMaxLength(50);
            entity.Property(e => e.MaCayCu).HasMaxLength(50);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(150)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaRo).HasMaxLength(150);
            entity.Property(e => e.MaSoKien).HasMaxLength(150);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Sl).HasColumnName("SL");
            entity.Property(e => e.SoGross).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.SoLuongXuat).HasDefaultValue(0.0);
            entity.Property(e => e.SoLuongXuatCu).HasDefaultValue(0.0);
            entity.Property(e => e.SoMet).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.SoToKhai).HasMaxLength(100);
            entity.Property(e => e.SoYard).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Ctpgd).WithMany(p => p.WhChiTietPhieuGiamDinhCays)
                .HasForeignKey(d => d.Ctpgdid)
                .HasConstraintName("FK_WH_ChiTietPhieuGiamDinh_Cay_WH_ChiTietPhieuGiamDinh");
        });

        modelBuilder.Entity<WhChiTietPhieuGiamDinhKiemPhuLieu>(entity =>
        {
            entity.ToTable("WH_ChiTietPhieuGiamDinh_KiemPhuLieu");

            entity.Property(e => e.Ctpgdid).HasColumnName("CTPGDId");
            entity.Property(e => e.MaLoi).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.ThoiGian).HasColumnType("datetime");

            entity.HasOne(d => d.Ctpgd).WithMany(p => p.WhChiTietPhieuGiamDinhKiemPhuLieus)
                .HasForeignKey(d => d.Ctpgdid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_WH_ChiTietPhieuGiamDinh_KiemPhuLieu_WH_ChiTietPhieuGiamDinh");
        });

        modelBuilder.Entity<WhChiTietPhieuNhapKho>(entity =>
        {
            entity.HasKey(e => e.Ctpnkid).HasName("PK_WH_ChiTietPhieuNhapKho_1");

            entity.ToTable("WH_ChiTietPhieuNhapKho");

            entity.Property(e => e.Ctpnkid).HasColumnName("CTPNKId");
            entity.Property(e => e.ChungTu).HasMaxLength(500);
            entity.Property(e => e.Ctpgdid).HasColumnName("CTPGDId");
            entity.Property(e => e.Fa)
                .HasMaxLength(500)
                .HasColumnName("FA");
            entity.Property(e => e.Kho).HasMaxLength(500);
            entity.Property(e => e.Lot).HasMaxLength(500);
            entity.Property(e => e.MaNpl)
                .HasMaxLength(50)
                .HasColumnName("MaNPL");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Pklist).HasColumnName("PKList");
            entity.Property(e => e.Pnkid).HasColumnName("PNKId");
            entity.Property(e => e.SoKien).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(250);
            entity.Property(e => e.TenNpl)
                .HasMaxLength(500)
                .HasColumnName("TenNPL");
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.Pnk).WithMany(p => p.WhChiTietPhieuNhapKhos)
                .HasForeignKey(d => d.Pnkid)
                .HasConstraintName("FK_WH_ChiTietPhieuNhapKho_WH_PhieuNhapKho");
        });

        modelBuilder.Entity<WhChiTietPhieuSoanHang>(entity =>
        {
            entity.HasKey(e => e.ChiTietPhieuSoanHangId);

            entity.ToTable("WH_ChiTietPhieuSoanHang");

            entity.HasIndex(e => new { e.Ctlcpid, e.Ddhpoid, e.ChiTietDonDatHangId, e.ChiTietLenhId, e.Polcpid, e.Vtid, e.PhieuSoanHangId, e.MatVatTuGhep }, "IX_WH_ChiTietPhieuSoanHang").IsDescending();

            entity.Property(e => e.Ctlcpid).HasColumnName("CTLCPId");
            entity.Property(e => e.Ddhpoid).HasColumnName("DDHPOId");
            entity.Property(e => e.DienGiai).HasMaxLength(2000);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.LoaiNpl)
                .HasMaxLength(250)
                .HasColumnName("LoaiNPL");
            entity.Property(e => e.Lot)
                .HasMaxLength(250)
                .HasColumnName("LOT");
            entity.Property(e => e.MaChungLoai).HasMaxLength(150);
            entity.Property(e => e.MaMau).HasMaxLength(250);
            entity.Property(e => e.MatVatTuGhep).HasMaxLength(250);
            entity.Property(e => e.Polcpid).HasColumnName("POLCPId");
            entity.Property(e => e.QuyCach).HasMaxLength(500);
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.PhieuSoanHang).WithMany(p => p.WhChiTietPhieuSoanHangs)
                .HasForeignKey(d => d.PhieuSoanHangId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_WH_ChiTietPhieuSoanHang_WH_PhieuSoanHang");
        });

        modelBuilder.Entity<WhChiTietPhieuSoanHangChiTietCay>(entity =>
        {
            entity.HasKey(e => new { e.MaCay, e.ChiTietPhieuSoanHangId });

            entity.ToTable("WH_ChiTietPhieuSoanHang_ChiTietCay");

            entity.HasIndex(e => new { e.ChiTietPhieuSoanHangId, e.CayId }, "IX_WH_ChiTietPhieuSoanHang_ChiTietCay").IsDescending();

            entity.Property(e => e.MaCay).HasMaxLength(50);
            entity.Property(e => e.IsXacNhan).HasColumnName("isXacNhan");
            entity.Property(e => e.MaCayMoi).HasMaxLength(50);
            entity.Property(e => e.TenNguoiQuetXuat).HasMaxLength(500);
            entity.Property(e => e.TenNguoiXacNhan).HasMaxLength(500);
            entity.Property(e => e.ThoiGianQuetXuat).HasColumnType("datetime");
            entity.Property(e => e.ThoiGianXacNhan).HasColumnType("datetime");
            entity.Property(e => e.Tkid).HasColumnName("TKId");

            entity.HasOne(d => d.ChiTietPhieuSoanHang).WithMany(p => p.WhChiTietPhieuSoanHangChiTietCays)
                .HasForeignKey(d => d.ChiTietPhieuSoanHangId)
                .HasConstraintName("FK_WH_ChiTietPhieuSoanHang_ChiTietCay_WH_ChiTietPhieuSoanHang");
        });

        modelBuilder.Entity<WhChiTietPhieuXuatKho>(entity =>
        {
            entity.HasKey(e => e.ChiTietPhieuXuatKhoId).HasName("PK_WH_ChiTietPhieuXuatKhoId");

            entity.ToTable("WH_ChiTietPhieuXuatKho");

            entity.Property(e => e.Lot)
                .HasMaxLength(500)
                .HasColumnName("LOT");
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.PhieuXuatKho).WithMany(p => p.WhChiTietPhieuXuatKhos)
                .HasForeignKey(d => d.PhieuXuatKhoId)
                .HasConstraintName("FK_WH_ChiTietPhieuXuatKho_WH_PhieuXuatKho");
        });

        modelBuilder.Entity<WhChiTietPhieuXuatKhoFob>(entity =>
        {
            entity.HasKey(e => e.ChiTietPhieuXuatKhoId).HasName("PK_WH_ChiTietPhieuXuatKhoId_FOB");

            entity.ToTable("WH_ChiTietPhieuXuatKho_FOB");

            entity.Property(e => e.ChungTu).HasMaxLength(250);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(250);
            entity.Property(e => e.Lot)
                .HasMaxLength(500)
                .HasColumnName("LOT");
            entity.Property(e => e.MaVatTu).HasMaxLength(250);
            entity.Property(e => e.MaVietThinh).HasMaxLength(50);
            entity.Property(e => e.TaiKhoanCo).HasMaxLength(50);
            entity.Property(e => e.TaiKhoanNo).HasMaxLength(50);
            entity.Property(e => e.TenVatTu).HasMaxLength(500);
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<WhChiTietPhieuXuatKhoFobCay>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WH_ChiTietPhieuXuatKho_FOB_Cay");

            entity.Property(e => e.MaCay).HasMaxLength(250);
            entity.Property(e => e.MaCayMoi).HasMaxLength(250);
        });

        modelBuilder.Entity<WhDoKiemBaoCao9DiemChiTiet>(entity =>
        {
            entity.ToTable("WH_DoKiem_BaoCao9Diem_ChiTiet");

            entity.Property(e => e.Gio).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiKiemTra).HasMaxLength(250);
        });

        modelBuilder.Entity<WhDoKiemBaoCaoChiTietGioBatDau>(entity =>
        {
            entity.ToTable("WH_DoKiem_BaoCaoChiTiet_GioBatDau");

            entity.Property(e => e.GioBatDau).HasColumnType("datetime");
            entity.Property(e => e.IsT7).HasColumnName("isT7");
        });

        modelBuilder.Entity<WhDoKim>(entity =>
        {
            entity.HasKey(e => e.DoKimNplid);

            entity.ToTable("WH_DoKim", tb => tb.HasTrigger("Update_TenXiNghiep_WH_DoKim"));

            entity.Property(e => e.DoKimNplid).HasColumnName("DoKimNPLId");
            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.NuocXuat).HasMaxLength(500);
            entity.Property(e => e.ReportNo).HasMaxLength(50);
            entity.Property(e => e.SoMay).HasMaxLength(500);
            entity.Property(e => e.StyleNo).HasMaxLength(500);
            entity.Property(e => e.TenMay).HasMaxLength(500);
            entity.Property(e => e.TenNguoiKiem).HasMaxLength(500);
            entity.Property(e => e.TenXiNghiep).HasMaxLength(500);
        });

        modelBuilder.Entity<WhDoKimChiTiet>(entity =>
        {
            entity.HasKey(e => e.DoKimNplchiTietId);

            entity.ToTable("WH_DoKim_ChiTiet");

            entity.Property(e => e.DoKimNplchiTietId).HasColumnName("DoKimNPLChiTietId");
            entity.Property(e => e.DoKimNplid).HasColumnName("DoKimNPLId");
            entity.Property(e => e.Item).HasMaxLength(500);
            entity.Property(e => e.MaChungLoai).HasMaxLength(500);
            entity.Property(e => e.MaMau).HasMaxLength(500);
            entity.Property(e => e.NgayDo).HasColumnType("datetime");
            entity.Property(e => e.Po)
                .HasMaxLength(500)
                .HasColumnName("PO");
            entity.Property(e => e.TenChungLoai).HasMaxLength(500);
            entity.Property(e => e.ThoiGian).HasColumnType("datetime");

            entity.HasOne(d => d.DoKimNpl).WithMany(p => p.WhDoKimChiTiets)
                .HasForeignKey(d => d.DoKimNplid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_WH_DoKim_ChiTiet_WH_DoKim");
        });

        modelBuilder.Entity<WhKhoPhuLieuChuyen>(entity =>
        {
            entity.ToTable("WH_KhoPhuLieu_Chuyen");

            entity.Property(e => e.Ctpgdid).HasColumnName("CTPGDId");
            entity.Property(e => e.DhidGoc).HasColumnName("DHIdGoc");
            entity.Property(e => e.MaCay).HasMaxLength(50);
            entity.Property(e => e.MaCayCu).HasMaxLength(50);
            entity.Property(e => e.MaHangGoc).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(150)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaRo).HasMaxLength(150);
            entity.Property(e => e.MaSoKien).HasMaxLength(150);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhomPogoc)
                .HasMaxLength(500)
                .HasColumnName("NhomPOGoc");
            entity.Property(e => e.Sl).HasColumnName("SL");
            entity.Property(e => e.SoLuongXuat).HasDefaultValue(0.0);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.TenNplgoc)
                .HasMaxLength(500)
                .HasColumnName("TenNPLGoc");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<WhNhapXuatTon>(entity =>
        {
            entity.HasKey(e => e.Nxtid);

            entity.ToTable("WH_NhapXuatTon");

            entity.Property(e => e.Nxtid).HasColumnName("NXTId");
            entity.Property(e => e.Ctnkid).HasColumnName("CTNKId");
            entity.Property(e => e.Ctpgdid).HasColumnName("CTPGDId");
            entity.Property(e => e.Ctpshid).HasColumnName("CTPSHId");
            entity.Property(e => e.Ctxkid).HasColumnName("CTXKId");
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.MaCay).HasMaxLength(50);
            entity.Property(e => e.NgayKhoaPhieu).HasColumnType("datetime");
            entity.Property(e => e.NgayThangNsx).HasColumnName("NgayThangNSX");
            entity.Property(e => e.NguoiKhoaPhieu).HasMaxLength(250);
            entity.Property(e => e.Sl).HasColumnName("SL");
            entity.Property(e => e.SoPhieuNsx)
                .HasMaxLength(50)
                .HasColumnName("SoPhieuNSX");
            entity.Property(e => e.SoRo).HasMaxLength(50);
            entity.Property(e => e.TonCuoiKy).HasComputedColumnSql("((([TonDau]+[NhapTrongKy])-[SoanTrongKy])-[XuatTrongKy])", false);
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<WhPhanQuyenKho>(entity =>
        {
            entity.HasKey(e => e.Pqid);

            entity.ToTable("WH_PhanQuyenKho");

            entity.Property(e => e.Pqid).HasColumnName("PQId");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(200);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidPq).HasColumnName("TKId_PQ");
        });

        modelBuilder.Entity<WhPhieuChuyenKho>(entity =>
        {
            entity.HasKey(e => e.LenhId);

            entity.ToTable("WH_PhieuChuyenKho");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.NgayLap).HasColumnType("datetime");
            entity.Property(e => e.NguoiLap).HasMaxLength(500);
            entity.Property(e => e.TinhTrang).HasDefaultValue(false);
        });

        modelBuilder.Entity<WhPhieuChuyenKhoChiTiet>(entity =>
        {
            entity.HasKey(e => e.IdChiTiet);

            entity.ToTable("WH_PhieuChuyenKho_ChiTiet");

            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.MaCay).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);

            entity.HasOne(d => d.Lenh).WithMany(p => p.WhPhieuChuyenKhoChiTiets)
                .HasForeignKey(d => d.LenhId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_WH_PhieuChuyenKho_ChiTiet_WH_PhieuChuyenKho");
        });

        modelBuilder.Entity<WhPhieuChuyenKhoFob>(entity =>
        {
            entity.HasKey(e => e.PhieuChuyenKhoId);

            entity.ToTable("WH_PhieuChuyenKho_FOB");

            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Hdid).HasColumnName("HDId");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.LoaiPhieuChuyen).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.NgayChuyen).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiTaoTen).HasMaxLength(250);
            entity.Property(e => e.NhomPo)
                .HasMaxLength(250)
                .HasColumnName("NhomPO");
            entity.Property(e => e.SoPhieuChuyen).HasMaxLength(50);
            entity.Property(e => e.TinhTrang).HasMaxLength(50);
        });

        modelBuilder.Entity<WhPhieuChuyenKhoFobChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietPhieuChuyenKhoId);

            entity.ToTable("WH_PhieuChuyenKho_FOB_ChiTiet");

            entity.Property(e => e.ChungTu).HasMaxLength(250);
            entity.Property(e => e.DonGiaVnd).HasColumnName("DonGia_VND");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Item).HasMaxLength(250);
            entity.Property(e => e.Ldd).HasColumnName("LDD");
            entity.Property(e => e.Lot)
                .HasMaxLength(250)
                .HasColumnName("LOT");
            entity.Property(e => e.MaVatTu).HasMaxLength(250);
            entity.Property(e => e.MaVietThinh).HasMaxLength(50);
            entity.Property(e => e.TaiKhoanCo).HasMaxLength(50);
            entity.Property(e => e.TaiKhoanNo).HasMaxLength(50);
            entity.Property(e => e.TenVatTu).HasMaxLength(500);
            entity.Property(e => e.ThanhTienVnd).HasColumnName("ThanhTien_VND");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<WhPhieuChuyenKhoFobChiTietCay>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WH_PhieuChuyenKho_FOB_ChiTiet_Cay");

            entity.Property(e => e.MaCay).HasMaxLength(250);
            entity.Property(e => e.MaCayMoi).HasMaxLength(250);
        });

        modelBuilder.Entity<WhPhieuDoiChieu>(entity =>
        {
            entity.HasKey(e => e.PhieuDoiChieuId);

            entity.ToTable("WH_PhieuDoiChieu");

            entity.HasIndex(e => e.SoPhieu, "IX_WH_PhieuDoiChieu").IsUnique();

            entity.Property(e => e.MaKho).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
        });

        modelBuilder.Entity<WhPhieuGiamDinh>(entity =>
        {
            entity.HasKey(e => e.Pgdid);

            entity.ToTable("WH_PhieuGiamDinh");

            entity.Property(e => e.Pgdid).HasColumnName("PGDId");
            entity.Property(e => e.DaDoiChieu).HasDefaultValue(false);
            entity.Property(e => e.DaLayDuLieu).HasDefaultValue(false);
            entity.Property(e => e.DaPhanBo).HasDefaultValue(false);
            entity.Property(e => e.DanhSachPo).HasColumnName("DanhSachPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.HangDangTrenXe).HasDefaultValue(false);
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.LoaiGiamDinh)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.MaHang).HasMaxLength(50);
            entity.Property(e => e.MaKhoNhaMay).HasMaxLength(50);
            entity.Property(e => e.MaPhieu).HasMaxLength(50);
            entity.Property(e => e.MaRo).HasMaxLength(50);
            entity.Property(e => e.NgayGiamDinh).HasColumnType("datetime");
            entity.Property(e => e.NgayNhanNl)
                .HasColumnType("datetime")
                .HasColumnName("NgayNhanNL");
            entity.Property(e => e.SoChungTuKho).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(150);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TrangThai).HasMaxLength(50);
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.Kh).WithMany(p => p.WhPhieuGiamDinhs)
                .HasForeignKey(d => d.Khid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_WH_PhieuGiamDinh_Lib_KhachHang");
        });

        modelBuilder.Entity<WhPhieuNhapKho>(entity =>
        {
            entity.HasKey(e => e.Pnkid);

            entity.ToTable("WH_PhieuNhapKho");

            entity.Property(e => e.Pnkid).HasColumnName("PNKId");
            entity.Property(e => e.DanhSachPo).HasColumnName("DanhSachPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.LoaiGiamDinh)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.MaHang).HasMaxLength(50);
            entity.Property(e => e.MaPhieu).HasMaxLength(50);
            entity.Property(e => e.NgayGiamDinh).HasColumnType("datetime");
            entity.Property(e => e.NgayNhanNl)
                .HasColumnType("datetime")
                .HasColumnName("NgayNhanNL");
            entity.Property(e => e.NguoiDuyet).HasMaxLength(500);
            entity.Property(e => e.Pgdid).HasColumnName("PGDId");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(150);
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TrangThai).HasMaxLength(50);
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<WhPhieuNhapKhoKhac>(entity =>
        {
            entity.HasKey(e => e.PhieuNhapKhoKhacId).HasName("PK_WH_PhieuNhapKho_Khac");

            entity.ToTable("WH_PhieuNhapKhoKhac");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Kid).HasColumnName("KID");
            entity.Property(e => e.MaSoPhieuNhap).HasMaxLength(50);
            entity.Property(e => e.NgayDuyet).HasColumnType("datetime");
            entity.Property(e => e.NgayNhapKho).HasColumnType("datetime");
            entity.Property(e => e.NguoiDuyet).HasMaxLength(500);
            entity.Property(e => e.NguoiTao).HasMaxLength(500);
        });

        modelBuilder.Entity<WhPhieuNhapKhoKhacChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietPhieuNhapKhoId);

            entity.ToTable("WH_PhieuNhapKhoKhac_ChiTiet");

            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.MaCay).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaNpl)
                .HasMaxLength(50)
                .HasColumnName("MaNPL");
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.PhieuNhapKhoKhac).WithMany(p => p.WhPhieuNhapKhoKhacChiTiets)
                .HasForeignKey(d => d.PhieuNhapKhoKhacId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_WH_PhieuNhapKhoKhac_ChiTiet_WH_PhieuNhapKhoKhac");
        });

        modelBuilder.Entity<WhPhieuNhapKhoNpl>(entity =>
        {
            entity.ToTable("WH_PhieuNhapKho_NPL");

            entity.Property(e => e.Co)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DonDatHang).HasMaxLength(500);
            entity.Property(e => e.Dvgcid).HasColumnName("DVGCId");
            entity.Property(e => e.Hdnid).HasColumnName("HDNId");
            entity.Property(e => e.Hdxid).HasColumnName("HDXId");
            entity.Property(e => e.HinhThucNxid).HasColumnName("HinhThucNXId");
            entity.Property(e => e.IdTienTe).HasColumnName("idTienTe");
            entity.Property(e => e.IdVat).HasColumnName("idVAT");
            entity.Property(e => e.IsKhac).HasColumnName("isKhac");
            entity.Property(e => e.IsKhoaSo)
                .HasDefaultValue(false)
                .HasColumnName("isKhoaSo");
            entity.Property(e => e.IsUpdateCay).HasColumnName("isUpdateCay");
            entity.Property(e => e.Khid).HasColumnName("KHId");
            entity.Property(e => e.Kho).HasMaxLength(50);
            entity.Property(e => e.Kid).HasColumnName("KId");
            entity.Property(e => e.Lddid).HasColumnName("LDDId");
            entity.Property(e => e.LoaiGiaTri).HasMaxLength(50);
            entity.Property(e => e.LoaiPhieu).HasMaxLength(50);
            entity.Property(e => e.MaKhoNhaMay).HasMaxLength(50);
            entity.Property(e => e.MaPhieu).HasMaxLength(50);
            entity.Property(e => e.MauHoaDon).HasMaxLength(50);
            entity.Property(e => e.Nccid).HasColumnName("NCCId");
            entity.Property(e => e.NgayHoaDon).HasColumnType("datetime");
            entity.Property(e => e.NgayNhapKho).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.No)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Pshid).HasColumnName("PSHId");
            entity.Property(e => e.SoHoaDon).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(150);
            entity.Property(e => e.TrangThai).HasMaxLength(50);
        });

        modelBuilder.Entity<WhPhieuNhapKhoNplBienBanGiamDinh>(entity =>
        {
            entity.ToTable("WH_PhieuNhapKho_NPL_BienBanGiamDinh");

            entity.Property(e => e.Invoice).HasMaxLength(100);
            entity.Property(e => e.LenhDieuDong).HasMaxLength(100);
            entity.Property(e => e.MaChungTu).HasMaxLength(100);
            entity.Property(e => e.SoKien).HasMaxLength(100);
            entity.Property(e => e.Tkhq)
                .HasMaxLength(100)
                .HasColumnName("TKHQ");
        });

        modelBuilder.Entity<WhPhieuNhapKhoNplChiTiet>(entity =>
        {
            entity.ToTable("WH_PhieuNhapKho_NPL_ChiTiet");

            entity.Property(e => e.ChungTu).HasMaxLength(500);
            entity.Property(e => e.Ctpgdid).HasColumnName("CTPGDId");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.DonGiaVnd).HasColumnName("DonGia_VND");
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.DvtQuyDoi)
                .HasMaxLength(50)
                .HasColumnName("DVT_QuyDoi");
            entity.Property(e => e.Fa)
                .HasMaxLength(500)
                .HasColumnName("FA");
            entity.Property(e => e.HoaDonDauRa).HasMaxLength(200);
            entity.Property(e => e.IdChungTuFob).HasColumnName("idChungTuFOB");
            entity.Property(e => e.Kho).HasMaxLength(500);
            entity.Property(e => e.Lot).HasMaxLength(500);
            entity.Property(e => e.MaHangPo)
                .HasMaxLength(500)
                .HasColumnName("MaHangPO");
            entity.Property(e => e.MaNpl)
                .HasMaxLength(500)
                .HasColumnName("MaNPL");
            entity.Property(e => e.MaVietThinh).HasMaxLength(50);
            entity.Property(e => e.Nhom).HasMaxLength(50);
            entity.Property(e => e.Pgdid).HasColumnName("PGDId");
            entity.Property(e => e.Pklist).HasColumnName("PKList");
            entity.Property(e => e.SlsoSach).HasColumnName("SLSoSach");
            entity.Property(e => e.SlthucTe).HasColumnName("SLThucTe");
            entity.Property(e => e.TenNpl)
                .HasMaxLength(500)
                .HasColumnName("TenNPL");
            entity.Property(e => e.ThanhTienVnd).HasColumnName("ThanhTien_VND");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<WhPhieuNhapKhoNplChiTietCay>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WH_PhieuNhapKho_NPL_ChiTiet_Cay");

            entity.Property(e => e.MaCay).HasMaxLength(250);
            entity.Property(e => e.MaCayMoi).HasMaxLength(250);
        });

        modelBuilder.Entity<WhPhieuSoanHang>(entity =>
        {
            entity.HasKey(e => e.PhieuSoanHangId);

            entity.ToTable("WH_PhieuSoanHang");

            entity.Property(e => e.DaLayDuLieu).HasDefaultValue(false);
            entity.Property(e => e.Ddhid).HasColumnName("DDHId");
            entity.Property(e => e.LoaiLenh).HasMaxLength(50);
            entity.Property(e => e.MaSoPhieuSoan).HasMaxLength(50);
            entity.Property(e => e.NgaySoan).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
            entity.Property(e => e.TenNguoiXacNhan).HasMaxLength(500);
            entity.Property(e => e.ThoiGianXacNhanXuat).HasColumnType("datetime");
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("moitao");
            entity.Property(e => e.Tkid).HasColumnName("TKId");
            entity.Property(e => e.TkidSoanHang).HasColumnName("TKIdSoanHang");
            entity.Property(e => e.TkidXacNhan).HasColumnName("TKIdXacNhan");
        });

        modelBuilder.Entity<WhPhieuXuatKho>(entity =>
        {
            entity.HasKey(e => e.PhieuXuatKhoId).HasName("PK_KID");

            entity.ToTable("WH_PhieuXuatKho");

            entity.Property(e => e.Kid).HasColumnName("KID");
            entity.Property(e => e.KtgiamDoc)
                .HasMaxLength(50)
                .HasColumnName("KTGiamDoc");
            entity.Property(e => e.KtkeToan)
                .HasMaxLength(50)
                .HasColumnName("KTKeToan");
            entity.Property(e => e.KtthuKho)
                .HasMaxLength(50)
                .HasColumnName("KTThuKho");
            entity.Property(e => e.LoaiLenh).HasMaxLength(50);
            entity.Property(e => e.LyDoXuat).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaPhieuXuatKho).HasMaxLength(50);
            entity.Property(e => e.NgayQuetNhan).HasColumnType("datetime");
            entity.Property(e => e.NgayQuetXuat).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayVaoCong).HasColumnType("datetime");
            entity.Property(e => e.NgayXuatKho).HasColumnType("datetime");
            entity.Property(e => e.NoiNhanHang).HasMaxLength(500);
            entity.Property(e => e.NvidKyNhan).HasColumnName("NVIdKyNhan");
            entity.Property(e => e.SoXe).HasMaxLength(50);
            entity.Property(e => e.TenNguoiNhanHang).HasMaxLength(250);
            entity.Property(e => e.TenNguoiQuet).HasMaxLength(150);
            entity.Property(e => e.TenNguoiQuetNhan).HasMaxLength(150);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(150);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("MoiTao");
            entity.Property(e => e.TkidTao).HasColumnName("TKIdTao");
        });

        modelBuilder.Entity<WhPhieuXuatKhoKhac>(entity =>
        {
            entity.HasKey(e => e.PhieuXuatKhoKhacId);

            entity.ToTable("WH_PhieuXuatKhoKhac");

            entity.Property(e => e.Kid).HasColumnName("KID");
            entity.Property(e => e.KtgiamDoc)
                .HasMaxLength(50)
                .HasColumnName("KTGiamDoc");
            entity.Property(e => e.KtkeToan)
                .HasMaxLength(50)
                .HasColumnName("KTKeToan");
            entity.Property(e => e.KtthuKho)
                .HasMaxLength(50)
                .HasColumnName("KTThuKho");
            entity.Property(e => e.LyDoXuat).HasMaxLength(500);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaPhieuXuatKho).HasMaxLength(50);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayXuatKho).HasColumnType("datetime");
            entity.Property(e => e.NguoiDuyet).HasMaxLength(500);
            entity.Property(e => e.NoiNhanHang).HasMaxLength(500);
            entity.Property(e => e.SoXe).HasMaxLength(50);
            entity.Property(e => e.TenNguoiNhanHang).HasMaxLength(250);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(150);
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("MoiTao");
            entity.Property(e => e.TkidTao).HasColumnName("TKIdTao");
        });

        modelBuilder.Entity<WhPhieuXuatKhoKhacChiTiet>(entity =>
        {
            entity.HasKey(e => e.ChiTietId);

            entity.ToTable("WH_PhieuXuatKhoKhac_ChiTiet");

            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.DienGiai).HasMaxLength(500);
            entity.Property(e => e.Dvt)
                .HasMaxLength(50)
                .HasColumnName("DVT");
            entity.Property(e => e.Vtid).HasColumnName("VTId");

            entity.HasOne(d => d.PhieuXuatKhoKhac).WithMany(p => p.WhPhieuXuatKhoKhacChiTiets)
                .HasForeignKey(d => d.PhieuXuatKhoKhacId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_WH_PhieuXuatKhoKhac_ChiTiet_WH_PhieuXuatKhoKhac");
        });

        modelBuilder.Entity<WhPhieuXuatKhoKyNhan>(entity =>
        {
            entity.ToTable("WH_PhieuXuatKho_KyNhan");

            entity.Property(e => e.ChuKyNhan).HasColumnType("image");
            entity.Property(e => e.MaPhieuXuatKho).HasMaxLength(50);
        });

        modelBuilder.Entity<XuLyBarcodeTrungNxtFg>(entity =>
        {
            entity.ToTable("XuLy_Barcode_Trung_NXT_FG");

            entity.Property(e => e.Barcode).HasMaxLength(50);
        });

        modelBuilder.Entity<XuLyNccPhieuGiamDinh>(entity =>
        {
            entity.ToTable("XuLy_NCC_PhieuGiamDinh");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChungLoai).HasMaxLength(500);
            entity.Property(e => e.IdNcc).HasColumnName("idNCC");
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaNpl)
                .HasMaxLength(500)
                .HasColumnName("MaNPL");
            entity.Property(e => e.SoPhieu).HasMaxLength(100);
            entity.Property(e => e.TenNcc)
                .HasMaxLength(500)
                .HasColumnName("TenNCC");
        });

        modelBuilder.Entity<XuLyPhieuChuyenKho07052022>(entity =>
        {
            entity.ToTable("XuLy_PhieuChuyenKho_07052022");

            entity.Property(e => e.CumPo)
                .HasMaxLength(50)
                .HasColumnName("CumPO");
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.GhiChu).HasMaxLength(50);
            entity.Property(e => e.MaCay).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(50);
        });

        modelBuilder.Entity<XuLyThuTuMaVatTu>(entity =>
        {
            entity.ToTable("XuLy_ThuTuMaVatTu");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
        });

        modelBuilder.Entity<XulyThoiGianXacNhanXuat>(entity =>
        {
            entity.ToTable("Xuly_ThoiGianXacNhanXuat");

            entity.Property(e => e.SoPhieuSoan).HasMaxLength(250);
            entity.Property(e => e.SoPhieuXuat).HasMaxLength(250);
            entity.Property(e => e.ThoiGianXacNhanXuat).HasColumnType("datetime");
            entity.Property(e => e.ThoiGianXacNhanXuatOld).HasColumnType("datetime");
        });

        modelBuilder.Entity<XyLyPnk>(entity =>
        {
            entity.ToTable("XyLy_PNK");

            entity.Property(e => e.MaPhieu).HasMaxLength(50);
        });

        modelBuilder.Entity<_00005>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("00005");

            entity.Property(e => e.TenChuyen).HasMaxLength(50);
        });

        modelBuilder.Entity<_0003>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("0003");

            entity.Property(e => e.SoPhieuGiamDinh).HasMaxLength(50);
            entity.Property(e => e.SoPhieuSoan).HasMaxLength(50);
        });

        modelBuilder.Entity<_0004>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("0004");

            entity.Property(e => e.BtpchuaGiaoChuyen)
                .HasComputedColumnSql("(isnull([BTPDongBo],(0))-isnull([BTPGiaoChuyen],(0)))", false)
                .HasColumnName("BTPChuaGiaoChuyen");
            entity.Property(e => e.BtpdongBo).HasColumnName("BTPDongBo");
            entity.Property(e => e.BtpgiaoChuyen).HasColumnName("BTPGiaoChuyen");
            entity.Property(e => e.ChuaCat).HasComputedColumnSql("(isnull([Cat],(0))-[SoLuong])", false);
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.IsVisible)
                .HasDefaultValue(false)
                .HasColumnName("isVisible");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.Ngay).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NhomPo).HasMaxLength(250);
            entity.Property(e => e.PhanTramBtpdongBo)
                .HasComputedColumnSql("(round(([BTPDongBo]*(100))/[SoLuong],(0)))", false)
                .HasColumnName("PhanTramBTPDongBo");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.Vtid).HasColumnName("VTId");
        });

        modelBuilder.Entity<_002SoLuongXuatBo31122022>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("002_SoLuongXuatBo_31122022");

            entity.Property(e => e.Item).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.MaKeToan).HasMaxLength(50);
            entity.Property(e => e.TenVatTu).HasMaxLength(500);
        });
        modelBuilder.HasSequence("hibernate_sequence")
            .StartsAt(1000L)
            .IncrementsBy(50);
        modelBuilder.HasSequence("sequence_generator")
            .StartsAt(1050L)
            .IncrementsBy(50);

        modelBuilder.Entity<TargetResult>().HasNoKey();

        OnModelCreatingPartial(modelBuilder);

    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    public async Task<int> SoLuongMayRa(long dhId, int line, DateTime date)
    {
        var result = await this.Set<TargetResult>()
            .FromSqlRaw("EXEC FG_SoLuongMayRa @DHid = {0}, @chuyen_id = {1}, @ngay = {2}", dhId, line, date)
            .ToListAsync();

        return result.FirstOrDefault()?.SoLuongMayRa ?? 0;
    }

    public class TargetResult
    {
        public int SoLuongMayRa { get; set; }
    }
}
