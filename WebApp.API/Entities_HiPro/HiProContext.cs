using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApp.API.Entities_HiPro;

public partial class HiProContext : DbContext
{
    public HiProContext()
    {
    }

    public HiProContext(DbContextOptions<HiProContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<Analysis> Analyses { get; set; }

    public virtual DbSet<AuditDataItemPersistent> AuditDataItemPersistents { get; set; }

    public virtual DbSet<AuditedObjectWeakReference> AuditedObjectWeakReferences { get; set; }

    public virtual DbSet<BaoCaoChatLuong> BaoCaoChatLuongs { get; set; }

    public virtual DbSet<BaoCaoGiaTriChart> BaoCaoGiaTriCharts { get; set; }

    public virtual DbSet<BaoCaoNangSuat> BaoCaoNangSuats { get; set; }

    public virtual DbSet<BaoCaoNangSuatNgay> BaoCaoNangSuatNgays { get; set; }

    public virtual DbSet<BaoCaoNangSuatTest> BaoCaoNangSuatTests { get; set; }

    public virtual DbSet<BaoCaoPowerBiDatum> BaoCaoPowerBiData { get; set; }

    public virtual DbSet<BaoCaoPowerPiDataRowIndex> BaoCaoPowerPiDataRowIndices { get; set; }

    public virtual DbSet<BaoCaoUsd> BaoCaoUsds { get; set; }

    public virtual DbSet<BaoCaoUsdNgay> BaoCaoUsdNgays { get; set; }

    public virtual DbSet<BienBanKiemRap> BienBanKiemRaps { get; set; }

    public virtual DbSet<ButtonTracking> ButtonTrackings { get; set; }

    public virtual DbSet<ChBlank> ChBlanks { get; set; }

    public virtual DbSet<ChCauHinhMaSoPhieu> ChCauHinhMaSoPhieus { get; set; }

    public virtual DbSet<ChCauHinhZalo> ChCauHinhZalos { get; set; }

    public virtual DbSet<ChCauHinhZalo1> ChCauHinhZalos1 { get; set; }

    public virtual DbSet<ChCauHinhZaloUser> ChCauHinhZaloUsers { get; set; }

    public virtual DbSet<ChFileHieuSuat> ChFileHieuSuats { get; set; }

    public virtual DbSet<ChFilePro> ChFilePros { get; set; }

    public virtual DbSet<ChGomNhomChuyenBaoCao> ChGomNhomChuyenBaoCaos { get; set; }

    public virtual DbSet<ChHoSoCongTy> ChHoSoCongTies { get; set; }

    public virtual DbSet<ChKhaiBaoKeHoachUsd> ChKhaiBaoKeHoachUsds { get; set; }

    public virtual DbSet<ChKhaiBaoKeHoachUsdchuyen> ChKhaiBaoKeHoachUsdchuyens { get; set; }

    public virtual DbSet<ChKhaiBaoThoiGianLamViecChuyen> ChKhaiBaoThoiGianLamViecChuyens { get; set; }

    public virtual DbSet<ChNhomChuyenBaoCao> ChNhomChuyenBaoCaos { get; set; }

    public virtual DbSet<ChTimeShowVideo> ChTimeShowVideos { get; set; }

    public virtual DbSet<ChiTietPhieuYeuCauThietBiCongCuSanXuat> ChiTietPhieuYeuCauThietBiCongCuSanXuats { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<DashboardDatum> DashboardData { get; set; }

    public virtual DbSet<Databasechangelog> Databasechangelogs { get; set; }

    public virtual DbSet<Databasechangeloglock> Databasechangeloglocks { get; set; }

    public virtual DbSet<Device> Devices { get; set; }

    public virtual DbSet<DeviceToken> DeviceTokens { get; set; }

    public virtual DbSet<DmBacHeSo> DmBacHeSos { get; set; }

    public virtual DbSet<DmChiTiet> DmChiTiets { get; set; }

    public virtual DbSet<DmChucVu> DmChucVus { get; set; }

    public virtual DbSet<DmChungLoaiSanPham> DmChungLoaiSanPhams { get; set; }

    public virtual DbSet<DmChungLoaiThietBi> DmChungLoaiThietBis { get; set; }

    public virtual DbSet<DmChuyen> DmChuyens { get; set; }

    public virtual DbSet<DmCongCu> DmCongCus { get; set; }

    public virtual DbSet<DmCongDoan> DmCongDoans { get; set; }

    public virtual DbSet<DmCongDoanChuan> DmCongDoanChuans { get; set; }

    public virtual DbSet<DmCongDoanChuanSam> DmCongDoanChuanSams { get; set; }

    public virtual DbSet<DmCumCongDoan> DmCumCongDoans { get; set; }

    public virtual DbSet<DmDinhMuc> DmDinhMucs { get; set; }

    public virtual DbSet<DmGio> DmGios { get; set; }

    public virtual DbSet<DmHeSo> DmHeSos { get; set; }

    public virtual DbSet<DmHinhSanPham> DmHinhSanPhams { get; set; }

    public virtual DbSet<DmKhachHang> DmKhachHangs { get; set; }

    public virtual DbSet<DmLaoDong> DmLaoDongs { get; set; }

    public virtual DbSet<DmMua> DmMuas { get; set; }

    public virtual DbSet<DmNhomChungLoaiThietBi> DmNhomChungLoaiThietBis { get; set; }

    public virtual DbSet<DmPhongBan> DmPhongBans { get; set; }

    public virtual DbSet<DmQuyCach> DmQuyCaches { get; set; }

    public virtual DbSet<DmQuyCachCongCu> DmQuyCachCongCus { get; set; }

    public virtual DbSet<DmSanPham> DmSanPhams { get; set; }

    public virtual DbSet<DmSanPhamPo> DmSanPhamPos { get; set; }

    public virtual DbSet<DmSoKimTheoMay> DmSoKimTheoMays { get; set; }

    public virtual DbSet<DmThietBi> DmThietBis { get; set; }

    public virtual DbSet<DmThietBiSam> DmThietBiSams { get; set; }

    public virtual DbSet<DmThoiGian> DmThoiGians { get; set; }

    public virtual DbSet<DmThoiGianLamViec> DmThoiGianLamViecs { get; set; }

    public virtual DbSet<DmThongSoDoSanPhamMaster> DmThongSoDoSanPhamMasters { get; set; }

    public virtual DbSet<DmViTri> DmViTris { get; set; }

    public virtual DbSet<DmXiNghiep> DmXiNghieps { get; set; }

    public virtual DbSet<DoAm> DoAms { get; set; }

    public virtual DbSet<DoKimMd> DoKimMds { get; set; }

    public virtual DbSet<DungSai> DungSais { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeRole> EmployeeRoles { get; set; }

    public virtual DbSet<EmployeeRoleEmployeeRolesEmployeeEmployee> EmployeeRoleEmployeeRolesEmployeeEmployees { get; set; }

    public virtual DbSet<EmployeeTaiKhoanDmChuyenChuyen> EmployeeTaiKhoanDmChuyenChuyens { get; set; }

    public virtual DbSet<EmployeeTaiKhoanDmXiNghiepXiNghiep> EmployeeTaiKhoanDmXiNghiepXiNghieps { get; set; }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<FileDatum> FileData { get; set; }

    public virtual DbSet<GopYChatLuong> GopYChatLuongs { get; set; }

    public virtual DbSet<GroupTopic> GroupTopics { get; set; }

    public virtual DbSet<GyclKhacPhuc> GyclKhacPhucs { get; set; }

    public virtual DbSet<GyclQuyCachNpl> GyclQuyCachNpls { get; set; }

    public virtual DbSet<Hcategory> Hcategories { get; set; }

    public virtual DbSet<JhiAuthority> JhiAuthorities { get; set; }

    public virtual DbSet<JhiPersistentAuditEvent> JhiPersistentAuditEvents { get; set; }

    public virtual DbSet<JhiPersistentAuditEvtDatum> JhiPersistentAuditEvtData { get; set; }

    public virtual DbSet<JhiUser> JhiUsers { get; set; }

    public virtual DbSet<KhacPhucLoi> KhacPhucLois { get; set; }

    public virtual DbSet<KpiDefinition> KpiDefinitions { get; set; }

    public virtual DbSet<KpiHistoryItem> KpiHistoryItems { get; set; }

    public virtual DbSet<KpiInstance> KpiInstances { get; set; }

    public virtual DbSet<KpiScorecard> KpiScorecards { get; set; }

    public virtual DbSet<KpiScorecardScorecardsKpiInstanceIndicator> KpiScorecardScorecardsKpiInstanceIndicators { get; set; }

    public virtual DbSet<LibSoLuongPoKiem> LibSoLuongPoKiems { get; set; }

    public virtual DbSet<LogCapNhatSoLuongVaoChuyen> LogCapNhatSoLuongVaoChuyens { get; set; }

    public virtual DbSet<LogThongSoDo> LogThongSoDos { get; set; }

    public virtual DbSet<MaHangDaHoanTat> MaHangDaHoanTats { get; set; }

    public virtual DbSet<MapButtonAction> MapButtonActions { get; set; }

    public virtual DbSet<MapControlButton> MapControlButtons { get; set; }

    public virtual DbSet<ModelDifference> ModelDifferences { get; set; }

    public virtual DbSet<ModelDifferenceAspect> ModelDifferenceAspects { get; set; }

    public virtual DbSet<MucTieuNgayNhapTay> MucTieuNgayNhapTays { get; set; }

    public virtual DbSet<NdbThongSoDoSp> NdbThongSoDoSps { get; set; }

    public virtual DbSet<NdbThongSoDoSpPo> NdbThongSoDoSpPos { get; set; }

    public virtual DbSet<NdbThongSoDoSpSize> NdbThongSoDoSpSizes { get; set; }

    public virtual DbSet<NvButton> NvButtons { get; set; }

    public virtual DbSet<NvButtonTrackingType> NvButtonTrackingTypes { get; set; }

    public virtual DbSet<NvChuyenLcd> NvChuyenLcds { get; set; }

    public virtual DbSet<NvHeSoSoDoChuyen> NvHeSoSoDoChuyens { get; set; }

    public virtual DbSet<NvHeSoSoDoChuyenChiTiet> NvHeSoSoDoChuyenChiTiets { get; set; }

    public virtual DbSet<NvKeHoachSanXuat> NvKeHoachSanXuats { get; set; }

    public virtual DbSet<NvLaoDongNgay> NvLaoDongNgays { get; set; }

    public virtual DbSet<NvLaoDongNgayChiTiet> NvLaoDongNgayChiTiets { get; set; }

    public virtual DbSet<NvLaoDongNgayChiTietLaoDong> NvLaoDongNgayChiTietLaoDongs { get; set; }

    public virtual DbSet<NvNhapChiTietNangSuat> NvNhapChiTietNangSuats { get; set; }

    public virtual DbSet<NvNhapChiTietNangSuatMaster> NvNhapChiTietNangSuatMasters { get; set; }

    public virtual DbSet<NvQuiTrinhCongNghe> NvQuiTrinhCongNghes { get; set; }

    public virtual DbSet<NvQuiTrinhCongNgheChiTiet> NvQuiTrinhCongNgheChiTiets { get; set; }

    public virtual DbSet<NvQuiTrinhCongNgheDonGiaChiTiet> NvQuiTrinhCongNgheDonGiaChiTiets { get; set; }

    public virtual DbSet<NvQuiTrinhCongNgheDonGium> NvQuiTrinhCongNgheDonGia { get; set; }

    public virtual DbSet<NvSoDoChuyen> NvSoDoChuyens { get; set; }

    public virtual DbSet<NvSoDoChuyenFile> NvSoDoChuyenFiles { get; set; }

    public virtual DbSet<NvSoDoChuyenFileVersion> NvSoDoChuyenFileVersions { get; set; }

    public virtual DbSet<NvSoDoChuyenKhaiBaoDinhMuc> NvSoDoChuyenKhaiBaoDinhMucs { get; set; }

    public virtual DbSet<NvSoDoChuyenMuiTen> NvSoDoChuyenMuiTens { get; set; }

    public virtual DbSet<NvSoDoChuyenTram> NvSoDoChuyenTrams { get; set; }

    public virtual DbSet<NvSoDoChuyenTramChungLoaiThietBi> NvSoDoChuyenTramChungLoaiThietBis { get; set; }

    public virtual DbSet<NvSoDoChuyenTramCongDoan> NvSoDoChuyenTramCongDoans { get; set; }

    public virtual DbSet<NvSoDoChuyenTramLaoDong> NvSoDoChuyenTramLaoDongs { get; set; }

    public virtual DbSet<NvSoDoChuyenTramSoMayThietBi> NvSoDoChuyenTramSoMayThietBis { get; set; }

    public virtual DbSet<NvSoDoChuyenTramSoMayThietBiBanHanh> NvSoDoChuyenTramSoMayThietBiBanHanhs { get; set; }

    public virtual DbSet<NvSoDoChuyenTramThietBiHoTro> NvSoDoChuyenTramThietBiHoTros { get; set; }

    public virtual DbSet<Party> Parties { get; set; }

    public virtual DbSet<PermissionPolicyActionPermissionObject> PermissionPolicyActionPermissionObjects { get; set; }

    public virtual DbSet<PermissionPolicyMemberPermissionsObject> PermissionPolicyMemberPermissionsObjects { get; set; }

    public virtual DbSet<PermissionPolicyNavigationPermissionsObject> PermissionPolicyNavigationPermissionsObjects { get; set; }

    public virtual DbSet<PermissionPolicyObjectPermissionsObject> PermissionPolicyObjectPermissionsObjects { get; set; }

    public virtual DbSet<PermissionPolicyRole> PermissionPolicyRoles { get; set; }

    public virtual DbSet<PermissionPolicyTypePermissionsObject> PermissionPolicyTypePermissionsObjects { get; set; }

    public virtual DbSet<PermissionPolicyUser> PermissionPolicyUsers { get; set; }

    public virtual DbSet<PermissionPolicyUserUsersPermissionPolicyRoleRole> PermissionPolicyUserUsersPermissionPolicyRoleRoles { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<PhanQuyen> PhanQuyens { get; set; }

    public virtual DbSet<PhieuYeuCauThietBiCongCuSanXuat> PhieuYeuCauThietBiCongCuSanXuats { get; set; }

    public virtual DbSet<PhoneNumber> PhoneNumbers { get; set; }

    public virtual DbSet<ProAql> ProAqls { get; set; }

    public virtual DbSet<ProBienBanKiemRap> ProBienBanKiemRaps { get; set; }

    public virtual DbSet<ProBienBanKiemRapChiTiet> ProBienBanKiemRapChiTiets { get; set; }

    public virtual DbSet<ProCapNhatGiaChoMaHang> ProCapNhatGiaChoMaHangs { get; set; }

    public virtual DbSet<ProCapNhatKeHoachTrongNgay> ProCapNhatKeHoachTrongNgays { get; set; }

    public virtual DbSet<ProCaptionNgoaiGioNgay> ProCaptionNgoaiGioNgays { get; set; }

    public virtual DbSet<ProCheckPoint> ProCheckPoints { get; set; }

    public virtual DbSet<ProChungLoaiSanPham> ProChungLoaiSanPhams { get; set; }

    public virtual DbSet<ProChuyen> ProChuyens { get; set; }

    public virtual DbSet<ProCongDoan> ProCongDoans { get; set; }

    public virtual DbSet<ProCongTy> ProCongTies { get; set; }

    public virtual DbSet<ProCumLoi> ProCumLois { get; set; }

    public virtual DbSet<ProFinal> ProFinals { get; set; }

    public virtual DbSet<ProFinalChiTietLoi> ProFinalChiTietLois { get; set; }

    public virtual DbSet<ProGiaMaHang> ProGiaMaHangs { get; set; }

    public virtual DbSet<ProGioLamViec> ProGioLamViecs { get; set; }

    public virtual DbSet<ProHeso> ProHesos { get; set; }

    public virtual DbSet<ProIssue> ProIssues { get; set; }

    public virtual DbSet<ProIssueCumLoi> ProIssueCumLois { get; set; }

    public virtual DbSet<ProIssueLoi> ProIssueLois { get; set; }

    public virtual DbSet<ProKeHoachSanXuat> ProKeHoachSanXuats { get; set; }

    public virtual DbSet<ProKeHoachSanXuatChiTietMau> ProKeHoachSanXuatChiTietMaus { get; set; }

    public virtual DbSet<ProKhachHang> ProKhachHangs { get; set; }

    public virtual DbSet<ProKiemKiemVuot> ProKiemKiemVuots { get; set; }

    public virtual DbSet<ProLaoDongHeSo1> ProLaoDongHeSos1 { get; set; }

    public virtual DbSet<ProLaoDongLichSuChuyen> ProLaoDongLichSuChuyens { get; set; }

    public virtual DbSet<ProLaodongChamcong> ProLaodongChamcongs { get; set; }

    public virtual DbSet<ProLaodongHeso> ProLaodongHesos { get; set; }

    public virtual DbSet<ProLoaiChuyen> ProLoaiChuyens { get; set; }

    public virtual DbSet<ProLogGapXep> ProLogGapXeps { get; set; }

    public virtual DbSet<ProLoi> ProLois { get; set; }

    public virtual DbSet<ProMaLoiRefinalFinal> ProMaLoiRefinalFinals { get; set; }

    public virtual DbSet<ProMucTieuNgayCapNhatTay> ProMucTieuNgayCapNhatTays { get; set; }

    public virtual DbSet<ProNhaMay> ProNhaMays { get; set; }

    public virtual DbSet<ProNhomCongDoan> ProNhomCongDoans { get; set; }

    public virtual DbSet<ProNscl> ProNscls { get; set; }

    public virtual DbSet<ProNsclBosungBiMatDuLieu> ProNsclBosungBiMatDuLieus { get; set; }

    public virtual DbSet<ProNsclChiTietLoi> ProNsclChiTietLois { get; set; }

    public virtual DbSet<ProNsclLuyke> ProNsclLuykes { get; set; }

    public virtual DbSet<ProRefinal> ProRefinals { get; set; }

    public virtual DbSet<ProRefinalCc> ProRefinalCcs { get; set; }

    public virtual DbSet<ProRefinalCcChiTietLoi> ProRefinalCcChiTietLois { get; set; }

    public virtual DbSet<ProRefinalChiTietLoi> ProRefinalChiTietLois { get; set; }

    public virtual DbSet<ProSanPham> ProSanPhams { get; set; }

    public virtual DbSet<ProSoBamAnLuong> ProSoBamAnLuongs { get; set; }

    public virtual DbSet<ProTaiKhoanCheckPoint> ProTaiKhoanCheckPoints { get; set; }

    public virtual DbSet<ProTenMua> ProTenMuas { get; set; }

    public virtual DbSet<QuyCachDo> QuyCachDos { get; set; }

    public virtual DbSet<QuyCachNpl> QuyCachNpls { get; set; }

    public virtual DbSet<QuyCachThietBi> QuyCachThietBis { get; set; }

    public virtual DbSet<ReportDataV2> ReportDataV2s { get; set; }

    public virtual DbSet<Resource> Resources { get; set; }

    public virtual DbSet<ResourceResourcesEventEvent> ResourceResourcesEventEvents { get; set; }

    public virtual DbSet<Sequence> Sequences { get; set; }

    public virtual DbSet<SoLuongHangKiem> SoLuongHangKiems { get; set; }

    public virtual DbSet<SysFile> SysFiles { get; set; }

    public virtual DbSet<SysFunction> SysFunctions { get; set; }

    public virtual DbSet<SysGroupModule> SysGroupModules { get; set; }

    public virtual DbSet<SysModule> SysModules { get; set; }

    public virtual DbSet<SysPermission> SysPermissions { get; set; }

    public virtual DbSet<SysRoleHasFunction> SysRoleHasFunctions { get; set; }

    public virtual DbSet<ThongSoDo> ThongSoDos { get; set; }

    public virtual DbSet<ThongSoDoSp> ThongSoDoSps { get; set; }

    public virtual DbSet<ThongSoDoSpPo> ThongSoDoSpPos { get; set; }

    public virtual DbSet<ThongSoDoSpSize> ThongSoDoSpSizes { get; set; }

    public virtual DbSet<ThongSoDoSpSizeMaster> ThongSoDoSpSizeMasters { get; set; }

    public virtual DbSet<ThongSoThucThi> ThongSoThucThis { get; set; }

    public virtual DbSet<ThuVienLoi> ThuVienLois { get; set; }

    public virtual DbSet<Tracking> Trackings { get; set; }

    public virtual DbSet<TyLeHoanThanhThangTruocCuaChuyen> TyLeHoanThanhThangTruocCuaChuyens { get; set; }

    public virtual DbSet<Video> Videos { get; set; }

    public virtual DbSet<WebNangSuatTaiKhoan> WebNangSuatTaiKhoans { get; set; }

    public virtual DbSet<WebNangSuatTaiKhoanChucNang> WebNangSuatTaiKhoanChucNangs { get; set; }

    public virtual DbSet<XpoInstanceKey> XpoInstanceKeys { get; set; }

    public virtual DbSet<XpoRunningWorkflowInstanceInfo> XpoRunningWorkflowInstanceInfos { get; set; }

    public virtual DbSet<XpoStartWorkflowRequest> XpoStartWorkflowRequests { get; set; }

    public virtual DbSet<XpoTrackingRecord> XpoTrackingRecords { get; set; }

    public virtual DbSet<XpoUserActivityVersion> XpoUserActivityVersions { get; set; }

    public virtual DbSet<XpoWorkflowDefinition> XpoWorkflowDefinitions { get; set; }

    public virtual DbSet<XpoWorkflowInstance> XpoWorkflowInstances { get; set; }

    public virtual DbSet<XpoWorkflowInstanceControlCommandRequest> XpoWorkflowInstanceControlCommandRequests { get; set; }

    public virtual DbSet<XpobjectType> XpobjectTypes { get; set; }

    public virtual DbSet<XpweakReference> XpweakReferences { get; set; }

    public virtual DbSet<XuLyBoSungMayRa> XuLyBoSungMayRas { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Data Source=113.161.232.169,1012;Initial Catalog=HiPro;User ID=sa;Password=P@ssw0rd; encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("Address");

            entity.HasIndex(e => e.Country, "iCountry_Address");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_Address");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.StateProvince).HasMaxLength(100);
            entity.Property(e => e.Street).HasMaxLength(100);
            entity.Property(e => e.ZipPostal).HasMaxLength(100);

            entity.HasOne(d => d.CountryNavigation).WithMany(p => p.Addresses)
                .HasForeignKey(d => d.Country)
                .HasConstraintName("FK_Address_Country");
        });

        modelBuilder.Entity<Analysis>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("Analysis");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_Analysis");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<AuditDataItemPersistent>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("AuditDataItemPersistent");

            entity.HasIndex(e => e.AuditedObject, "iAuditedObject_AuditDataItemPersistent");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_AuditDataItemPersistent");

            entity.HasIndex(e => e.ModifiedOn, "iModifiedOn_AuditDataItemPersistent");

            entity.HasIndex(e => e.NewObject, "iNewObject_AuditDataItemPersistent");

            entity.HasIndex(e => e.OldObject, "iOldObject_AuditDataItemPersistent");

            entity.HasIndex(e => e.OperationType, "iOperationType_AuditDataItemPersistent");

            entity.HasIndex(e => e.UserName, "iUserName_AuditDataItemPersistent");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(2048);
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.NewValue).HasMaxLength(1024);
            entity.Property(e => e.OldValue).HasMaxLength(1024);
            entity.Property(e => e.OperationType).HasMaxLength(100);
            entity.Property(e => e.PropertyName).HasMaxLength(100);
            entity.Property(e => e.UserName).HasMaxLength(100);

            entity.HasOne(d => d.AuditedObjectNavigation).WithMany(p => p.AuditDataItemPersistents)
                .HasForeignKey(d => d.AuditedObject)
                .HasConstraintName("FK_AuditDataItemPersistent_AuditedObject");

            entity.HasOne(d => d.NewObjectNavigation).WithMany(p => p.AuditDataItemPersistentNewObjectNavigations)
                .HasForeignKey(d => d.NewObject)
                .HasConstraintName("FK_AuditDataItemPersistent_NewObject");

            entity.HasOne(d => d.OldObjectNavigation).WithMany(p => p.AuditDataItemPersistentOldObjectNavigations)
                .HasForeignKey(d => d.OldObject)
                .HasConstraintName("FK_AuditDataItemPersistent_OldObject");
        });

        modelBuilder.Entity<AuditedObjectWeakReference>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("AuditedObjectWeakReference");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.DisplayName).HasMaxLength(250);

            entity.HasOne(d => d.OidNavigation).WithOne(p => p.AuditedObjectWeakReference)
                .HasForeignKey<AuditedObjectWeakReference>(d => d.Oid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AuditedObjectWeakReference_Oid");
        });

        modelBuilder.Entity<BaoCaoChatLuong>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BaoCao_ChatLuong");

            entity.Property(e => e.Line)
                .HasMaxLength(500)
                .HasColumnName("line");
            entity.Property(e => e.Line1)
                .HasMaxLength(500)
                .HasColumnName("line1");
            entity.Property(e => e.Line10)
                .HasMaxLength(500)
                .HasColumnName("line10");
            entity.Property(e => e.Line1001)
                .HasMaxLength(500)
                .HasColumnName("line1001");
            entity.Property(e => e.Line11)
                .HasMaxLength(500)
                .HasColumnName("line11");
            entity.Property(e => e.Line12)
                .HasMaxLength(500)
                .HasColumnName("line12");
            entity.Property(e => e.Line13)
                .HasMaxLength(500)
                .HasColumnName("line13");
            entity.Property(e => e.Line14)
                .HasMaxLength(500)
                .HasColumnName("line14");
            entity.Property(e => e.Line15)
                .HasMaxLength(500)
                .HasColumnName("line15");
            entity.Property(e => e.Line16)
                .HasMaxLength(500)
                .HasColumnName("line16");
            entity.Property(e => e.Line17)
                .HasMaxLength(500)
                .HasColumnName("line17");
            entity.Property(e => e.Line18)
                .HasMaxLength(500)
                .HasColumnName("line18");
            entity.Property(e => e.Line19)
                .HasMaxLength(500)
                .HasColumnName("line19");
            entity.Property(e => e.Line2)
                .HasMaxLength(500)
                .HasColumnName("line2");
            entity.Property(e => e.Line20)
                .HasMaxLength(500)
                .HasColumnName("line20");
            entity.Property(e => e.Line2001)
                .HasMaxLength(500)
                .HasColumnName("line2001");
            entity.Property(e => e.Line21)
                .HasMaxLength(500)
                .HasColumnName("line21");
            entity.Property(e => e.Line22)
                .HasMaxLength(500)
                .HasColumnName("line22");
            entity.Property(e => e.Line23)
                .HasMaxLength(500)
                .HasColumnName("line23");
            entity.Property(e => e.Line24)
                .HasMaxLength(500)
                .HasColumnName("line24");
            entity.Property(e => e.Line25)
                .HasMaxLength(500)
                .HasColumnName("line25");
            entity.Property(e => e.Line26)
                .HasMaxLength(500)
                .HasColumnName("line26");
            entity.Property(e => e.Line27)
                .HasMaxLength(500)
                .HasColumnName("line27");
            entity.Property(e => e.Line28)
                .HasMaxLength(500)
                .HasColumnName("line28");
            entity.Property(e => e.Line29)
                .HasMaxLength(500)
                .HasColumnName("line29");
            entity.Property(e => e.Line3)
                .HasMaxLength(500)
                .HasColumnName("line3");
            entity.Property(e => e.Line30)
                .HasMaxLength(500)
                .HasColumnName("line30");
            entity.Property(e => e.Line31)
                .HasMaxLength(500)
                .HasColumnName("line31");
            entity.Property(e => e.Line32)
                .HasMaxLength(500)
                .HasColumnName("line32");
            entity.Property(e => e.Line33)
                .HasMaxLength(500)
                .HasColumnName("line33");
            entity.Property(e => e.Line34)
                .HasMaxLength(500)
                .HasColumnName("line34");
            entity.Property(e => e.Line35)
                .HasMaxLength(500)
                .HasColumnName("line35");
            entity.Property(e => e.Line36)
                .HasMaxLength(500)
                .HasColumnName("line36");
            entity.Property(e => e.Line37)
                .HasMaxLength(500)
                .HasColumnName("line37");
            entity.Property(e => e.Line38)
                .HasMaxLength(500)
                .HasColumnName("line38");
            entity.Property(e => e.Line39)
                .HasMaxLength(500)
                .HasColumnName("line39");
            entity.Property(e => e.Line4)
                .HasMaxLength(500)
                .HasColumnName("line4");
            entity.Property(e => e.Line40)
                .HasMaxLength(500)
                .HasColumnName("line40");
            entity.Property(e => e.Line41)
                .HasMaxLength(500)
                .HasColumnName("line41");
            entity.Property(e => e.Line42)
                .HasMaxLength(500)
                .HasColumnName("line42");
            entity.Property(e => e.Line43)
                .HasMaxLength(500)
                .HasColumnName("line43");
            entity.Property(e => e.Line44)
                .HasMaxLength(500)
                .HasColumnName("line44");
            entity.Property(e => e.Line5)
                .HasMaxLength(500)
                .HasColumnName("line5");
            entity.Property(e => e.Line6)
                .HasMaxLength(500)
                .HasColumnName("line6");
            entity.Property(e => e.Line63)
                .HasMaxLength(500)
                .HasColumnName("line63");
            entity.Property(e => e.Line7)
                .HasMaxLength(500)
                .HasColumnName("line7");
            entity.Property(e => e.Line8)
                .HasMaxLength(500)
                .HasColumnName("line8");
            entity.Property(e => e.Line9)
                .HasMaxLength(500)
                .HasColumnName("line9");
        });

        modelBuilder.Entity<BaoCaoGiaTriChart>(entity =>
        {
            entity.ToTable("BaoCao_GiaTri_Chart");

            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.Date).HasMaxLength(50);
            entity.Property(e => e.Parent).HasMaxLength(50);
        });

        modelBuilder.Entity<BaoCaoNangSuat>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BaoCao_NangSuat");

            entity.Property(e => e.Line)
                .HasMaxLength(500)
                .HasColumnName("line");
            entity.Property(e => e.Line1)
                .HasMaxLength(500)
                .HasColumnName("line1");
            entity.Property(e => e.Line10)
                .HasMaxLength(500)
                .HasColumnName("line10");
            entity.Property(e => e.Line11)
                .HasMaxLength(500)
                .HasColumnName("line11");
            entity.Property(e => e.Line12)
                .HasMaxLength(500)
                .HasColumnName("line12");
            entity.Property(e => e.Line13)
                .HasMaxLength(500)
                .HasColumnName("line13");
            entity.Property(e => e.Line14)
                .HasMaxLength(500)
                .HasColumnName("line14");
            entity.Property(e => e.Line15)
                .HasMaxLength(500)
                .HasColumnName("line15");
            entity.Property(e => e.Line16)
                .HasMaxLength(500)
                .HasColumnName("line16");
            entity.Property(e => e.Line17)
                .HasMaxLength(500)
                .HasColumnName("line17");
            entity.Property(e => e.Line18)
                .HasMaxLength(500)
                .HasColumnName("line18");
            entity.Property(e => e.Line19)
                .HasMaxLength(500)
                .HasColumnName("line19");
            entity.Property(e => e.Line2)
                .HasMaxLength(500)
                .HasColumnName("line2");
            entity.Property(e => e.Line20)
                .HasMaxLength(500)
                .HasColumnName("line20");
            entity.Property(e => e.Line21)
                .HasMaxLength(500)
                .HasColumnName("line21");
            entity.Property(e => e.Line22)
                .HasMaxLength(500)
                .HasColumnName("line22");
            entity.Property(e => e.Line23)
                .HasMaxLength(500)
                .HasColumnName("line23");
            entity.Property(e => e.Line24)
                .HasMaxLength(500)
                .HasColumnName("line24");
            entity.Property(e => e.Line25)
                .HasMaxLength(500)
                .HasColumnName("line25");
            entity.Property(e => e.Line26)
                .HasMaxLength(500)
                .HasColumnName("line26");
            entity.Property(e => e.Line27)
                .HasMaxLength(500)
                .HasColumnName("line27");
            entity.Property(e => e.Line28)
                .HasMaxLength(500)
                .HasColumnName("line28");
            entity.Property(e => e.Line29)
                .HasMaxLength(500)
                .HasColumnName("line29");
            entity.Property(e => e.Line3)
                .HasMaxLength(500)
                .HasColumnName("line3");
            entity.Property(e => e.Line30)
                .HasMaxLength(500)
                .HasColumnName("line30");
            entity.Property(e => e.Line31)
                .HasMaxLength(500)
                .HasColumnName("line31");
            entity.Property(e => e.Line4)
                .HasMaxLength(500)
                .HasColumnName("line4");
            entity.Property(e => e.Line5)
                .HasMaxLength(500)
                .HasColumnName("line5");
            entity.Property(e => e.Line6)
                .HasMaxLength(500)
                .HasColumnName("line6");
            entity.Property(e => e.Line7)
                .HasMaxLength(500)
                .HasColumnName("line7");
            entity.Property(e => e.Line8)
                .HasMaxLength(500)
                .HasColumnName("line8");
            entity.Property(e => e.Line9)
                .HasMaxLength(500)
                .HasColumnName("line9");
        });

        modelBuilder.Entity<BaoCaoNangSuatNgay>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BaoCao_NangSuat_Ngay");

            entity.Property(e => e.IsUpdateCaption).HasColumnName("isUpdateCaption");
            entity.Property(e => e.Line)
                .HasMaxLength(500)
                .HasColumnName("line");
            entity.Property(e => e.Line1)
                .HasMaxLength(500)
                .HasColumnName("line1");
            entity.Property(e => e.Line10)
                .HasMaxLength(500)
                .HasColumnName("line10");
            entity.Property(e => e.Line1001)
                .HasMaxLength(500)
                .HasColumnName("line1001");
            entity.Property(e => e.Line11)
                .HasMaxLength(500)
                .HasColumnName("line11");
            entity.Property(e => e.Line12)
                .HasMaxLength(500)
                .HasColumnName("line12");
            entity.Property(e => e.Line13)
                .HasMaxLength(500)
                .HasColumnName("line13");
            entity.Property(e => e.Line14)
                .HasMaxLength(500)
                .HasColumnName("line14");
            entity.Property(e => e.Line15)
                .HasMaxLength(500)
                .HasColumnName("line15");
            entity.Property(e => e.Line16)
                .HasMaxLength(500)
                .HasColumnName("line16");
            entity.Property(e => e.Line17)
                .HasMaxLength(500)
                .HasColumnName("line17");
            entity.Property(e => e.Line18)
                .HasMaxLength(500)
                .HasColumnName("line18");
            entity.Property(e => e.Line19)
                .HasMaxLength(500)
                .HasColumnName("line19");
            entity.Property(e => e.Line2)
                .HasMaxLength(500)
                .HasColumnName("line2");
            entity.Property(e => e.Line20)
                .HasMaxLength(500)
                .HasColumnName("line20");
            entity.Property(e => e.Line2001)
                .HasMaxLength(500)
                .HasColumnName("line2001");
            entity.Property(e => e.Line21)
                .HasMaxLength(500)
                .HasColumnName("line21");
            entity.Property(e => e.Line22)
                .HasMaxLength(500)
                .HasColumnName("line22");
            entity.Property(e => e.Line23)
                .HasMaxLength(500)
                .HasColumnName("line23");
            entity.Property(e => e.Line24)
                .HasMaxLength(500)
                .HasColumnName("line24");
            entity.Property(e => e.Line25)
                .HasMaxLength(500)
                .HasColumnName("line25");
            entity.Property(e => e.Line26)
                .HasMaxLength(500)
                .HasColumnName("line26");
            entity.Property(e => e.Line27)
                .HasMaxLength(500)
                .HasColumnName("line27");
            entity.Property(e => e.Line28)
                .HasMaxLength(500)
                .HasColumnName("line28");
            entity.Property(e => e.Line29)
                .HasMaxLength(500)
                .HasColumnName("line29");
            entity.Property(e => e.Line3)
                .HasMaxLength(500)
                .HasColumnName("line3");
            entity.Property(e => e.Line30)
                .HasMaxLength(500)
                .HasColumnName("line30");
            entity.Property(e => e.Line31)
                .HasMaxLength(500)
                .HasColumnName("line31");
            entity.Property(e => e.Line32)
                .HasMaxLength(500)
                .HasColumnName("line32");
            entity.Property(e => e.Line33)
                .HasMaxLength(500)
                .HasColumnName("line33");
            entity.Property(e => e.Line34)
                .HasMaxLength(500)
                .HasColumnName("line34");
            entity.Property(e => e.Line35)
                .HasMaxLength(500)
                .HasColumnName("line35");
            entity.Property(e => e.Line36)
                .HasMaxLength(500)
                .HasColumnName("line36");
            entity.Property(e => e.Line37)
                .HasMaxLength(500)
                .HasColumnName("line37");
            entity.Property(e => e.Line38)
                .HasMaxLength(500)
                .HasColumnName("line38");
            entity.Property(e => e.Line39)
                .HasMaxLength(500)
                .HasColumnName("line39");
            entity.Property(e => e.Line4)
                .HasMaxLength(500)
                .HasColumnName("line4");
            entity.Property(e => e.Line40)
                .HasMaxLength(500)
                .HasColumnName("line40");
            entity.Property(e => e.Line41)
                .HasMaxLength(500)
                .HasColumnName("line41");
            entity.Property(e => e.Line42)
                .HasMaxLength(500)
                .HasColumnName("line42");
            entity.Property(e => e.Line43)
                .HasMaxLength(500)
                .HasColumnName("line43");
            entity.Property(e => e.Line44)
                .HasMaxLength(500)
                .HasColumnName("line44");
            entity.Property(e => e.Line5)
                .HasMaxLength(500)
                .HasColumnName("line5");
            entity.Property(e => e.Line6)
                .HasMaxLength(500)
                .HasColumnName("line6");
            entity.Property(e => e.Line62)
                .HasMaxLength(500)
                .HasColumnName("line62");
            entity.Property(e => e.Line7)
                .HasMaxLength(500)
                .HasColumnName("line7");
            entity.Property(e => e.Line8)
                .HasMaxLength(500)
                .HasColumnName("line8");
            entity.Property(e => e.Line9)
                .HasMaxLength(500)
                .HasColumnName("line9");
            entity.Property(e => e.Ngay).HasColumnType("datetime");
            entity.Property(e => e.Stt).HasColumnName("STT");
        });

        modelBuilder.Entity<BaoCaoNangSuatTest>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BaoCao_NangSuat_Test");

            entity.Property(e => e.Line)
                .HasMaxLength(500)
                .HasColumnName("line");
            entity.Property(e => e.Line1)
                .HasMaxLength(500)
                .HasColumnName("line1");
            entity.Property(e => e.Line10)
                .HasMaxLength(500)
                .HasColumnName("line10");
            entity.Property(e => e.Line11)
                .HasMaxLength(500)
                .HasColumnName("line11");
            entity.Property(e => e.Line12)
                .HasMaxLength(500)
                .HasColumnName("line12");
            entity.Property(e => e.Line13)
                .HasMaxLength(500)
                .HasColumnName("line13");
            entity.Property(e => e.Line14)
                .HasMaxLength(500)
                .HasColumnName("line14");
            entity.Property(e => e.Line15)
                .HasMaxLength(500)
                .HasColumnName("line15");
            entity.Property(e => e.Line16)
                .HasMaxLength(500)
                .HasColumnName("line16");
            entity.Property(e => e.Line17)
                .HasMaxLength(500)
                .HasColumnName("line17");
            entity.Property(e => e.Line18)
                .HasMaxLength(500)
                .HasColumnName("line18");
            entity.Property(e => e.Line19)
                .HasMaxLength(500)
                .HasColumnName("line19");
            entity.Property(e => e.Line2)
                .HasMaxLength(500)
                .HasColumnName("line2");
            entity.Property(e => e.Line20)
                .HasMaxLength(500)
                .HasColumnName("line20");
            entity.Property(e => e.Line21)
                .HasMaxLength(500)
                .HasColumnName("line21");
            entity.Property(e => e.Line22)
                .HasMaxLength(500)
                .HasColumnName("line22");
            entity.Property(e => e.Line23)
                .HasMaxLength(500)
                .HasColumnName("line23");
            entity.Property(e => e.Line24)
                .HasMaxLength(500)
                .HasColumnName("line24");
            entity.Property(e => e.Line25)
                .HasMaxLength(500)
                .HasColumnName("line25");
            entity.Property(e => e.Line26)
                .HasMaxLength(500)
                .HasColumnName("line26");
            entity.Property(e => e.Line27)
                .HasMaxLength(500)
                .HasColumnName("line27");
            entity.Property(e => e.Line28)
                .HasMaxLength(500)
                .HasColumnName("line28");
            entity.Property(e => e.Line29)
                .HasMaxLength(500)
                .HasColumnName("line29");
            entity.Property(e => e.Line3)
                .HasMaxLength(500)
                .HasColumnName("line3");
            entity.Property(e => e.Line30)
                .HasMaxLength(500)
                .HasColumnName("line30");
            entity.Property(e => e.Line31)
                .HasMaxLength(500)
                .HasColumnName("line31");
            entity.Property(e => e.Line4)
                .HasMaxLength(500)
                .HasColumnName("line4");
            entity.Property(e => e.Line5)
                .HasMaxLength(500)
                .HasColumnName("line5");
            entity.Property(e => e.Line6)
                .HasMaxLength(500)
                .HasColumnName("line6");
            entity.Property(e => e.Line7)
                .HasMaxLength(500)
                .HasColumnName("line7");
            entity.Property(e => e.Line8)
                .HasMaxLength(500)
                .HasColumnName("line8");
            entity.Property(e => e.Line9)
                .HasMaxLength(500)
                .HasColumnName("line9");
        });

        modelBuilder.Entity<BaoCaoPowerBiDatum>(entity =>
        {
            entity.ToTable("BaoCao_PowerBi_Data");

            entity.Property(e => e.BatDau).HasColumnType("datetime");
            entity.Property(e => e.Chuyen).HasMaxLength(4);
            entity.Property(e => e.KetThuc).HasColumnType("datetime");
            entity.Property(e => e.KhachHang).HasMaxLength(500);
            entity.Property(e => e.LaoDongSdc).HasColumnName("LaoDongSDC");
            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.NgayThang).HasColumnType("datetime");
            entity.Property(e => e.Usdngay).HasColumnName("USDNgay");
        });

        modelBuilder.Entity<BaoCaoPowerPiDataRowIndex>(entity =>
        {
            entity.ToTable("BaoCao_PowerPI_Data_RowIndex");

            entity.Property(e => e.MaChuyen).HasMaxLength(50);
        });

        modelBuilder.Entity<BaoCaoUsd>(entity =>
        {
            entity.ToTable("BaoCao_USD");

            entity.Property(e => e.Chuyen).HasMaxLength(250);
            entity.Property(e => e.IdKhsx).HasColumnName("idKHSX");
            entity.Property(e => e.IsActived).HasColumnName("isActived");
            entity.Property(e => e.MaHang).HasMaxLength(250);
        });

        modelBuilder.Entity<BaoCaoUsdNgay>(entity =>
        {
            entity.ToTable("BaoCao_USD_Ngay");

            entity.Property(e => e.Chuyen).HasMaxLength(250);
            entity.Property(e => e.IdKhsx).HasColumnName("idKHSX");
            entity.Property(e => e.IsActived).HasColumnName("isActived");
            entity.Property(e => e.MaHang).HasMaxLength(250);
        });

        modelBuilder.Entity<BienBanKiemRap>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("BienBanKiemRap");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_BienBanKiemRap");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
        });

        modelBuilder.Entity<ButtonTracking>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_BUTTON_TRACKING");

            entity.ToTable("button_tracking");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CurrentAliasState).HasColumnName("current_alias_state");
            entity.Property(e => e.TrackingId).HasColumnName("tracking_id");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("update_date");
        });

        modelBuilder.Entity<ChBlank>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("CH_Blank");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_CH_Blank");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_CH_Blank");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.TenCongTy).HasMaxLength(100);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ChBlankCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_CH_Blank_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.ChBlankUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_CH_Blank_UpdatedBy");
        });

        modelBuilder.Entity<ChCauHinhMaSoPhieu>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("CH_CauHinhMaSoPhieu");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_CH_CauHinhMaSoPhieu");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_CH_CauHinhMaSoPhieu");

            entity.HasIndex(e => e.TenTable, "iTenTable_CH_CauHinhMaSoPhieu").IsUnique();

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_CH_CauHinhMaSoPhieu");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Prefix).HasMaxLength(100);
            entity.Property(e => e.TenTable).HasMaxLength(100);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ChCauHinhMaSoPhieuCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_CH_CauHinhMaSoPhieu_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.ChCauHinhMaSoPhieuUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_CH_CauHinhMaSoPhieu_UpdatedBy");
        });

        modelBuilder.Entity<ChCauHinhZalo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ch_cau_hinh_zalo");

            entity.Property(e => e.AccessToken)
                .HasMaxLength(500)
                .HasColumnName("access_token");
            entity.Property(e => e.AppId).HasColumnName("app_id");
            entity.Property(e => e.ExpireTime)
                .HasColumnType("datetime")
                .HasColumnName("expire_time");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.RefreshToken)
                .HasMaxLength(500)
                .HasColumnName("refresh_token");
            entity.Property(e => e.SecretKey)
                .HasMaxLength(500)
                .HasColumnName("secret_key");
            entity.Property(e => e.ZaloOa)
                .HasMaxLength(500)
                .HasColumnName("zalo_oa");
        });

        modelBuilder.Entity<ChCauHinhZalo1>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_DM_CauHinhZalo");

            entity.ToTable("CH_CauHinhZalo");

            entity.Property(e => e.ExpireTime).HasColumnType("datetime");
            entity.Property(e => e.ZaloOa).HasColumnName("ZaloOA");
        });

        modelBuilder.Entity<ChCauHinhZaloUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_DM_CauHinhZalo_User");

            entity.ToTable("CH_CauHinhZalo_User");

            entity.Property(e => e.ChucNang).HasMaxLength(200);
            entity.Property(e => e.TaiKhoan).HasMaxLength(200);
            entity.Property(e => e.TenZalo).HasMaxLength(500);
        });

        modelBuilder.Entity<ChFileHieuSuat>(entity =>
        {
            entity.ToTable("CH_FileHieuSuat");

            entity.Property(e => e.NgayThang).HasMaxLength(50);
            entity.Property(e => e.TenFile).HasMaxLength(50);
        });

        modelBuilder.Entity<ChFilePro>(entity =>
        {
            entity.ToTable("CH_FilePro");

            entity.Property(e => e.NgayThang).HasMaxLength(50);
            entity.Property(e => e.TenFile).HasMaxLength(50);
        });

        modelBuilder.Entity<ChGomNhomChuyenBaoCao>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("CH_GomNhomChuyenBaoCao");

            entity.HasIndex(e => e.Cha, "iCha_CH_GomNhomChuyenBaoCao");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_CH_GomNhomChuyenBaoCao");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_CH_GomNhomChuyenBaoCao");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNhom).HasMaxLength(100);
            entity.Property(e => e.TenNhom2).HasMaxLength(100);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.ChaNavigation).WithMany(p => p.InverseChaNavigation)
                .HasForeignKey(d => d.Cha)
                .HasConstraintName("FK_CH_GomNhomChuyenBaoCao_Cha");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ChGomNhomChuyenBaoCaoCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_CH_GomNhomChuyenBaoCao_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.ChGomNhomChuyenBaoCaoUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_CH_GomNhomChuyenBaoCao_UpdatedBy");
        });

        modelBuilder.Entity<ChHoSoCongTy>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("CH_HoSoCongTy");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_CH_HoSoCongTy");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_CH_HoSoCongTy");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Apilink)
                .HasMaxLength(100)
                .HasColumnName("APILink");
            entity.Property(e => e.ApilinkUpload)
                .HasMaxLength(100)
                .HasColumnName("APILinkUpload");
            entity.Property(e => e.ChucVuNguoiDaiDien).HasMaxLength(100);
            entity.Property(e => e.CmndnguoiDaiDien)
                .HasMaxLength(100)
                .HasColumnName("CMNDNguoiDaiDien");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DiaChi).HasMaxLength(100);
            entity.Property(e => e.DiaChiNguoiDaiDien).HasMaxLength(100);
            entity.Property(e => e.DienThoai).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Fax).HasMaxLength(100);
            entity.Property(e => e.MaSoThue).HasMaxLength(100);
            entity.Property(e => e.NguoiDaiDien).HasMaxLength(100);
            entity.Property(e => e.PassUserRoot).HasMaxLength(100);
            entity.Property(e => e.Slogan).HasMaxLength(100);
            entity.Property(e => e.TenCongTy).HasMaxLength(100);
            entity.Property(e => e.TenCongTyEng).HasMaxLength(100);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
            entity.Property(e => e.UserRoot).HasMaxLength(100);
            entity.Property(e => e.Wesite).HasMaxLength(100);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ChHoSoCongTyCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_CH_HoSoCongTy_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.ChHoSoCongTyUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_CH_HoSoCongTy_UpdatedBy");
        });

        modelBuilder.Entity<ChKhaiBaoKeHoachUsd>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("CH_KhaiBaoKeHoachUSD");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_CH_KhaiBaoKeHoachUSD");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_CH_KhaiBaoKeHoachUSD");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
            entity.Property(e => e.Usd).HasColumnName("USD");
            entity.Property(e => e.Usdtong).HasColumnName("USDTong");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ChKhaiBaoKeHoachUsdCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_CH_KhaiBaoKeHoachUSD_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.ChKhaiBaoKeHoachUsdUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_CH_KhaiBaoKeHoachUSD_UpdatedBy");
        });

        modelBuilder.Entity<ChKhaiBaoKeHoachUsdchuyen>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("CH_KhaiBaoKeHoachUSDChuyen");

            entity.HasIndex(e => e.ChKhaiBaoKeHoachUsd, "iCH_KhaiBaoKeHoachUSD_CH_KhaiBaoKeHoachUSDChuyen");

            entity.HasIndex(e => e.Chuyen, "iChuyen_CH_KhaiBaoKeHoachUSDChuyen");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_CH_KhaiBaoKeHoachUSDChuyen");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_CH_KhaiBaoKeHoachUSDChuyen");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.ChKhaiBaoKeHoachUsd).HasColumnName("CH_KhaiBaoKeHoachUSD");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
            entity.Property(e => e.Usd).HasColumnName("USD");
            entity.Property(e => e.Usdtong).HasColumnName("USDTong");

            entity.HasOne(d => d.ChKhaiBaoKeHoachUsdNavigation).WithMany(p => p.ChKhaiBaoKeHoachUsdchuyens)
                .HasForeignKey(d => d.ChKhaiBaoKeHoachUsd)
                .HasConstraintName("FK_CH_KhaiBaoKeHoachUSDChuyen_CH_KhaiBaoKeHoachUSD");

            entity.HasOne(d => d.ChuyenNavigation).WithMany(p => p.ChKhaiBaoKeHoachUsdchuyens)
                .HasForeignKey(d => d.Chuyen)
                .HasConstraintName("FK_CH_KhaiBaoKeHoachUSDChuyen_Chuyen");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ChKhaiBaoKeHoachUsdchuyenCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_CH_KhaiBaoKeHoachUSDChuyen_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.ChKhaiBaoKeHoachUsdchuyenUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_CH_KhaiBaoKeHoachUSDChuyen_UpdatedBy");
        });

        modelBuilder.Entity<ChKhaiBaoThoiGianLamViecChuyen>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("CH_KhaiBaoThoiGianLamViecChuyen");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CaptionTv)
                .HasMaxLength(100)
                .HasColumnName("caption_tv");
            entity.Property(e => e.Chuyen).HasColumnName("chuyen");
            entity.Property(e => e.GioBatDau)
                .HasColumnType("datetime")
                .HasColumnName("gio_bat_dau");
            entity.Property(e => e.GioKetThuc)
                .HasColumnType("datetime")
                .HasColumnName("gio_ket_thuc");
            entity.Property(e => e.GioLam)
                .HasMaxLength(100)
                .HasColumnName("gio_lam");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.SoGiayLamViec).HasColumnName("so_giay_lam_viec");
            entity.Property(e => e.ThoiGian)
                .HasMaxLength(100)
                .HasColumnName("thoi_gian");
            entity.Property(e => e.ThoiGianBatDau)
                .HasMaxLength(100)
                .HasColumnName("thoi_gian_bat_dau");
            entity.Property(e => e.ThoiGianKetthuc)
                .HasMaxLength(100)
                .HasColumnName("thoi_gian_ketthuc");
            entity.Property(e => e.ThuBay).HasColumnName("thu_bay");
        });

        modelBuilder.Entity<ChNhomChuyenBaoCao>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("CH_NhomChuyenBaoCao");

            entity.HasIndex(e => e.Cha, "iCha_CH_NhomChuyenBaoCao");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_CH_NhomChuyenBaoCao");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_CH_NhomChuyenBaoCao");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenNhom).HasMaxLength(100);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.ChaNavigation).WithMany(p => p.ChNhomChuyenBaoCaos)
                .HasForeignKey(d => d.Cha)
                .HasConstraintName("FK_CH_NhomChuyenBaoCao_Cha");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ChNhomChuyenBaoCaoCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_CH_NhomChuyenBaoCao_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.ChNhomChuyenBaoCaoUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_CH_NhomChuyenBaoCao_UpdatedBy");
        });

        modelBuilder.Entity<ChTimeShowVideo>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("CH_TimeShowVideo");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_CH_TimeShowVideo");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_CH_TimeShowVideo");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.BatDau).HasMaxLength(100);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.KetThuc).HasMaxLength(100);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ChTimeShowVideoCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_CH_TimeShowVideo_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.ChTimeShowVideoUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_CH_TimeShowVideo_UpdatedBy");
        });

        modelBuilder.Entity<ChiTietPhieuYeuCauThietBiCongCuSanXuat>(entity =>
        {
            entity.ToTable("ChiTietPhieuYeuCauThietBiCongCuSanXuat");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdChiTietPhieuMaHangTruoc).HasColumnName("idChiTietPhieuMaHangTruoc");
            entity.Property(e => e.IdPhieu).HasColumnName("idPhieu");
            entity.Property(e => e.IdQuyCachCongCu).HasColumnName("idQuyCachCongCu");
            entity.Property(e => e.IdQuyCachThietBi).HasColumnName("idQuyCachThietBi");
            entity.Property(e => e.NgayKhoCdxacNhanCap)
                .HasColumnType("datetime")
                .HasColumnName("NgayKhoCDXacNhanCap");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoLuongTrenSdc).HasColumnName("SoLuongTrenSDC");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("Country");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_Country");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.PhoneCode).HasMaxLength(100);
        });

        modelBuilder.Entity<DashboardDatum>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DashboardData");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Title).HasMaxLength(100);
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

        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_DEVICE");

            entity.ToTable("device");

            entity.HasIndex(e => e.LwtTopic, "ux_device_lwt_topic").IsUnique();

            entity.HasIndex(e => e.StateTopic, "ux_device_state_topic").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.DevIds)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("dev_ids");
            entity.Property(e => e.HostName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("host_name");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ip_address");
            entity.Property(e => e.Lwt)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("lwt");
            entity.Property(e => e.LwtTopic)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("lwt_topic");
            entity.Property(e => e.Module)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("module");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.RestartReason)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("restart_reason");
            entity.Property(e => e.StateTopic)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("state_topic");
            entity.Property(e => e.Sw)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("sw");
            entity.Property(e => e.Time)
                .HasColumnType("datetime")
                .HasColumnName("time");
            entity.Property(e => e.Uptime)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("uptime");
        });

        modelBuilder.Entity<DeviceToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_DEVICE_TOKEN");

            entity.ToTable("device_token");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Device)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("device");
            entity.Property(e => e.JhiUser)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("jhi_user");
        });

        modelBuilder.Entity<DmBacHeSo>(entity =>
        {
            entity.ToTable("DM_Bac_HeSo");
        });

        modelBuilder.Entity<DmChiTiet>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_ChiTiet");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_ChiTiet");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.MoTa).HasMaxLength(100);
        });

        modelBuilder.Entity<DmChucVu>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_ChucVu");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.MaChucVu).HasMaxLength(100);
            entity.Property(e => e.TenChucVu).HasMaxLength(100);
        });

        modelBuilder.Entity<DmChungLoaiSanPham>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_ChungLoaiSanPham");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Dvt)
                .HasMaxLength(100)
                .HasColumnName("DVT");
            entity.Property(e => e.MaChungLoai).HasMaxLength(100);
            entity.Property(e => e.TenChungLoai).HasMaxLength(100);
            entity.Property(e => e.TenChungLoaiSam)
                .HasMaxLength(100)
                .HasColumnName("TenChungLoaiSAM");
            entity.Property(e => e.TenChungLoaiTiengAnh).HasMaxLength(100);
        });

        modelBuilder.Entity<DmChungLoaiThietBi>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_ChungLoaiThietBi");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_ChungLoaiThietBi");

            entity.HasIndex(e => e.NhomChungLoai, "iNhomChungLoai_DM_ChungLoaiThietBi");

            entity.HasIndex(e => e.QuyCach, "iQuyCach_DM_ChungLoaiThietBi");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.KiHieu).HasMaxLength(100);
            entity.Property(e => e.MaChungLoai).HasMaxLength(100);
            entity.Property(e => e.TenChungLoai).HasMaxLength(100);
            entity.Property(e => e.TenChungLoaiSam)
                .HasMaxLength(100)
                .HasColumnName("TenChungLoaiSAM");
            entity.Property(e => e.Urlhinh)
                .HasMaxLength(100)
                .HasColumnName("URLHinh");

            entity.HasOne(d => d.NhomChungLoaiNavigation).WithMany(p => p.DmChungLoaiThietBis)
                .HasForeignKey(d => d.NhomChungLoai)
                .HasConstraintName("FK_DM_ChungLoaiThietBi_NhomChungLoai");

            entity.HasOne(d => d.QuyCachNavigation).WithMany(p => p.DmChungLoaiThietBis)
                .HasForeignKey(d => d.QuyCach)
                .HasConstraintName("FK_DM_ChungLoaiThietBi_QuyCach");
        });

        modelBuilder.Entity<DmChuyen>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_Chuyen");

            entity.HasIndex(e => e.ChNhomChuyenBaoCao, "iCH_NhomChuyenBaoCao_DM_Chuyen");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_Chuyen");

            entity.HasIndex(e => e.XiNghiep, "iXiNghiep_DM_Chuyen");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.ChNhomChuyenBaoCao).HasColumnName("CH_NhomChuyenBaoCao");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.IdChuyenOmm).HasColumnName("IdChuyenOMM");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenChuyen).HasMaxLength(100);

            entity.HasOne(d => d.ChNhomChuyenBaoCaoNavigation).WithMany(p => p.DmChuyens)
                .HasForeignKey(d => d.ChNhomChuyenBaoCao)
                .HasConstraintName("FK_DM_Chuyen_CH_NhomChuyenBaoCao");

            entity.HasOne(d => d.XiNghiepNavigation).WithMany(p => p.DmChuyens)
                .HasForeignKey(d => d.XiNghiep)
                .HasConstraintName("FK_DM_Chuyen_XiNghiep");
        });

        modelBuilder.Entity<DmCongCu>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_CongCu");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.MaCongCuDungCu)
                .HasMaxLength(100)
                .HasColumnName("ma_cong_cu_dung_cu");
            entity.Property(e => e.TenCongCuDungCu)
                .HasMaxLength(100)
                .HasColumnName("ten_cong_cu_dung_cu");
        });

        modelBuilder.Entity<DmCongDoan>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_CongDoan");

            entity.HasIndex(e => e.ChiTiet, "iChiTiet_DM_CongDoan");

            entity.HasIndex(e => e.CongDoan, "iCongDoan_DM_CongDoan");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_DM_CongDoan");

            entity.HasIndex(e => e.CumCongDoan, "iCumCongDoan_DM_CongDoan");

            entity.HasIndex(e => e.DinhMuc, "iDinhMuc_DM_CongDoan");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_CongDoan");

            entity.HasIndex(e => e.QuyCachDo, "iQuyCachDo_DM_CongDoan");

            entity.HasIndex(e => e.QuyCach, "iQuyCach_DM_CongDoan");

            entity.HasIndex(e => e.ThietBi, "iThietBi_DM_CongDoan");

            entity.HasIndex(e => e.ThoiGian1, "iThoiGian1_DM_CongDoan");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_DM_CongDoan");

            entity.HasIndex(e => e.ViTri, "iViTri_DM_CongDoan");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.MaCongDoan).HasMaxLength(100);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.ChiTietNavigation).WithMany(p => p.DmCongDoans)
                .HasForeignKey(d => d.ChiTiet)
                .HasConstraintName("FK_DM_CongDoan_ChiTiet");

            entity.HasOne(d => d.CongDoanNavigation).WithMany(p => p.DmCongDoans)
                .HasForeignKey(d => d.CongDoan)
                .HasConstraintName("FK_DM_CongDoan_CongDoan");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DmCongDoanCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_DM_CongDoan_CreatedBy");

            entity.HasOne(d => d.CumCongDoanNavigation).WithMany(p => p.DmCongDoans)
                .HasForeignKey(d => d.CumCongDoan)
                .HasConstraintName("FK_DM_CongDoan_CumCongDoan");

            entity.HasOne(d => d.DinhMucNavigation).WithMany(p => p.DmCongDoans)
                .HasForeignKey(d => d.DinhMuc)
                .HasConstraintName("FK_DM_CongDoan_DinhMuc");

            entity.HasOne(d => d.QuyCachNavigation).WithMany(p => p.DmCongDoans)
                .HasForeignKey(d => d.QuyCach)
                .HasConstraintName("FK_DM_CongDoan_QuyCach");

            entity.HasOne(d => d.QuyCachDoNavigation).WithMany(p => p.DmCongDoans)
                .HasForeignKey(d => d.QuyCachDo)
                .HasConstraintName("FK_DM_CongDoan_QuyCachDo");

            entity.HasOne(d => d.ThietBiNavigation).WithMany(p => p.DmCongDoans)
                .HasForeignKey(d => d.ThietBi)
                .HasConstraintName("FK_DM_CongDoan_ThietBi");

            entity.HasOne(d => d.ThoiGian1Navigation).WithMany(p => p.DmCongDoans)
                .HasForeignKey(d => d.ThoiGian1)
                .HasConstraintName("FK_DM_CongDoan_ThoiGian1");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.DmCongDoanUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_DM_CongDoan_UpdatedBy");

            entity.HasOne(d => d.ViTriNavigation).WithMany(p => p.DmCongDoans)
                .HasForeignKey(d => d.ViTri)
                .HasConstraintName("FK_DM_CongDoan_ViTri");
        });

        modelBuilder.Entity<DmCongDoanChuan>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_CongDoanChuan");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_DM_CongDoanChuan");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_DM_CongDoanChuan");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.MaCongDoan).HasMaxLength(100);
            entity.Property(e => e.TenCongDoan).HasMaxLength(100);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DmCongDoanChuanCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_DM_CongDoanChuan_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.DmCongDoanChuanUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_DM_CongDoanChuan_UpdatedBy");
        });

        modelBuilder.Entity<DmCongDoanChuanSam>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_CongDoanChuan_SAM");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_DM_CongDoanChuan_SAM");

            entity.HasIndex(e => e.DmCongDoanChuan, "iDM_CongDoanChuan_DM_CongDoanChuan_SAM");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_DM_CongDoanChuan_SAM");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DmCongDoanChuan).HasColumnName("DM_CongDoanChuan");
            entity.Property(e => e.MaCongDoan).HasMaxLength(100);
            entity.Property(e => e.TenCongDoan).HasMaxLength(100);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DmCongDoanChuanSamCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_DM_CongDoanChuan_SAM_CreatedBy");

            entity.HasOne(d => d.DmCongDoanChuanNavigation).WithMany(p => p.DmCongDoanChuanSams)
                .HasForeignKey(d => d.DmCongDoanChuan)
                .HasConstraintName("FK_DM_CongDoanChuan_SAM_DM_CongDoanChuan");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.DmCongDoanChuanSamUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_DM_CongDoanChuan_SAM_UpdatedBy");
        });

        modelBuilder.Entity<DmCumCongDoan>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_CumCongDoan");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_CumCongDoan");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.MaCum).HasMaxLength(100);
            entity.Property(e => e.TenCum).HasMaxLength(100);
            entity.Property(e => e.TenCumSam)
                .HasMaxLength(100)
                .HasColumnName("TenCumSAM");
        });

        modelBuilder.Entity<DmDinhMuc>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_DinhMuc");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_DinhMuc");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
        });

        modelBuilder.Entity<DmGio>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_Gio");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_Gio");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.MoTa).HasMaxLength(100);
        });

        modelBuilder.Entity<DmHeSo>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_HeSo");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_HeSo");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
        });

        modelBuilder.Entity<DmHinhSanPham>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_HinhSanPham");

            entity.HasIndex(e => e.SanPham, "iSanPham_DM_HinhSanPham");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.ChungLoaiChiTiet).HasMaxLength(50);
            entity.Property(e => e.Url)
                .HasMaxLength(100)
                .HasColumnName("URL");

            entity.HasOne(d => d.SanPhamNavigation).WithMany(p => p.DmHinhSanPhams)
                .HasForeignKey(d => d.SanPham)
                .HasConstraintName("FK_DM_HinhSanPham_SanPham");
        });

        modelBuilder.Entity<DmKhachHang>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_KhachHang");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_KhachHang");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.MaKhachHang).HasMaxLength(100);
            entity.Property(e => e.TenKhachHang).HasMaxLength(100);
        });

        modelBuilder.Entity<DmLaoDong>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_LaoDong", tb => tb.HasTrigger("CapNhatChuyen"));

            entity.HasIndex(e => e.ChucVu, "iChucVu_DM_LaoDong");

            entity.HasIndex(e => e.Chuyen, "iChuyen_DM_LaoDong");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_LaoDong");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.DaChuyenBp).HasColumnName("DaChuyenBP");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.SoThe).HasMaxLength(100);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.Urlhinh)
                .HasMaxLength(100)
                .HasColumnName("URLHinh");

            entity.HasOne(d => d.ChucVuNavigation).WithMany(p => p.DmLaoDongs)
                .HasForeignKey(d => d.ChucVu)
                .HasConstraintName("FK_DM_LaoDong_ChucVu");

            entity.HasOne(d => d.ChuyenNavigation).WithMany(p => p.DmLaoDongs)
                .HasForeignKey(d => d.Chuyen)
                .HasConstraintName("FK_DM_LaoDong_Chuyen");
        });

        modelBuilder.Entity<DmMua>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_Mua");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.TenMua).HasMaxLength(100);
        });

        modelBuilder.Entity<DmNhomChungLoaiThietBi>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_NhomChungLoaiThietBi");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_NhomChungLoaiThietBi");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.MaNhom).HasMaxLength(100);
            entity.Property(e => e.TenNhom).HasMaxLength(100);
        });

        modelBuilder.Entity<DmPhongBan>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_PhongBan");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_DM_PhongBan");

            entity.HasIndex(e => e.Ma, "iMa_DM_PhongBan").IsUnique();

            entity.HasIndex(e => e.ThuocNhom, "iThuocNhom_DM_PhongBan");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_DM_PhongBan");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Ma).HasMaxLength(100);
            entity.Property(e => e.Ten).HasMaxLength(100);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DmPhongBanCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_DM_PhongBan_CreatedBy");

            entity.HasOne(d => d.ThuocNhomNavigation).WithMany(p => p.InverseThuocNhomNavigation)
                .HasForeignKey(d => d.ThuocNhom)
                .HasConstraintName("FK_DM_PhongBan_ThuocNhom");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.DmPhongBanUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_DM_PhongBan_UpdatedBy");
        });

        modelBuilder.Entity<DmQuyCach>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_QuyCach");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_QuyCach");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.MoTa).HasMaxLength(100);
        });

        modelBuilder.Entity<DmQuyCachCongCu>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_QuyCachCongCu");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.MaQuyCach)
                .HasMaxLength(100)
                .HasColumnName("ma_quy_cach");
            entity.Property(e => e.TenQuyCach)
                .HasMaxLength(100)
                .HasColumnName("ten_quy_cach");
        });

        modelBuilder.Entity<DmSanPham>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_SanPham");

            entity.HasIndex(e => e.ChungLoaiSanPham, "iChungLoaiSanPham_DM_SanPham");

            entity.HasIndex(e => e.KhachHang, "iKhachHang_DM_SanPham");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Dhid).HasColumnName("DHId");
            entity.Property(e => e.HinhMatSauUrl).HasMaxLength(100);
            entity.Property(e => e.HinhMatTruocUrl).HasMaxLength(100);
            entity.Property(e => e.MaDonHang).HasMaxLength(100);
            entity.Property(e => e.MaSanPham).HasMaxLength(100);
            entity.Property(e => e.MauSanPham).HasMaxLength(100);
            entity.Property(e => e.Mua).HasMaxLength(100);
            entity.Property(e => e.Po)
                .HasMaxLength(100)
                .HasColumnName("PO");

            entity.HasOne(d => d.ChungLoaiSanPhamNavigation).WithMany(p => p.DmSanPhams)
                .HasForeignKey(d => d.ChungLoaiSanPham)
                .HasConstraintName("FK_DM_SanPham_ChungLoaiSanPham");

            entity.HasOne(d => d.KhachHangNavigation).WithMany(p => p.DmSanPhams)
                .HasForeignKey(d => d.KhachHang)
                .HasConstraintName("FK_DM_SanPham_KhachHang");
        });

        modelBuilder.Entity<DmSanPhamPo>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_SanPham_PO");

            entity.HasIndex(e => e.ChungLoaiSanPham, "iChungLoaiSanPham_DM_SanPham_PO");

            entity.HasIndex(e => e.Mua, "iMua_DM_SanPham_PO");

            entity.HasIndex(e => e.SanPham, "iSanPham_DM_SanPham_PO");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Ctpoid).HasColumnName("CTPOId");
            entity.Property(e => e.CumPo)
                .HasMaxLength(500)
                .HasColumnName("CumPO");
            entity.Property(e => e.Po)
                .HasMaxLength(100)
                .HasColumnName("PO");
            entity.Property(e => e.Poid).HasColumnName("POId");

            entity.HasOne(d => d.ChungLoaiSanPhamNavigation).WithMany(p => p.DmSanPhamPos)
                .HasForeignKey(d => d.ChungLoaiSanPham)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_DM_SanPham_PO_ChungLoaiSanPham");

            entity.HasOne(d => d.MuaNavigation).WithMany(p => p.DmSanPhamPos)
                .HasForeignKey(d => d.Mua)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_DM_SanPham_PO_Mua");

            entity.HasOne(d => d.SanPhamNavigation).WithMany(p => p.DmSanPhamPos)
                .HasForeignKey(d => d.SanPham)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_DM_SanPham_PO_SanPham");
        });

        modelBuilder.Entity<DmSoKimTheoMay>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_SoKimTheoMay");

            entity.HasIndex(e => e.ThietBi, "iThietBi_DM_SoKimTheoMay");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Id).HasColumnName("id");

            entity.HasOne(d => d.ThietBiNavigation).WithMany(p => p.DmSoKimTheoMays)
                .HasForeignKey(d => d.ThietBi)
                .HasConstraintName("FK_DM_SoKimTheoMay_ThietBi");
        });

        modelBuilder.Entity<DmThietBi>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_ThietBi");

            entity.HasIndex(e => e.ChungLoaiThietBi, "iChungLoaiThietBi_DM_ThietBi");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_ThietBi");

            entity.HasIndex(e => e.MaThietBi, "iMaThietBi_DM_ThietBi").IsUnique();

            entity.HasIndex(e => e.SoMay, "iSoMay_DM_ThietBi").IsUnique();

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.DeviceId).HasColumnName("deviceId");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.MaThietBi).HasMaxLength(100);
            entity.Property(e => e.SoMay).HasMaxLength(100);

            entity.HasOne(d => d.ChungLoaiThietBiNavigation).WithMany(p => p.DmThietBis)
                .HasForeignKey(d => d.ChungLoaiThietBi)
                .HasConstraintName("FK_DM_ThietBi_ChungLoaiThietBi");
        });

        modelBuilder.Entity<DmThietBiSam>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_ThietBi_SAM");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_DM_ThietBi_SAM");

            entity.HasIndex(e => e.DmChungLoaiThietBi, "iDM_ChungLoaiThietBi_DM_ThietBi_SAM");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_DM_ThietBi_SAM");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DmChungLoaiThietBi).HasColumnName("DM_ChungLoaiThietBi");
            entity.Property(e => e.MaThietBi).HasMaxLength(100);
            entity.Property(e => e.TenThietBi).HasMaxLength(100);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DmThietBiSamCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_DM_ThietBi_SAM_CreatedBy");

            entity.HasOne(d => d.DmChungLoaiThietBiNavigation).WithMany(p => p.DmThietBiSams)
                .HasForeignKey(d => d.DmChungLoaiThietBi)
                .HasConstraintName("FK_DM_ThietBi_SAM_DM_ChungLoaiThietBi");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.DmThietBiSamUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_DM_ThietBi_SAM_UpdatedBy");
        });

        modelBuilder.Entity<DmThoiGian>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_ThoiGian");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_ThoiGian");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
        });

        modelBuilder.Entity<DmThoiGianLamViec>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_ThoiGianLamViec");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_ThoiGianLamViec");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.NgayTrongTuan).HasMaxLength(100);
            entity.Property(e => e.ThoiGianBatDau).HasColumnType("datetime");
        });

        modelBuilder.Entity<DmThongSoDoSanPhamMaster>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_ThongSoDoSanPhamMaster");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_ThongSoDoSanPhamMaster");

            entity.HasIndex(e => e.DungSai, "idung_sai_DM_ThongSoDoSanPhamMaster");

            entity.HasIndex(e => e.DungSaiMax, "idung_sai_max_DM_ThongSoDoSanPhamMaster");

            entity.HasIndex(e => e.ThongSoDo, "ithong_so_do_DM_ThongSoDoSanPhamMaster");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.DungSai).HasColumnName("dung_sai");
            entity.Property(e => e.DungSaiId).HasColumnName("dung_sai_id");
            entity.Property(e => e.DungSaiIdMax).HasColumnName("dung_sai_id_max");
            entity.Property(e => e.DungSaiMax).HasColumnName("dung_sai_max");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Note)
                .HasMaxLength(100)
                .HasColumnName("note");
            entity.Property(e => e.ProSanPhamId).HasColumnName("pro_san_pham_id");
            entity.Property(e => e.ThongSoDo).HasColumnName("thong_so_do");
            entity.Property(e => e.ThongSoDoId).HasColumnName("thong_so_do_id");

            entity.HasOne(d => d.DungSaiNavigation).WithMany(p => p.DmThongSoDoSanPhamMasterDungSaiNavigations)
                .HasForeignKey(d => d.DungSai)
                .HasConstraintName("FK_DM_ThongSoDoSanPhamMaster_dung_sai");

            entity.HasOne(d => d.DungSaiMaxNavigation).WithMany(p => p.DmThongSoDoSanPhamMasterDungSaiMaxNavigations)
                .HasForeignKey(d => d.DungSaiMax)
                .HasConstraintName("FK_DM_ThongSoDoSanPhamMaster_dung_sai_max");

            entity.HasOne(d => d.ThongSoDoNavigation).WithMany(p => p.DmThongSoDoSanPhamMasters)
                .HasForeignKey(d => d.ThongSoDo)
                .HasConstraintName("FK_DM_ThongSoDoSanPhamMaster_thong_so_do");
        });

        modelBuilder.Entity<DmViTri>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_ViTri");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_ViTri");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.MoTa).HasMaxLength(100);
        });

        modelBuilder.Entity<DmXiNghiep>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("DM_XiNghiep");

            entity.HasIndex(e => e.CongTy, "iCongTy_DM_XiNghiep");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_DM_XiNghiep");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.MaXiNghiep).HasMaxLength(100);
            entity.Property(e => e.SoundPlayerTopic).HasMaxLength(100);
            entity.Property(e => e.TenXiNghiep).HasMaxLength(100);

            entity.HasOne(d => d.CongTyNavigation).WithMany(p => p.DmXiNghieps)
                .HasForeignKey(d => d.CongTy)
                .HasConstraintName("FK_DM_XiNghiep_CongTy");
        });

        modelBuilder.Entity<DoAm>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_DO_AM");

            entity.ToTable("do_am");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Display)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("display");
            entity.Property(e => e.Value).HasColumnName("value");
        });

        modelBuilder.Entity<DoKimMd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_DO_KIM_MD");

            entity.ToTable("do_kim_md");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Display)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("display");
            entity.Property(e => e.Value).HasColumnName("value");
        });

        modelBuilder.Entity<DungSai>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("dung_sai");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_dung_sai");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CmLabel)
                .HasMaxLength(100)
                .HasColumnName("cm_label");
            entity.Property(e => e.CmValue).HasColumnName("cm_value");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.InchLabel)
                .HasMaxLength(100)
                .HasColumnName("inch_label");
            entity.Property(e => e.InchValue).HasColumnName("inch_value");
            entity.Property(e => e.KhongLoadTablet).HasColumnName("khong_load_tablet");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("Employee");

            entity.HasIndex(e => e.PhongBan, "iPhongBan_Employee");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.BoSungSlmayRa).HasColumnName("BoSungSLMayRa");
            entity.Property(e => e.BoSungSlnhapKho).HasColumnName("BoSungSLNhapKho");
            entity.Property(e => e.CdxacNhan).HasColumnName("CDXacNhan");
            entity.Property(e => e.TaoPhieuYctb).HasColumnName("TaoPhieuYCTB");
            entity.Property(e => e.UserName).HasMaxLength(100);

            entity.HasOne(d => d.OidNavigation).WithOne(p => p.Employee)
                .HasForeignKey<Employee>(d => d.Oid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Employee_Oid");

            entity.HasOne(d => d.PhongBanNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.PhongBan)
                .HasConstraintName("FK_Employee_PhongBan");
        });

        modelBuilder.Entity<EmployeeRole>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("EmployeeRole");

            entity.Property(e => e.Oid).ValueGeneratedNever();

            entity.HasOne(d => d.OidNavigation).WithOne(p => p.EmployeeRole)
                .HasForeignKey<EmployeeRole>(d => d.Oid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeRole_Oid");
        });

        modelBuilder.Entity<EmployeeRoleEmployeeRolesEmployeeEmployee>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("EmployeeRoleEmployeeRoles_EmployeeEmployees");

            entity.HasIndex(e => e.EmployeeRoles, "iEmployeeRoles_EmployeeRoleEmployeeRoles_EmployeeEmployees");

            entity.HasIndex(e => new { e.Employees, e.EmployeeRoles }, "iEmployeesEmployeeRoles_EmployeeRoleEmployeeRoles_EmployeeEmployees").IsUnique();

            entity.HasIndex(e => e.Employees, "iEmployees_EmployeeRoleEmployeeRoles_EmployeeEmployees");

            entity.Property(e => e.Oid)
                .ValueGeneratedNever()
                .HasColumnName("OID");

            entity.HasOne(d => d.EmployeeRolesNavigation).WithMany(p => p.EmployeeRoleEmployeeRolesEmployeeEmployees)
                .HasForeignKey(d => d.EmployeeRoles)
                .HasConstraintName("FK_EmployeeRoleEmployeeRoles_EmployeeEmployees_EmployeeRoles");

            entity.HasOne(d => d.EmployeesNavigation).WithMany(p => p.EmployeeRoleEmployeeRolesEmployeeEmployees)
                .HasForeignKey(d => d.Employees)
                .HasConstraintName("FK_EmployeeRoleEmployeeRoles_EmployeeEmployees_Employees");
        });

        modelBuilder.Entity<EmployeeTaiKhoanDmChuyenChuyen>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("EmployeeTaiKhoan_DM_ChuyenChuyens");

            entity.HasIndex(e => new { e.Chuyens, e.TaiKhoan }, "iChuyensTaiKhoan_EmployeeTaiKhoan_DM_ChuyenChuyens").IsUnique();

            entity.HasIndex(e => e.Chuyens, "iChuyens_EmployeeTaiKhoan_DM_ChuyenChuyens");

            entity.HasIndex(e => e.TaiKhoan, "iTaiKhoan_EmployeeTaiKhoan_DM_ChuyenChuyens");

            entity.Property(e => e.Oid)
                .ValueGeneratedNever()
                .HasColumnName("OID");

            entity.HasOne(d => d.ChuyensNavigation).WithMany(p => p.EmployeeTaiKhoanDmChuyenChuyens)
                .HasForeignKey(d => d.Chuyens)
                .HasConstraintName("FK_EmployeeTaiKhoan_DM_ChuyenChuyens_Chuyens");

            entity.HasOne(d => d.TaiKhoanNavigation).WithMany(p => p.EmployeeTaiKhoanDmChuyenChuyens)
                .HasForeignKey(d => d.TaiKhoan)
                .HasConstraintName("FK_EmployeeTaiKhoan_DM_ChuyenChuyens_TaiKhoan");
        });

        modelBuilder.Entity<EmployeeTaiKhoanDmXiNghiepXiNghiep>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("EmployeeTaiKhoan_DM_XiNghiepXiNghieps");

            entity.HasIndex(e => e.TaiKhoan, "iTaiKhoan_EmployeeTaiKhoan_DM_XiNghiepXiNghieps");

            entity.HasIndex(e => new { e.XiNghieps, e.TaiKhoan }, "iXiNghiepsTaiKhoan_EmployeeTaiKhoan_DM_XiNghiepXiNghieps").IsUnique();

            entity.HasIndex(e => e.XiNghieps, "iXiNghieps_EmployeeTaiKhoan_DM_XiNghiepXiNghieps");

            entity.Property(e => e.Oid)
                .ValueGeneratedNever()
                .HasColumnName("OID");

            entity.HasOne(d => d.TaiKhoanNavigation).WithMany(p => p.EmployeeTaiKhoanDmXiNghiepXiNghieps)
                .HasForeignKey(d => d.TaiKhoan)
                .HasConstraintName("FK_EmployeeTaiKhoan_DM_XiNghiepXiNghieps_TaiKhoan");

            entity.HasOne(d => d.XiNghiepsNavigation).WithMany(p => p.EmployeeTaiKhoanDmXiNghiepXiNghieps)
                .HasForeignKey(d => d.XiNghieps)
                .HasConstraintName("FK_EmployeeTaiKhoan_DM_XiNghiepXiNghieps_XiNghieps");
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("Event");

            entity.HasIndex(e => e.EndOn, "iEndOn_Event");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_Event");

            entity.HasIndex(e => e.RecurrencePattern, "iRecurrencePattern_Event");

            entity.HasIndex(e => e.StartOn, "iStartOn_Event");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.AlarmTime).HasColumnType("datetime");
            entity.Property(e => e.EndOn).HasColumnType("datetime");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Location).HasMaxLength(100);
            entity.Property(e => e.ReminderInfoXml).HasMaxLength(200);
            entity.Property(e => e.StartOn).HasColumnType("datetime");
            entity.Property(e => e.Subject).HasMaxLength(250);

            entity.HasOne(d => d.RecurrencePatternNavigation).WithMany(p => p.InverseRecurrencePatternNavigation)
                .HasForeignKey(d => d.RecurrencePattern)
                .HasConstraintName("FK_Event_RecurrencePattern");
        });

        modelBuilder.Entity<FileDatum>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_FileData");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.FileName).HasMaxLength(260);
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Size).HasColumnName("size");
        });

        modelBuilder.Entity<GopYChatLuong>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_GOP_Y_CHAT_LUONG");

            entity.ToTable("gop_y_chat_luong");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ChuyenId).HasColumnName("chuyen_id");
            entity.Property(e => e.ChuyenName)
                .HasMaxLength(255)
                .HasColumnName("chuyen_name");
            entity.Property(e => e.Color)
                .HasMaxLength(255)
                .HasColumnName("color");
            entity.Property(e => e.CusId).HasColumnName("cus_id");
            entity.Property(e => e.CusName)
                .HasMaxLength(255)
                .HasColumnName("cus_name");
            entity.Property(e => e.FirstCut).HasColumnName("first_cut");
            entity.Property(e => e.Inline).HasColumnName("inline");
            entity.Property(e => e.LanBanHanh).HasColumnName("lan_ban_hanh");
            entity.Property(e => e.MaHang)
                .HasMaxLength(255)
                .HasColumnName("ma_hang");
            entity.Property(e => e.NgayBaoCao)
                .HasColumnType("datetime")
                .HasColumnName("ngay_bao_cao");
            entity.Property(e => e.NgayTao)
                .HasColumnType("datetime")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.NguoiTao)
                .HasMaxLength(255)
                .HasColumnName("nguoi_tao");
            entity.Property(e => e.Po)
                .HasMaxLength(255)
                .HasColumnName("po");
            entity.Property(e => e.PoId).HasColumnName("po_id");
            entity.Property(e => e.Size)
                .HasMaxLength(255)
                .HasColumnName("size");
            entity.Property(e => e.TenKiThuat)
                .HasMaxLength(255)
                .HasColumnName("ten_ki_thuat");
            entity.Property(e => e.TenQa)
                .HasMaxLength(255)
                .HasColumnName("ten_qa");
            entity.Property(e => e.TenQanLyCat)
                .HasMaxLength(255)
                .HasColumnName("ten_qan_ly_cat");
            entity.Property(e => e.TenQuanLyXuong)
                .HasMaxLength(255)
                .HasColumnName("ten_quan_ly_xuong");
            entity.Property(e => e.UserId)
                .HasColumnType("datetime")
                .HasColumnName("user_id");
        });

        modelBuilder.Entity<GroupTopic>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_GROUP_TOPIC");

            entity.ToTable("group_topic");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.TopicType)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("topic_type");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("type");
        });

        modelBuilder.Entity<GyclKhacPhuc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_GYCL_KHAC_PHUC");

            entity.ToTable("gycl_khac_phuc");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CumId).HasColumnName("cum_id");
            entity.Property(e => e.GopY)
                .HasMaxLength(255)
                .HasColumnName("gop_y");
            entity.Property(e => e.KetQua)
                .HasMaxLength(255)
                .HasColumnName("ket_qua");
            entity.Property(e => e.KhacPhucLoiId).HasColumnName("khac_phuc_loi_id");
            entity.Property(e => e.NgayTao)
                .HasColumnType("datetime")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.NguoiTao)
                .HasMaxLength(255)
                .HasColumnName("nguoi_tao");
            entity.Property(e => e.ProGopychatLuongId).HasColumnName("pro_gopychat_luong_id");
            entity.Property(e => e.TenCum)
                .HasMaxLength(255)
                .HasColumnName("ten_cum");
            entity.Property(e => e.ThuVienLoiId).HasColumnName("thu_vien_loi_id");
            entity.Property(e => e.UserId)
                .HasColumnType("datetime")
                .HasColumnName("user_id");

            entity.HasOne(d => d.KhacPhucLoi).WithMany(p => p.GyclKhacPhucs)
                .HasForeignKey(d => d.KhacPhucLoiId)
                .HasConstraintName("fk_gycl_khac_phuc_khac_phuc_loi_id");

            entity.HasOne(d => d.ProGopychatLuong).WithMany(p => p.GyclKhacPhucs)
                .HasForeignKey(d => d.ProGopychatLuongId)
                .HasConstraintName("fk_gycl_khac_phuc_pro_gopychat_luong_id");

            entity.HasOne(d => d.ThuVienLoi).WithMany(p => p.GyclKhacPhucs)
                .HasForeignKey(d => d.ThuVienLoiId)
                .HasConstraintName("fk_gycl_khac_phuc_thu_vien_loi_id");
        });

        modelBuilder.Entity<GyclQuyCachNpl>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_GYCL_QUY_CACH_NPL");

            entity.ToTable("gycl_quy_cach_npl");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.NA)
                .HasMaxLength(255)
                .HasColumnName("n_a");
            entity.Property(e => e.NgayTao)
                .HasColumnType("datetime")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.NguoiTao)
                .HasMaxLength(255)
                .HasColumnName("nguoi_tao");
            entity.Property(e => e.ProGopychatLuongId).HasColumnName("pro_gopychat_luong_id");
            entity.Property(e => e.TenNpl)
                .HasMaxLength(255)
                .HasColumnName("ten_npl");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.YesNo).HasColumnName("yes_no");

            entity.HasOne(d => d.ProGopychatLuong).WithMany(p => p.GyclQuyCachNpls)
                .HasForeignKey(d => d.ProGopychatLuongId)
                .HasConstraintName("fk_gycl_quy_cach_npl_pro_gopychat_luong_id");
        });

        modelBuilder.Entity<Hcategory>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("HCategory");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_HCategory");

            entity.HasIndex(e => e.Parent, "iParent_HCategory");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.ParentNavigation).WithMany(p => p.InverseParentNavigation)
                .HasForeignKey(d => d.Parent)
                .HasConstraintName("FK_HCategory_Parent");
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
            entity.HasKey(e => new { e.EventId, e.Name }).HasName("PK__jhi_pers__945EE5D6B2DB497B");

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
                        j.HasKey("UserId", "AuthorityName").HasName("PK__jhi_user__2874BC69468E2DC9");
                        j.ToTable("jhi_user_authority");
                        j.IndexerProperty<long>("UserId").HasColumnName("user_id");
                        j.IndexerProperty<string>("AuthorityName")
                            .HasMaxLength(50)
                            .IsUnicode(false)
                            .HasColumnName("authority_name");
                    });
        });

        modelBuilder.Entity<KhacPhucLoi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_KHAC_PHUC_LOI");

            entity.ToTable("khac_phuc_loi");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.MaKp)
                .HasMaxLength(255)
                .HasColumnName("ma_kp");
            entity.Property(e => e.NgayTao)
                .HasMaxLength(255)
                .HasColumnName("ngay_tao");
            entity.Property(e => e.NguoiTao)
                .HasMaxLength(255)
                .HasColumnName("nguoi_tao");
            entity.Property(e => e.TenKp)
                .HasMaxLength(255)
                .HasColumnName("ten_kp");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<KpiDefinition>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("KpiDefinition");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_KpiDefinition");

            entity.HasIndex(e => e.KpiInstance, "iKpiInstance_KpiDefinition");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Changed).HasColumnType("datetime");
            entity.Property(e => e.ChangedOn).HasColumnType("datetime");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Range).HasMaxLength(100);
            entity.Property(e => e.RangeToCompare).HasMaxLength(100);
            entity.Property(e => e.SuppressedSeries).HasMaxLength(100);

            entity.HasOne(d => d.KpiInstanceNavigation).WithMany(p => p.KpiDefinitions)
                .HasForeignKey(d => d.KpiInstance)
                .HasConstraintName("FK_KpiDefinition_KpiInstance");
        });

        modelBuilder.Entity<KpiHistoryItem>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("KpiHistoryItem");

            entity.HasIndex(e => e.KpiInstance, "iKpiInstance_KpiHistoryItem");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.RangeEnd).HasColumnType("datetime");
            entity.Property(e => e.RangeStart).HasColumnType("datetime");

            entity.HasOne(d => d.KpiInstanceNavigation).WithMany(p => p.KpiHistoryItems)
                .HasForeignKey(d => d.KpiInstance)
                .HasConstraintName("FK_KpiHistoryItem_KpiInstance");
        });

        modelBuilder.Entity<KpiInstance>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("KpiInstance");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_KpiInstance");

            entity.HasIndex(e => e.KpiDefinition, "iKpiDefinition_KpiInstance");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.ForceMeasurementDateTime).HasColumnType("datetime");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");

            entity.HasOne(d => d.KpiDefinitionNavigation).WithMany(p => p.KpiInstances)
                .HasForeignKey(d => d.KpiDefinition)
                .HasConstraintName("FK_KpiInstance_KpiDefinition");
        });

        modelBuilder.Entity<KpiScorecard>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("KpiScorecard");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_KpiScorecard");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<KpiScorecardScorecardsKpiInstanceIndicator>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("KpiScorecardScorecards_KpiInstanceIndicators");

            entity.HasIndex(e => new { e.Indicators, e.Scorecards }, "iIndicatorsScorecards_KpiScorecardScorecards_KpiInstanceIndicators").IsUnique();

            entity.HasIndex(e => e.Indicators, "iIndicators_KpiScorecardScorecards_KpiInstanceIndicators");

            entity.HasIndex(e => e.Scorecards, "iScorecards_KpiScorecardScorecards_KpiInstanceIndicators");

            entity.Property(e => e.Oid)
                .ValueGeneratedNever()
                .HasColumnName("OID");

            entity.HasOne(d => d.IndicatorsNavigation).WithMany(p => p.KpiScorecardScorecardsKpiInstanceIndicators)
                .HasForeignKey(d => d.Indicators)
                .HasConstraintName("FK_KpiScorecardScorecards_KpiInstanceIndicators_Indicators");

            entity.HasOne(d => d.ScorecardsNavigation).WithMany(p => p.KpiScorecardScorecardsKpiInstanceIndicators)
                .HasForeignKey(d => d.Scorecards)
                .HasConstraintName("FK_KpiScorecardScorecards_KpiInstanceIndicators_Scorecards");
        });

        modelBuilder.Entity<LibSoLuongPoKiem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LIB_SO_LUONG_PO_KIEM");

            entity.ToTable("lib_so_luong_po_kiem");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Value).HasColumnName("value");
        });

        modelBuilder.Entity<LogCapNhatSoLuongVaoChuyen>(entity =>
        {
            entity.ToTable("Log_CapNhat_SoLuongVaoChuyen");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdProKiemVuot).HasColumnName("idProKiemVuot");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NguoiCapNhat).HasMaxLength(250);
        });

        modelBuilder.Entity<LogThongSoDo>(entity =>
        {
            entity.ToTable("Log_ThongSoDo");

            entity.Property(e => e.Code).HasMaxLength(500);
            entity.Property(e => e.NgayXoa).HasColumnType("datetime");
        });

        modelBuilder.Entity<MaHangDaHoanTat>(entity =>
        {
            entity.ToTable("MaHangDaHoanTat");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Cumpo)
                .HasMaxLength(250)
                .HasColumnName("cumpo");
            entity.Property(e => e.IdChuyen).HasColumnName("id_chuyen");
            entity.Property(e => e.Mahang)
                .HasMaxLength(250)
                .HasColumnName("mahang");
        });

        modelBuilder.Entity<MapButtonAction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_MAP_BUTTON_ACTION");

            entity.ToTable("map_button_action");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.SourceAliasState).HasColumnName("source_alias_state");
            entity.Property(e => e.TargetState)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("target_state");
            entity.Property(e => e.TrackingTypeId).HasColumnName("tracking_type_id");

            entity.HasOne(d => d.TrackingType).WithMany(p => p.MapButtonActions)
                .HasForeignKey(d => d.TrackingTypeId)
                .HasConstraintName("fk_map_button_action_tracking_type_id");
        });

        modelBuilder.Entity<MapControlButton>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_MAP_CONTROL_BUTTON");

            entity.ToTable("map_control_button");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.SourceButtonId).HasColumnName("source_button_id");
            entity.Property(e => e.TargetButtonId).HasColumnName("target_button_id");

            entity.HasOne(d => d.SourceButton).WithMany(p => p.MapControlButtonSourceButtons)
                .HasForeignKey(d => d.SourceButtonId)
                .HasConstraintName("fk_map_control_button_source_button_id");

            entity.HasOne(d => d.TargetButton).WithMany(p => p.MapControlButtonTargetButtons)
                .HasForeignKey(d => d.TargetButtonId)
                .HasConstraintName("fk_map_control_button_target_button_id");
        });

        modelBuilder.Entity<ModelDifference>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("ModelDifference");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_ModelDifference");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.ContextId).HasMaxLength(100);
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.UserId).HasMaxLength(100);
        });

        modelBuilder.Entity<ModelDifferenceAspect>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("ModelDifferenceAspect");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_ModelDifferenceAspect");

            entity.HasIndex(e => e.Owner, "iOwner_ModelDifferenceAspect");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.OwnerNavigation).WithMany(p => p.ModelDifferenceAspects)
                .HasForeignKey(d => d.Owner)
                .HasConstraintName("FK_ModelDifferenceAspect_Owner");
        });

        modelBuilder.Entity<MucTieuNgayNhapTay>(entity =>
        {
            entity.ToTable("MucTieuNgay_NhapTay");

            entity.Property(e => e.Chuyen).HasMaxLength(50);
            entity.Property(e => e.CumPo)
                .HasMaxLength(250)
                .HasColumnName("CumPO");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.Ngay).HasColumnType("datetime");
        });

        modelBuilder.Entity<NdbThongSoDoSp>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("ndb_thong_so_do_sp");

            entity.HasIndex(e => e.DungSaiMax, "idung_sai_max_ndb_thong_so_do_sp");

            entity.HasIndex(e => e.DungSai, "idung_sai_ndb_thong_so_do_sp");

            entity.HasIndex(e => e.QuyCachDo, "iquy_cach_do_ndb_thong_so_do_sp");

            entity.HasIndex(e => e.ThongSoDo, "ithong_so_do_ndb_thong_so_do_sp");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.DungSai).HasColumnName("dung_sai");
            entity.Property(e => e.DungSaiId).HasColumnName("dung_sai_id");
            entity.Property(e => e.DungSaiIdMax).HasColumnName("dung_sai_id_max");
            entity.Property(e => e.DungSaiMax).HasColumnName("dung_sai_max");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Note)
                .HasMaxLength(100)
                .HasColumnName("note");
            entity.Property(e => e.ProSanPhamId).HasColumnName("pro_san_pham_id");
            entity.Property(e => e.QuyCachDo).HasColumnName("quy_cach_do");
            entity.Property(e => e.QuyCachDoId).HasColumnName("quy_cach_do_id");
            entity.Property(e => e.ThongSoDo).HasColumnName("thong_so_do");
            entity.Property(e => e.ThongSoDoId).HasColumnName("thong_so_do_id");

            entity.HasOne(d => d.DungSaiNavigation).WithMany(p => p.NdbThongSoDoSpDungSaiNavigations)
                .HasForeignKey(d => d.DungSai)
                .HasConstraintName("FK_ndb_thong_so_do_sp_dung_sai");

            entity.HasOne(d => d.DungSaiMaxNavigation).WithMany(p => p.NdbThongSoDoSpDungSaiMaxNavigations)
                .HasForeignKey(d => d.DungSaiMax)
                .HasConstraintName("FK_ndb_thong_so_do_sp_dung_sai_max");

            entity.HasOne(d => d.QuyCachDoNavigation).WithMany(p => p.NdbThongSoDoSps)
                .HasForeignKey(d => d.QuyCachDo)
                .HasConstraintName("FK_ndb_thong_so_do_sp_quy_cach_do");

            entity.HasOne(d => d.ThongSoDoNavigation).WithMany(p => p.NdbThongSoDoSps)
                .HasForeignKey(d => d.ThongSoDo)
                .HasConstraintName("FK_ndb_thong_so_do_sp_thong_so_do");
        });

        modelBuilder.Entity<NdbThongSoDoSpPo>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("ndb_thong_so_do_sp_po");

            entity.HasIndex(e => e.DungSaiMax, "idung_sai_max_ndb_thong_so_do_sp_po");

            entity.HasIndex(e => e.DungSai, "idung_sai_ndb_thong_so_do_sp_po");

            entity.HasIndex(e => e.QuyCachDo, "iquy_cach_do_ndb_thong_so_do_sp_po");

            entity.HasIndex(e => e.ThongSoDo, "ithong_so_do_ndb_thong_so_do_sp_po");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.DungSai).HasColumnName("dung_sai");
            entity.Property(e => e.DungSaiId).HasColumnName("dung_sai_id");
            entity.Property(e => e.DungSaiIdMax).HasColumnName("dung_sai_id_max");
            entity.Property(e => e.DungSaiMax).HasColumnName("dung_sai_max");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Note)
                .HasMaxLength(100)
                .HasColumnName("note");
            entity.Property(e => e.ProSanPhamPoId).HasColumnName("pro_san_pham_po_id");
            entity.Property(e => e.QuyCachDo).HasColumnName("quy_cach_do");
            entity.Property(e => e.QuyCachDoId).HasColumnName("quy_cach_do_id");
            entity.Property(e => e.ThongSoDo).HasColumnName("thong_so_do");
            entity.Property(e => e.ThongSoDoId).HasColumnName("thong_so_do_id");

            entity.HasOne(d => d.DungSaiNavigation).WithMany(p => p.NdbThongSoDoSpPoDungSaiNavigations)
                .HasForeignKey(d => d.DungSai)
                .HasConstraintName("FK_ndb_thong_so_do_sp_po_dung_sai");

            entity.HasOne(d => d.DungSaiMaxNavigation).WithMany(p => p.NdbThongSoDoSpPoDungSaiMaxNavigations)
                .HasForeignKey(d => d.DungSaiMax)
                .HasConstraintName("FK_ndb_thong_so_do_sp_po_dung_sai_max");

            entity.HasOne(d => d.QuyCachDoNavigation).WithMany(p => p.NdbThongSoDoSpPos)
                .HasForeignKey(d => d.QuyCachDo)
                .HasConstraintName("FK_ndb_thong_so_do_sp_po_quy_cach_do");

            entity.HasOne(d => d.ThongSoDoNavigation).WithMany(p => p.NdbThongSoDoSpPos)
                .HasForeignKey(d => d.ThongSoDo)
                .HasConstraintName("FK_ndb_thong_so_do_sp_po_thong_so_do");
        });

        modelBuilder.Entity<NdbThongSoDoSpSize>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("ndb_thong_so_do_sp_size");

            entity.HasIndex(e => e.ThongSoDosp, "ithong_so_dosp_ndb_thong_so_do_sp_size");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CmThongSoChuan)
                .HasMaxLength(100)
                .HasColumnName("cm_thong_so_chuan");
            entity.Property(e => e.CmThongSoChuanValue).HasColumnName("cm_thong_so_chuan_value");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.InchThongSoChuan)
                .HasMaxLength(100)
                .HasColumnName("inch_thong_so_chuan");
            entity.Property(e => e.InchThongSoChuanValue).HasColumnName("inch_thong_so_chuan_value");
            entity.Property(e => e.Size)
                .HasMaxLength(100)
                .HasColumnName("size");
            entity.Property(e => e.ThongSoDosp).HasColumnName("thong_so_dosp");
            entity.Property(e => e.ThongSoDospId).HasColumnName("thong_so_dosp_id");

            entity.HasOne(d => d.ThongSoDospNavigation).WithMany(p => p.NdbThongSoDoSpSizes)
                .HasForeignKey(d => d.ThongSoDosp)
                .HasConstraintName("FK_ndb_thong_so_do_sp_size_thong_so_dosp");
        });

        modelBuilder.Entity<NvButton>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_NV_BUTTON");

            entity.ToTable("nv_button");

            entity.HasIndex(e => e.CmndTopic, "ux_nv_button_cmnd_topic").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AvtyTopic)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("avty_topic");
            entity.Property(e => e.ButtonTrackingId).HasColumnName("button_tracking_id");
            entity.Property(e => e.CmndTopic)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("cmnd_topic");
            entity.Property(e => e.DevIds)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("dev_ids");
            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.DiscoveredOnTopic)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("discovered_on_topic");
            entity.Property(e => e.GroupType)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("group_type");
            entity.Property(e => e.LastUpdateState)
                .HasColumnType("datetime")
                .HasColumnName("last_update_state");
            entity.Property(e => e.Lwt)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("lwt");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.PlAvail)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("pl_avail");
            entity.Property(e => e.PlNotAvail)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("pl_not_avail");
            entity.Property(e => e.PlOff)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("pl_off");
            entity.Property(e => e.PlOn)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("pl_on");
            entity.Property(e => e.StatTopic)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("stat_topic");
            entity.Property(e => e.State)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("state");
            entity.Property(e => e.TeleTopic)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("tele_topic");
            entity.Property(e => e.TrackingTypeId).HasColumnName("tracking_type_id");
            entity.Property(e => e.UniqId)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("uniq_id");

            entity.HasOne(d => d.ButtonTracking).WithMany(p => p.NvButtons)
                .HasForeignKey(d => d.ButtonTrackingId)
                .HasConstraintName("fk_nv_button_button_tracking_id");

            entity.HasOne(d => d.Device).WithMany(p => p.NvButtons)
                .HasForeignKey(d => d.DeviceId)
                .HasConstraintName("fk_nv_button_device_id");

            entity.HasOne(d => d.TrackingType).WithMany(p => p.NvButtons)
                .HasForeignKey(d => d.TrackingTypeId)
                .HasConstraintName("fk_nv_button_tracking_type_id");
        });

        modelBuilder.Entity<NvButtonTrackingType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_NV_BUTTON_TRACKING_TYPE");

            entity.ToTable("nv_button_tracking_type");

            entity.HasIndex(e => e.Name, "ux_nv_button_tracking_type_name").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.NumberOfState).HasColumnName("number_of_state");
        });

        modelBuilder.Entity<NvChuyenLcd>(entity =>
        {
            entity.ToTable("NV_Chuyen_LCD");

            entity.Property(e => e.IsUpdate)
                .HasDefaultValue(false)
                .HasColumnName("isUpdate");
            entity.Property(e => e.TenChuyen).HasMaxLength(50);
        });

        modelBuilder.Entity<NvHeSoSoDoChuyen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_NV_HeSo_SoDoChuyen_1");

            entity.ToTable("NV_HeSo_SoDoChuyen");

            entity.Property(e => e.MaHang).HasMaxLength(500);
            entity.Property(e => e.NgayBanHanh).HasColumnType("datetime");
            entity.Property(e => e.NgayThucHien).HasColumnType("datetime");
            entity.Property(e => e.NgayXepChuyen).HasColumnType("datetime");
            entity.Property(e => e.SoPhieu).HasMaxLength(50);
            entity.Property(e => e.TenChuyen).HasMaxLength(50);
            entity.Property(e => e.TrangThai).HasMaxLength(50);
        });

        modelBuilder.Entity<NvHeSoSoDoChuyenChiTiet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_NV_HeSo_SoDoChuyen_ChiTiet_1");

            entity.ToTable("NV_HeSo_SoDoChuyen_ChiTiet");

            entity.Property(e => e.HoTen).HasMaxLength(500);
            entity.Property(e => e.SoThe).HasMaxLength(500);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenCongDoan).HasMaxLength(500);

            entity.HasOne(d => d.HeSoNavigation).WithMany(p => p.NvHeSoSoDoChuyenChiTiets)
                .HasForeignKey(d => d.HeSoId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_HeSo_SoDoChuyen_ChiTiet_NV_HeSo_SoDoChuyen");

            entity.HasOne(d => d.TramCongDoanO).WithMany(p => p.NvHeSoSoDoChuyenChiTiets)
                .HasForeignKey(d => d.TramCongDoanOid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_HeSo_SoDoChuyen_ChiTiet_NV_SoDoChuyen_Tram_CongDoan");
        });

        modelBuilder.Entity<NvKeHoachSanXuat>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_KeHoachSanXuat");

            entity.HasIndex(e => e.Chuyen, "iChuyen_NV_KeHoachSanXuat");

            entity.HasIndex(e => e.SanPham, "iSanPham_NV_KeHoachSanXuat");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CompleteTime)
                .HasColumnType("datetime")
                .HasColumnName("complete_time");
            entity.Property(e => e.GhiChu).HasMaxLength(100);
            entity.Property(e => e.IsCompleted).HasColumnName("isCompleted");
            entity.Property(e => e.Khtid).HasColumnName("KHTId");
            entity.Property(e => e.LotNo).HasMaxLength(100);
            entity.Property(e => e.NgayBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayKetThuc).HasColumnType("datetime");
            entity.Property(e => e.NgaySanXuat).HasColumnType("datetime");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TinhTrang).HasMaxLength(100);

            entity.HasOne(d => d.ChuyenNavigation).WithMany(p => p.NvKeHoachSanXuats)
                .HasForeignKey(d => d.Chuyen)
                .HasConstraintName("FK_NV_KeHoachSanXuat_Chuyen");

            entity.HasOne(d => d.SanPhamNavigation).WithMany(p => p.NvKeHoachSanXuats)
                .HasForeignKey(d => d.SanPham)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_KeHoachSanXuat_SanPham");
        });

        modelBuilder.Entity<NvLaoDongNgay>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_LaoDongNgay");

            entity.HasIndex(e => e.LaoDongNgayChiTiets, "iLaoDongNgayChiTiets_NV_LaoDongNgay");

            entity.HasIndex(e => e.XiNghiep, "iXiNghiep_NV_LaoDongNgay");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.NgaySanXuat).HasColumnType("datetime");

            entity.HasOne(d => d.LaoDongNgayChiTietsNavigation).WithMany(p => p.NvLaoDongNgays)
                .HasForeignKey(d => d.LaoDongNgayChiTiets)
                .HasConstraintName("FK_NV_LaoDongNgay_LaoDongNgayChiTiets");

            entity.HasOne(d => d.XiNghiepNavigation).WithMany(p => p.NvLaoDongNgays)
                .HasForeignKey(d => d.XiNghiep)
                .HasConstraintName("FK_NV_LaoDongNgay_XiNghiep");
        });

        modelBuilder.Entity<NvLaoDongNgayChiTiet>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_LaoDongNgayChiTiet");

            entity.HasIndex(e => e.ChiTietLaoDong, "iChiTietLaoDong_NV_LaoDongNgayChiTiet");

            entity.HasIndex(e => e.CumChuyen, "iCumChuyen_NV_LaoDongNgayChiTiet");

            entity.HasIndex(e => e.LaoDongNgay, "iLaoDongNgay_NV_LaoDongNgayChiTiet");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Stt).HasColumnName("STT");

            entity.HasOne(d => d.ChiTietLaoDongNavigation).WithMany(p => p.NvLaoDongNgayChiTiets)
                .HasForeignKey(d => d.ChiTietLaoDong)
                .HasConstraintName("FK_NV_LaoDongNgayChiTiet_ChiTietLaoDong");

            entity.HasOne(d => d.CumChuyenNavigation).WithMany(p => p.NvLaoDongNgayChiTiets)
                .HasForeignKey(d => d.CumChuyen)
                .HasConstraintName("FK_NV_LaoDongNgayChiTiet_CumChuyen");

            entity.HasOne(d => d.LaoDongNgayNavigation).WithMany(p => p.NvLaoDongNgayChiTiets)
                .HasForeignKey(d => d.LaoDongNgay)
                .HasConstraintName("FK_NV_LaoDongNgayChiTiet_LaoDongNgay");
        });

        modelBuilder.Entity<NvLaoDongNgayChiTietLaoDong>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_LaoDongNgayChiTietLaoDong");

            entity.HasIndex(e => e.LaoDongNgayChiTiet, "iLaoDongNgayChiTiet_NV_LaoDongNgayChiTietLaoDong");

            entity.HasIndex(e => e.LaoDong, "iLaoDong_NV_LaoDongNgayChiTietLaoDong");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.ChucVu).HasMaxLength(100);
            entity.Property(e => e.Chuyen).HasMaxLength(100);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.XiNghiep).HasMaxLength(100);

            entity.HasOne(d => d.LaoDongNavigation).WithMany(p => p.NvLaoDongNgayChiTietLaoDongs)
                .HasForeignKey(d => d.LaoDong)
                .HasConstraintName("FK_NV_LaoDongNgayChiTietLaoDong_LaoDong");

            entity.HasOne(d => d.LaoDongNgayChiTietNavigation).WithMany(p => p.NvLaoDongNgayChiTietLaoDongs)
                .HasForeignKey(d => d.LaoDongNgayChiTiet)
                .HasConstraintName("FK_NV_LaoDongNgayChiTietLaoDong_LaoDongNgayChiTiet");
        });

        modelBuilder.Entity<NvNhapChiTietNangSuat>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_NhapChiTietNangSuat");

            entity.HasIndex(e => e.ChiTietNangSuatMaster, "iChiTietNangSuatMaster_NV_NhapChiTietNangSuat");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Empty).HasMaxLength(100);
            entity.Property(e => e.IdcheckPoint).HasColumnName("IDCheckPoint");
            entity.Property(e => e.Sl1).HasColumnName("SL_1");
            entity.Property(e => e.Sl10).HasColumnName("SL_10");
            entity.Property(e => e.Sl2).HasColumnName("SL_2");
            entity.Property(e => e.Sl3).HasColumnName("SL_3");
            entity.Property(e => e.Sl4).HasColumnName("SL_4");
            entity.Property(e => e.Sl5).HasColumnName("SL_5");
            entity.Property(e => e.Sl6).HasColumnName("SL_6");
            entity.Property(e => e.Sl7).HasColumnName("SL_7");
            entity.Property(e => e.Sl8).HasColumnName("SL_8");
            entity.Property(e => e.Sl9).HasColumnName("SL_9");
            entity.Property(e => e.TenCheckPoint).HasMaxLength(100);

            entity.HasOne(d => d.ChiTietNangSuatMasterNavigation).WithMany(p => p.NvNhapChiTietNangSuats)
                .HasForeignKey(d => d.ChiTietNangSuatMaster)
                .HasConstraintName("FK_NV_NhapChiTietNangSuat_ChiTietNangSuatMaster");
        });

        modelBuilder.Entity<NvNhapChiTietNangSuatMaster>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_NhapChiTietNangSuat_Master");

            entity.HasIndex(e => e.Chuyen, "iChuyen_NV_NhapChiTietNangSuat_Master");

            entity.HasIndex(e => e.SanPham, "iSanPham_NV_NhapChiTietNangSuat_Master");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(100);
            entity.Property(e => e.Khtid).HasColumnName("KHTId");
            entity.Property(e => e.LotNo).HasMaxLength(100);
            entity.Property(e => e.NgaySanXuat).HasColumnType("datetime");
            entity.Property(e => e.TinhTrang).HasMaxLength(100);

            entity.HasOne(d => d.ChuyenNavigation).WithMany(p => p.NvNhapChiTietNangSuatMasters)
                .HasForeignKey(d => d.Chuyen)
                .HasConstraintName("FK_NV_NhapChiTietNangSuat_Master_Chuyen");

            entity.HasOne(d => d.SanPhamNavigation).WithMany(p => p.NvNhapChiTietNangSuatMasters)
                .HasForeignKey(d => d.SanPham)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_NhapChiTietNangSuat_Master_SanPham");
        });

        modelBuilder.Entity<NvQuiTrinhCongNghe>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_QuiTrinhCongNghe");

            entity.HasIndex(e => e.ChungLoaiChiTiet, "iChungLoaiChiTiet_NV_QuiTrinhCongNghe");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_NV_QuiTrinhCongNghe");

            entity.HasIndex(e => e.SanPham, "iSanPham_NV_QuiTrinhCongNghe");

            entity.HasIndex(e => e.SanPhamPo, "iSanPham_PO_NV_QuiTrinhCongNghe");

            entity.HasIndex(e => e.SoPhieu, "iSoPhieu_NV_QuiTrinhCongNghe").IsUnique();

            entity.HasIndex(e => e.ThoiGianLamViecDm, "iThoiGianLamViecDM_NV_QuiTrinhCongNghe");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_NV_QuiTrinhCongNghe");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.ChungLoai).HasMaxLength(100);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SanPhamCungCauTruc).HasMaxLength(100);
            entity.Property(e => e.SanPhamPo).HasColumnName("SanPham_PO");
            entity.Property(e => e.SoPhieu).HasMaxLength(100);
            entity.Property(e => e.ThoiGianLamViecDm).HasColumnName("ThoiGianLamViecDM");
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.ChungLoaiChiTietNavigation).WithMany(p => p.NvQuiTrinhCongNghes)
                .HasForeignKey(d => d.ChungLoaiChiTiet)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ChungLoaiChiTiet");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.NvQuiTrinhCongNgheCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_CreatedBy");

            entity.HasOne(d => d.SanPhamNavigation).WithMany(p => p.NvQuiTrinhCongNghes)
                .HasForeignKey(d => d.SanPham)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_SanPham");

            entity.HasOne(d => d.SanPhamPoNavigation).WithMany(p => p.NvQuiTrinhCongNghes)
                .HasForeignKey(d => d.SanPhamPo)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_SanPham_PO");

            entity.HasOne(d => d.ThoiGianLamViecDmNavigation).WithMany(p => p.NvQuiTrinhCongNghes)
                .HasForeignKey(d => d.ThoiGianLamViecDm)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ThoiGianLamViecDM");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.NvQuiTrinhCongNgheUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_UpdatedBy");
        });

        modelBuilder.Entity<NvQuiTrinhCongNgheChiTiet>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_QuiTrinhCongNghe_ChiTiet");

            entity.HasIndex(e => e.ChiTiet, "iChiTiet_NV_QuiTrinhCongNghe_ChiTiet");

            entity.HasIndex(e => e.ChungLoaiThietBi, "iChungLoaiThietBi_NV_QuiTrinhCongNghe_ChiTiet");

            entity.HasIndex(e => e.CongDoanChuan, "iCongDoanChuan_NV_QuiTrinhCongNghe_ChiTiet");

            entity.HasIndex(e => e.CongDoan, "iCongDoan_NV_QuiTrinhCongNghe_ChiTiet");

            entity.HasIndex(e => e.CumCongDoanC, "iCumCongDoanC_NV_QuiTrinhCongNghe_ChiTiet");

            entity.HasIndex(e => e.DinhMuc, "iDinhMuc_NV_QuiTrinhCongNghe_ChiTiet");

            entity.HasIndex(e => e.QuiTrinh, "iQuiTrinh_NV_QuiTrinhCongNghe_ChiTiet");

            entity.HasIndex(e => e.QuyCachThietBi, "iQuyCachThietBi_NV_QuiTrinhCongNghe_ChiTiet");

            entity.HasIndex(e => e.QuyCach, "iQuyCach_NV_QuiTrinhCongNghe_ChiTiet");

            entity.HasIndex(e => e.ThoiGianDm, "iThoiGianDM_NV_QuiTrinhCongNghe_ChiTiet");

            entity.HasIndex(e => e.ViTri, "iViTri_NV_QuiTrinhCongNghe_ChiTiet");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(100);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.ThoiGianDm).HasColumnName("ThoiGianDM");

            entity.HasOne(d => d.ChiTietNavigation).WithMany(p => p.NvQuiTrinhCongNgheChiTiets)
                .HasForeignKey(d => d.ChiTiet)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ChiTiet_ChiTiet");

            entity.HasOne(d => d.ChungLoaiThietBiNavigation).WithMany(p => p.NvQuiTrinhCongNgheChiTiets)
                .HasForeignKey(d => d.ChungLoaiThietBi)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ChiTiet_ChungLoaiThietBi");

            entity.HasOne(d => d.CongDoanNavigation).WithMany(p => p.NvQuiTrinhCongNgheChiTiets)
                .HasForeignKey(d => d.CongDoan)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ChiTiet_CongDoan");

            entity.HasOne(d => d.CongDoanChuanNavigation).WithMany(p => p.NvQuiTrinhCongNgheChiTiets)
                .HasForeignKey(d => d.CongDoanChuan)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ChiTiet_CongDoanChuan");

            entity.HasOne(d => d.CumCongDoanCNavigation).WithMany(p => p.NvQuiTrinhCongNgheChiTiets)
                .HasForeignKey(d => d.CumCongDoanC)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ChiTiet_CumCongDoanC");

            entity.HasOne(d => d.DinhMucNavigation).WithMany(p => p.NvQuiTrinhCongNgheChiTiets)
                .HasForeignKey(d => d.DinhMuc)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ChiTiet_DinhMuc");

            entity.HasOne(d => d.QuiTrinhNavigation).WithMany(p => p.NvQuiTrinhCongNgheChiTiets)
                .HasForeignKey(d => d.QuiTrinh)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ChiTiet_QuiTrinh");

            entity.HasOne(d => d.QuyCachNavigation).WithMany(p => p.NvQuiTrinhCongNgheChiTiets)
                .HasForeignKey(d => d.QuyCach)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ChiTiet_QuyCach");

            entity.HasOne(d => d.QuyCachThietBiNavigation).WithMany(p => p.NvQuiTrinhCongNgheChiTiets)
                .HasForeignKey(d => d.QuyCachThietBi)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ChiTiet_QuyCachThietBi");

            entity.HasOne(d => d.ThoiGianDmNavigation).WithMany(p => p.NvQuiTrinhCongNgheChiTiets)
                .HasForeignKey(d => d.ThoiGianDm)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ChiTiet_ThoiGianDM");

            entity.HasOne(d => d.ViTriNavigation).WithMany(p => p.NvQuiTrinhCongNgheChiTiets)
                .HasForeignKey(d => d.ViTri)
                .HasConstraintName("FK_NV_QuiTrinhCongNghe_ChiTiet_ViTri");
        });

        modelBuilder.Entity<NvQuiTrinhCongNgheDonGiaChiTiet>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_QuiTrinhCongNgheDonGia_ChiTiet");

            entity.HasIndex(e => e.ChiTiet, "iChiTiet_NV_QuiTrinhCongNgheDonGia_ChiTiet");

            entity.HasIndex(e => e.ChungLoaiThietBi, "iChungLoaiThietBi_NV_QuiTrinhCongNgheDonGia_ChiTiet");

            entity.HasIndex(e => e.CongDoanChuan, "iCongDoanChuan_NV_QuiTrinhCongNgheDonGia_ChiTiet");

            entity.HasIndex(e => e.CongDoan, "iCongDoan_NV_QuiTrinhCongNgheDonGia_ChiTiet");

            entity.HasIndex(e => e.CumCongDoanC, "iCumCongDoanC_NV_QuiTrinhCongNgheDonGia_ChiTiet");

            entity.HasIndex(e => e.DinhMuc, "iDinhMuc_NV_QuiTrinhCongNgheDonGia_ChiTiet");

            entity.HasIndex(e => e.QuiTrinh, "iQuiTrinh_NV_QuiTrinhCongNgheDonGia_ChiTiet");

            entity.HasIndex(e => e.QuyCach, "iQuyCach_NV_QuiTrinhCongNgheDonGia_ChiTiet");

            entity.HasIndex(e => e.ThoiGianDm, "iThoiGianDM_NV_QuiTrinhCongNgheDonGia_ChiTiet");

            entity.HasIndex(e => e.ViTri, "iViTri_NV_QuiTrinhCongNgheDonGia_ChiTiet");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(100);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.ThoiGianDm).HasColumnName("ThoiGianDM");

            entity.HasOne(d => d.ChiTietNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGiaChiTiets)
                .HasForeignKey(d => d.ChiTiet)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_ChiTiet_ChiTiet");

            entity.HasOne(d => d.ChungLoaiThietBiNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGiaChiTiets)
                .HasForeignKey(d => d.ChungLoaiThietBi)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_ChiTiet_ChungLoaiThietBi");

            entity.HasOne(d => d.CongDoanNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGiaChiTiets)
                .HasForeignKey(d => d.CongDoan)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_ChiTiet_CongDoan");

            entity.HasOne(d => d.CongDoanChuanNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGiaChiTiets)
                .HasForeignKey(d => d.CongDoanChuan)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_ChiTiet_CongDoanChuan");

            entity.HasOne(d => d.CumCongDoanCNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGiaChiTiets)
                .HasForeignKey(d => d.CumCongDoanC)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_ChiTiet_CumCongDoanC");

            entity.HasOne(d => d.DinhMucNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGiaChiTiets)
                .HasForeignKey(d => d.DinhMuc)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_ChiTiet_DinhMuc");

            entity.HasOne(d => d.QuiTrinhNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGiaChiTiets)
                .HasForeignKey(d => d.QuiTrinh)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_ChiTiet_QuiTrinh");

            entity.HasOne(d => d.QuyCachNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGiaChiTiets)
                .HasForeignKey(d => d.QuyCach)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_ChiTiet_QuyCach");

            entity.HasOne(d => d.ThoiGianDmNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGiaChiTiets)
                .HasForeignKey(d => d.ThoiGianDm)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_ChiTiet_ThoiGianDM");

            entity.HasOne(d => d.ViTriNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGiaChiTiets)
                .HasForeignKey(d => d.ViTri)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_ChiTiet_ViTri");
        });

        modelBuilder.Entity<NvQuiTrinhCongNgheDonGium>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_QuiTrinhCongNgheDonGia");

            entity.HasIndex(e => e.SanPham, "iSanPham_NV_QuiTrinhCongNgheDonGia");

            entity.HasIndex(e => e.SanPhamPo, "iSanPham_PO_NV_QuiTrinhCongNgheDonGia");

            entity.HasIndex(e => e.SoPhieu, "iSoPhieu_NV_QuiTrinhCongNgheDonGia").IsUnique();

            entity.HasIndex(e => e.ThoiGianLamViecDm, "iThoiGianLamViecDM_NV_QuiTrinhCongNgheDonGia");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.ChungLoai).HasMaxLength(100);
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SanPhamPo).HasColumnName("SanPham_PO");
            entity.Property(e => e.SoPhieu).HasMaxLength(100);
            entity.Property(e => e.ThoiGianLamViecDm).HasColumnName("ThoiGianLamViecDM");

            entity.HasOne(d => d.SanPhamNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGia)
                .HasForeignKey(d => d.SanPham)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_SanPham");

            entity.HasOne(d => d.SanPhamPoNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGia)
                .HasForeignKey(d => d.SanPhamPo)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_SanPham_PO");

            entity.HasOne(d => d.ThoiGianLamViecDmNavigation).WithMany(p => p.NvQuiTrinhCongNgheDonGia)
                .HasForeignKey(d => d.ThoiGianLamViecDm)
                .HasConstraintName("FK_NV_QuiTrinhCongNgheDonGia_ThoiGianLamViecDM");
        });

        modelBuilder.Entity<NvSoDoChuyen>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_SoDoChuyen");

            entity.HasIndex(e => e.Chuyen, "iChuyen_NV_SoDoChuyen");

            entity.HasIndex(e => e.QuiTrinh, "iQuiTrinh_NV_SoDoChuyen");

            entity.HasIndex(e => e.SoPhieu, "iSoPhieu_NV_SoDoChuyen").IsUnique();

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.IsActived).HasColumnName("isActived");
            entity.Property(e => e.SoPhieu).HasMaxLength(100);
            //entity.Property(e => e.SumTtgtk).HasColumnName("Sum_TTGTK");
            entity.Property(e => e.TiLeCanBangChuyenMucTieu).HasDefaultValue(85);

            entity.HasOne(d => d.ChuyenNavigation).WithMany(p => p.NvSoDoChuyens)
                .HasForeignKey(d => d.Chuyen)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_SoDoChuyen_Chuyen");

            entity.HasOne(d => d.QuiTrinhNavigation).WithMany(p => p.NvSoDoChuyens)
                .HasForeignKey(d => d.QuiTrinh)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_SoDoChuyen_QuiTrinh");
        });

        modelBuilder.Entity<NvSoDoChuyenFile>(entity =>
        {
            entity.ToTable("NV_SoDoChuyen_File");

            entity.HasOne(d => d.SoDoChuyenNavigation).WithMany(p => p.NvSoDoChuyenFiles)
                .HasForeignKey(d => d.SoDoChuyen)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_SoDoChuyen_File_NV_SoDoChuyen");
        });

        modelBuilder.Entity<NvSoDoChuyenFileVersion>(entity =>
        {
            entity.ToTable("NV_SoDoChuyen_File_Version");

            entity.Property(e => e.NgayBanHanh).HasColumnType("datetime");
        });

        modelBuilder.Entity<NvSoDoChuyenKhaiBaoDinhMuc>(entity =>
        {
            entity.ToTable("NV_SoDoChuyen_KhaiBaoDinhMuc");

            entity.Property(e => e.DinhMuc)
                .HasComputedColumnSql("(CONVERT([decimal](6,0),round(([DBO].[Lay_So_Giay_Lam_Viec_NguyenNgay]([TenChuyen])/CONVERT([decimal](6,0),[SAM]))*[SoLaoDong],(0))))", false)
                .HasColumnType("decimal(6, 0)");
            entity.Property(e => e.KhachHang).HasMaxLength(150);
            entity.Property(e => e.MaHang).HasMaxLength(150);
            entity.Property(e => e.Sam).HasColumnName("SAM");
            entity.Property(e => e.TenChuyen).HasMaxLength(50);
        });

        modelBuilder.Entity<NvSoDoChuyenMuiTen>(entity =>
        {
            entity.ToTable("NV_SoDoChuyen_MuiTen");

            entity.Property(e => e.ImageName).HasMaxLength(50);
            entity.Property(e => e.Px).HasColumnName("PX");
            entity.Property(e => e.Py).HasColumnName("PY");
        });

        modelBuilder.Entity<NvSoDoChuyenTram>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_SoDoChuyen_Tram");

            entity.HasIndex(e => e.CumCongDoan, "iCumCongDoan_NV_SoDoChuyen_Tram");

            entity.HasIndex(e => e.SoDoChuyen, "iSoDoChuyen_NV_SoDoChuyen_Tram");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.IsChon)
                .HasDefaultValue(false)
                .HasColumnName("isChon");
            entity.Property(e => e.Ns).HasColumnName("NS");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.SttsoDoChuyen).HasColumnName("STTSoDoChuyen");
            entity.Property(e => e.TenTram).HasMaxLength(100);
            entity.Property(e => e.Ttgtt).HasColumnName("TTGTT");

            entity.HasOne(d => d.CumCongDoanNavigation).WithMany(p => p.NvSoDoChuyenTrams)
                .HasForeignKey(d => d.CumCongDoan)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_CumCongDoan");

            entity.HasOne(d => d.SoDoChuyenNavigation).WithMany(p => p.NvSoDoChuyenTrams)
                .HasForeignKey(d => d.SoDoChuyen)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_SoDoChuyen");
        });

        modelBuilder.Entity<NvSoDoChuyenTramChungLoaiThietBi>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_SoDoChuyen_Tram_ChungLoaiThietBi");

            entity.HasIndex(e => e.ChungLoaiThietBi, "iChungLoaiThietBi_NV_SoDoChuyen_Tram_ChungLoaiThietBi");

            entity.HasIndex(e => e.Tram, "iTram_NV_SoDoChuyen_Tram_ChungLoaiThietBi");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Stt).HasColumnName("STT");

            entity.HasOne(d => d.ChungLoaiThietBiNavigation).WithMany(p => p.NvSoDoChuyenTramChungLoaiThietBis)
                .HasForeignKey(d => d.ChungLoaiThietBi)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_ChungLoaiThietBi_ChungLoaiThietBi");

            entity.HasOne(d => d.TramNavigation).WithMany(p => p.NvSoDoChuyenTramChungLoaiThietBis)
                .HasForeignKey(d => d.Tram)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_ChungLoaiThietBi_Tram");
        });

        modelBuilder.Entity<NvSoDoChuyenTramCongDoan>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_SoDoChuyen_Tram_CongDoan");

            entity.HasIndex(e => e.CongDoan, "iCongDoan_NV_SoDoChuyen_Tram_CongDoan");

            entity.HasIndex(e => e.Tram, "iTram_NV_SoDoChuyen_Tram_CongDoan");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenCongDoanTach).HasMaxLength(100);

            entity.HasOne(d => d.CongDoanNavigation).WithMany(p => p.NvSoDoChuyenTramCongDoans)
                .HasForeignKey(d => d.CongDoan)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_CongDoan_CongDoan");

            entity.HasOne(d => d.TramNavigation).WithMany(p => p.NvSoDoChuyenTramCongDoans)
                .HasForeignKey(d => d.Tram)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_CongDoan_Tram");

            entity.HasOne(d => d.CongDoanChuanNavigation).WithMany(p => p.NvSoDoChuyenTramCongDoans)
                .HasForeignKey(d => d.CongDoanChuan)
                .OnDelete(DeleteBehavior.Cascade);

        });

        modelBuilder.Entity<NvSoDoChuyenTramLaoDong>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_SoDoChuyen_Tram_LaoDong");

            entity.HasIndex(e => e.LaoDong, "iLaoDong_NV_SoDoChuyen_Tram_LaoDong");

            entity.HasIndex(e => e.Tram, "iTram_NV_SoDoChuyen_Tram_LaoDong");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Stt).HasColumnName("STT");

            entity.HasOne(d => d.LaoDongNavigation).WithMany(p => p.NvSoDoChuyenTramLaoDongs)
                .HasForeignKey(d => d.LaoDong)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_LaoDong_LaoDong");

            entity.HasOne(d => d.TramNavigation).WithMany(p => p.NvSoDoChuyenTramLaoDongs)
                .HasForeignKey(d => d.Tram)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_LaoDong_Tram");
        });

        modelBuilder.Entity<NvSoDoChuyenTramSoMayThietBi>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_SoDoChuyen_Tram_SoMayThietBi");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_NV_SoDoChuyen_Tram_SoMayThietBi");

            entity.HasIndex(e => e.SoDoChuyenTram, "iSoDoChuyen_Tram_NV_SoDoChuyen_Tram_SoMayThietBi");

            entity.HasIndex(e => e.ThietBi, "iThietBi_NV_SoDoChuyen_Tram_SoMayThietBi");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_NV_SoDoChuyen_Tram_SoMayThietBi");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.SoDoChuyenTram).HasColumnName("SoDoChuyen_Tram");
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.NvSoDoChuyenTramSoMayThietBiCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_SoMayThietBi_CreatedBy");

            entity.HasOne(d => d.SoDoChuyenTramNavigation).WithMany(p => p.NvSoDoChuyenTramSoMayThietBis)
                .HasForeignKey(d => d.SoDoChuyenTram)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_SoMayThietBi_SoDoChuyen_Tram");

            entity.HasOne(d => d.ThietBiNavigation).WithMany(p => p.NvSoDoChuyenTramSoMayThietBis)
                .HasForeignKey(d => d.ThietBi)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_SoMayThietBi_ThietBi");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.NvSoDoChuyenTramSoMayThietBiUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_SoMayThietBi_UpdatedBy");
        });

        modelBuilder.Entity<NvSoDoChuyenTramSoMayThietBiBanHanh>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_SoDoChuyen_Tram_SoMayThietBi_BanHanh");

            entity.HasIndex(e => e.CreatedBy, "iCreatedBy_NV_SoDoChuyen_Tram_SoMayThietBi_BanHanh");

            entity.HasIndex(e => e.UpdatedBy, "iUpdatedBy_NV_SoDoChuyen_Tram_SoMayThietBi_BanHanh");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.MaThietBi).HasMaxLength(100);
            entity.Property(e => e.SoDoChuyen).HasMaxLength(100);
            entity.Property(e => e.SoundPlayerTopic).HasMaxLength(100);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.Stttram).HasColumnName("STTTram");
            entity.Property(e => e.TenTram).HasMaxLength(100);
            entity.Property(e => e.UpdatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.NvSoDoChuyenTramSoMayThietBiBanHanhCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_SoMayThietBi_BanHanh_CreatedBy");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.NvSoDoChuyenTramSoMayThietBiBanHanhUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_SoMayThietBi_BanHanh_UpdatedBy");
        });

        modelBuilder.Entity<NvSoDoChuyenTramThietBiHoTro>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("NV_SoDoChuyen_Tram_ThietBiHoTro");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.KiHieu).HasMaxLength(50);

            entity.HasOne(d => d.TramNavigation).WithMany(p => p.NvSoDoChuyenTramThietBiHoTros)
                .HasForeignKey(d => d.Tram)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_NV_SoDoChuyen_Tram_ThietBiHoTro_NV_SoDoChuyen_Tram");
        });

        modelBuilder.Entity<Party>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("Party");

            entity.HasIndex(e => e.Address1, "iAddress1_Party");

            entity.HasIndex(e => e.Address2, "iAddress2_Party");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_Party");

            entity.HasIndex(e => e.ObjectType, "iObjectType_Party");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");

            entity.HasOne(d => d.Address1Navigation).WithMany(p => p.PartyAddress1Navigations)
                .HasForeignKey(d => d.Address1)
                .HasConstraintName("FK_Party_Address1");

            entity.HasOne(d => d.Address2Navigation).WithMany(p => p.PartyAddress2Navigations)
                .HasForeignKey(d => d.Address2)
                .HasConstraintName("FK_Party_Address2");

            entity.HasOne(d => d.ObjectTypeNavigation).WithMany(p => p.Parties)
                .HasForeignKey(d => d.ObjectType)
                .HasConstraintName("FK_Party_ObjectType");
        });

        modelBuilder.Entity<PermissionPolicyActionPermissionObject>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("PermissionPolicyActionPermissionObject");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_PermissionPolicyActionPermissionObject");

            entity.HasIndex(e => e.Role, "iRole_PermissionPolicyActionPermissionObject");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.ActionId).HasMaxLength(100);
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.PermissionPolicyActionPermissionObjects)
                .HasForeignKey(d => d.Role)
                .HasConstraintName("FK_PermissionPolicyActionPermissionObject_Role");
        });

        modelBuilder.Entity<PermissionPolicyMemberPermissionsObject>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("PermissionPolicyMemberPermissionsObject");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_PermissionPolicyMemberPermissionsObject");

            entity.HasIndex(e => e.TypePermissionObject, "iTypePermissionObject_PermissionPolicyMemberPermissionsObject");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");

            entity.HasOne(d => d.TypePermissionObjectNavigation).WithMany(p => p.PermissionPolicyMemberPermissionsObjects)
                .HasForeignKey(d => d.TypePermissionObject)
                .HasConstraintName("FK_PermissionPolicyMemberPermissionsObject_TypePermissionObject");
        });

        modelBuilder.Entity<PermissionPolicyNavigationPermissionsObject>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("PermissionPolicyNavigationPermissionsObject");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_PermissionPolicyNavigationPermissionsObject");

            entity.HasIndex(e => e.Role, "iRole_PermissionPolicyNavigationPermissionsObject");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.PermissionPolicyNavigationPermissionsObjects)
                .HasForeignKey(d => d.Role)
                .HasConstraintName("FK_PermissionPolicyNavigationPermissionsObject_Role");
        });

        modelBuilder.Entity<PermissionPolicyObjectPermissionsObject>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("PermissionPolicyObjectPermissionsObject");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_PermissionPolicyObjectPermissionsObject");

            entity.HasIndex(e => e.TypePermissionObject, "iTypePermissionObject_PermissionPolicyObjectPermissionsObject");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");

            entity.HasOne(d => d.TypePermissionObjectNavigation).WithMany(p => p.PermissionPolicyObjectPermissionsObjects)
                .HasForeignKey(d => d.TypePermissionObject)
                .HasConstraintName("FK_PermissionPolicyObjectPermissionsObject_TypePermissionObject");
        });

        modelBuilder.Entity<PermissionPolicyRole>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("PermissionPolicyRole");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_PermissionPolicyRole");

            entity.HasIndex(e => e.ObjectType, "iObjectType_PermissionPolicyRole");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.ObjectTypeNavigation).WithMany(p => p.PermissionPolicyRoles)
                .HasForeignKey(d => d.ObjectType)
                .HasConstraintName("FK_PermissionPolicyRole_ObjectType");
        });

        modelBuilder.Entity<PermissionPolicyTypePermissionsObject>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("PermissionPolicyTypePermissionsObject");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_PermissionPolicyTypePermissionsObject");

            entity.HasIndex(e => e.Role, "iRole_PermissionPolicyTypePermissionsObject");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.PermissionPolicyTypePermissionsObjects)
                .HasForeignKey(d => d.Role)
                .HasConstraintName("FK_PermissionPolicyTypePermissionsObject_Role");
        });

        modelBuilder.Entity<PermissionPolicyUser>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("PermissionPolicyUser");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_PermissionPolicyUser");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        modelBuilder.Entity<PermissionPolicyUserUsersPermissionPolicyRoleRole>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("PermissionPolicyUserUsers_PermissionPolicyRoleRoles");

            entity.HasIndex(e => new { e.Roles, e.Users }, "iRolesUsers_PermissionPolicyUserUsers_PermissionPolicyRoleRoles").IsUnique();

            entity.HasIndex(e => e.Roles, "iRoles_PermissionPolicyUserUsers_PermissionPolicyRoleRoles");

            entity.HasIndex(e => e.Users, "iUsers_PermissionPolicyUserUsers_PermissionPolicyRoleRoles");

            entity.Property(e => e.Oid)
                .ValueGeneratedNever()
                .HasColumnName("OID");

            entity.HasOne(d => d.RolesNavigation).WithMany(p => p.PermissionPolicyUserUsersPermissionPolicyRoleRoles)
                .HasForeignKey(d => d.Roles)
                .HasConstraintName("FK_PermissionPolicyUserUsers_PermissionPolicyRoleRoles_Roles");

            entity.HasOne(d => d.UsersNavigation).WithMany(p => p.PermissionPolicyUserUsersPermissionPolicyRoleRoles)
                .HasForeignKey(d => d.Users)
                .HasConstraintName("FK_PermissionPolicyUserUsers_PermissionPolicyRoleRoles_Users");
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("Person");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Birthday).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.MiddleName).HasMaxLength(100);

            entity.HasOne(d => d.OidNavigation).WithOne(p => p.Person)
                .HasForeignKey<Person>(d => d.Oid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Person_Oid");
        });

        modelBuilder.Entity<PhanQuyen>(entity =>
        {
            entity.ToTable("PhanQuyen");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.TaiKhoan).HasMaxLength(50);
            entity.Property(e => e.TenNut).HasMaxLength(50);
        });

        modelBuilder.Entity<PhieuYeuCauThietBiCongCuSanXuat>(entity =>
        {
            entity.ToTable("PhieuYeuCauThietBiCongCuSanXuat");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.NgayCdxacNhan)
                .HasColumnType("datetime")
                .HasColumnName("NgayCDXacNhan");
            entity.Property(e => e.NgayDat).HasColumnType("datetime");
            entity.Property(e => e.NgayGiao).HasColumnType("datetime");
            entity.Property(e => e.NgayKhoaPhieu).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NguoiLamSdc)
                .HasMaxLength(500)
                .HasColumnName("NguoiLamSDC");
            entity.Property(e => e.TenCdxacNhan).HasColumnName("TenCDXacNhan");
        });

        modelBuilder.Entity<PhoneNumber>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("PhoneNumber");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_PhoneNumber");

            entity.HasIndex(e => e.Party, "iParty_PhoneNumber");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Number).HasMaxLength(100);
            entity.Property(e => e.PhoneType).HasMaxLength(100);

            entity.HasOne(d => d.PartyNavigation).WithMany(p => p.PhoneNumbers)
                .HasForeignKey(d => d.Party)
                .HasConstraintName("FK_PhoneNumber_Party");
        });

        modelBuilder.Entity<ProAql>(entity =>
        {
            entity.ToTable("pro_aql");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Aql)
                .HasMaxLength(50)
                .HasColumnName("aql");
            entity.Property(e => e.SoLuongDonHangDen).HasColumnName("so_luong_don_hang_den");
            entity.Property(e => e.SoLuongDonHangTu).HasColumnName("so_luong_don_hang_tu");
            entity.Property(e => e.SoLuongKiem).HasColumnName("so_luong_kiem");
            entity.Property(e => e.SoLuongSeFail).HasColumnName("so_luong_se_fail");
            entity.Property(e => e.SoLuongSePass).HasColumnName("so_luong_se_pass");
        });

        modelBuilder.Entity<ProBienBanKiemRap>(entity =>
        {
            entity.ToTable("pro_bien_ban_kiem_rap");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Dhid).HasColumnName("dhid");
            entity.Property(e => e.DieuChinhRap)
                .HasColumnType("text")
                .HasColumnName("dieu_chinh_rap");
            entity.Property(e => e.DonVi).HasColumnName("don_vi");
            entity.Property(e => e.DuDieuKienVaoChuyen).HasColumnName("du_dieu_kien_vao_chuyen");
            entity.Property(e => e.IsRaChuyen).HasColumnName("is_ra_chuyen");
            entity.Property(e => e.KetQuaTestVai)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("ket_qua_test_vai");
            entity.Property(e => e.KhachHang).HasColumnName("khach_hang");
            entity.Property(e => e.LuuY)
                .HasColumnType("text")
                .HasColumnName("luu_y");
            entity.Property(e => e.MaSanPham)
                .HasMaxLength(150)
                .HasColumnName("ma_san_pham");
            entity.Property(e => e.Machungloai)
                .HasMaxLength(50)
                .HasColumnName("machungloai");
            entity.Property(e => e.NgayTao)
                .HasColumnType("datetime")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.NguoiTao).HasColumnName("nguoi_tao");
            entity.Property(e => e.NhanXetChung)
                .HasColumnType("text")
                .HasColumnName("nhan_xet_chung");
            entity.Property(e => e.Rap).HasColumnName("rap");
            entity.Property(e => e.Version).HasColumnName("version");
        });

        modelBuilder.Entity<ProBienBanKiemRapChiTiet>(entity =>
        {
            entity.ToTable("pro_bien_ban_kiem_rap_chi_tiet");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CodeThongSoDo)
                .HasMaxLength(50)
                .HasColumnName("code_thong_so_do");
            entity.Property(e => e.IdBanKiemTraRap).HasColumnName("id_ban_kiem_tra_rap");
            entity.Property(e => e.IdDungSaiMax).HasColumnName("id_dung_sai_max");
            entity.Property(e => e.IdDungSaiMin).HasColumnName("id_dung_sai_min");
            entity.Property(e => e.IdQuyCachDo).HasColumnName("id_quy_cach_do");
            entity.Property(e => e.IdThongSoDo).HasColumnName("id_thong_so_do");
            entity.Property(e => e.IdViTriDo).HasColumnName("id_vi_tri_do");
            entity.Property(e => e.NameDungSaiMax)
                .HasMaxLength(50)
                .HasColumnName("name_dung_sai_max");
            entity.Property(e => e.NameDungSaiMin)
                .HasMaxLength(50)
                .HasColumnName("name_dung_sai_min");
            entity.Property(e => e.NameQuyCachDo).HasColumnName("name_quy_cach_do");
            entity.Property(e => e.NameViTriDo).HasColumnName("name_vi_tri_do");
            entity.Property(e => e.Size)
                .HasMaxLength(50)
                .HasColumnName("size");
            entity.Property(e => e.Stt).HasColumnName("stt");
            entity.Property(e => e.ThongSoDoCoRut)
                .HasMaxLength(50)
                .HasColumnName("thong_so_do_co_rut");
            entity.Property(e => e.ThongSoDoSpSizeMasterId)
                .HasDefaultValue(0L)
                .HasColumnName("thong_so_do_sp_size_master_id");
            entity.Property(e => e.ValueSize)
                .HasMaxLength(50)
                .HasColumnName("value_size");
            entity.Property(e => e.ValueSizeInput)
                .HasMaxLength(250)
                .HasColumnName("value_size_input");
        });

        modelBuilder.Entity<ProCapNhatGiaChoMaHang>(entity =>
        {
            entity.ToTable("Pro_CapNhatGiaChoMaHang");

            entity.Property(e => e.CumPo)
                .HasMaxLength(250)
                .HasColumnName("CumPO");
            entity.Property(e => e.IdKhsx).HasColumnName("IdKHSX");
            entity.Property(e => e.MaChungLoai).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NguoiCapNhat).HasMaxLength(250);
            entity.Property(e => e.TenChuyen).HasMaxLength(50);
        });

        modelBuilder.Entity<ProCapNhatKeHoachTrongNgay>(entity =>
        {
            entity.ToTable("Pro_CapNhatKeHoachTrongNgay");

            entity.Property(e => e.CumPo)
                .HasMaxLength(250)
                .HasColumnName("CumPO");
            entity.Property(e => e.IdKhsx).HasColumnName("IdKHSX");
            entity.Property(e => e.MaChungLoai).HasMaxLength(250);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NguoiCapNhat).HasMaxLength(250);
            entity.Property(e => e.TenChuyen).HasMaxLength(250);
        });

        modelBuilder.Entity<ProCaptionNgoaiGioNgay>(entity =>
        {
            entity.ToTable("Pro_Caption_NgoaiGio_Ngay");

            entity.Property(e => e.Caption).HasMaxLength(50);
            entity.Property(e => e.Ngay).HasColumnType("datetime");
        });

        modelBuilder.Entity<ProCheckPoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_CHECK_POINT");

            entity.ToTable("pro_check_point");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(500)
                .HasColumnName("code");
            entity.Property(e => e.ProChuyenId).HasColumnName("pro_chuyen_id");
            entity.Property(e => e.ProCongDoanId).HasColumnName("pro_cong_doan_id");
            entity.Property(e => e.Ten)
                .HasMaxLength(255)
                .HasColumnName("ten");
            entity.Property(e => e.TenChuyenMay)
                .HasMaxLength(255)
                .HasColumnName("ten_chuyen_may");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");

            entity.HasOne(d => d.ProChuyen).WithMany(p => p.ProCheckPoints)
                .HasForeignKey(d => d.ProChuyenId)
                .HasConstraintName("fk_pro_check_point_pro_chuyen_id");

            entity.HasOne(d => d.ProCongDoan).WithMany(p => p.ProCheckPoints)
                .HasForeignKey(d => d.ProCongDoanId)
                .HasConstraintName("fk_pro_check_point_pro_cong_doan_id");
        });

        modelBuilder.Entity<ProChungLoaiSanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_CHUNG_LOAI_SAN_PHAM");

            entity.ToTable("pro_chung_loai_san_pham");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.TenChungLoai)
                .HasMaxLength(255)
                .HasColumnName("ten_chung_loai");
        });

        modelBuilder.Entity<ProChuyen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_CHUYEN");

            entity.ToTable("pro_chuyen");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.ProLoaiChuyenId).HasColumnName("pro_loai_chuyen_id");
            entity.Property(e => e.ProNhaMayId).HasColumnName("pro_nha_may_id");
            entity.Property(e => e.Stt).HasColumnName("stt");
            entity.Property(e => e.Ten)
                .HasMaxLength(255)
                .HasColumnName("ten");
            entity.Property(e => e.TenLoaiChuyen)
                .HasMaxLength(255)
                .HasColumnName("ten_loai_chuyen");
            entity.Property(e => e.Xuongid).HasColumnName("xuongid");

            entity.HasOne(d => d.ProLoaiChuyen).WithMany(p => p.ProChuyens)
                .HasForeignKey(d => d.ProLoaiChuyenId)
                .HasConstraintName("fk_pro_chuyen_pro_loai_chuyen_id");

            entity.HasOne(d => d.ProNhaMay).WithMany(p => p.ProChuyens)
                .HasForeignKey(d => d.ProNhaMayId)
                .HasConstraintName("fk_pro_chuyen_pro_nha_may_id");
        });

        modelBuilder.Entity<ProCongDoan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_CONG_DOAN");

            entity.ToTable("pro_cong_doan");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.NhomCongDoan)
                .HasMaxLength(255)
                .HasColumnName("nhom_cong_doan");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.ProNhomCongDoanId).HasColumnName("pro_nhom_cong_doan_id");
            entity.Property(e => e.Ten)
                .HasMaxLength(255)
                .HasColumnName("ten");

            entity.HasOne(d => d.ProNhomCongDoan).WithMany(p => p.ProCongDoans)
                .HasForeignKey(d => d.ProNhomCongDoanId)
                .HasConstraintName("fk_pro_cong_doan_pro_nhom_cong_doan_id");
        });

        modelBuilder.Entity<ProCongTy>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_CONG_TY");

            entity.ToTable("pro_cong_ty");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DiaChi)
                .HasMaxLength(255)
                .HasColumnName("dia_chi");
            entity.Property(e => e.Mst)
                .HasMaxLength(255)
                .HasColumnName("mst");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.Ten)
                .HasMaxLength(255)
                .HasColumnName("ten");
        });

        modelBuilder.Entity<ProCumLoi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_CUM_LOI");

            entity.ToTable("pro_cum_loi");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IsThanhPham).HasColumnName("is_thanh_pham");
            entity.Property(e => e.Mau)
                .HasMaxLength(255)
                .HasColumnName("mau");
            entity.Property(e => e.Ten)
                .HasMaxLength(255)
                .HasColumnName("ten");
        });

        modelBuilder.Entity<ProFinal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_FINAL");

            entity.ToTable("pro_final");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Aql)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("aql");
            entity.Property(e => e.Completed).HasColumnName("completed");
            entity.Property(e => e.DoAm).HasColumnName("do_am");
            entity.Property(e => e.DoKimMd)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("do_kim_md");
            entity.Property(e => e.KhxhId).HasColumnName("khxh_id");
            entity.Property(e => e.MaHang)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ma_hang");
            entity.Property(e => e.MaxLoiChoPhep).HasColumnName("max_loi_cho_phep");
            entity.Property(e => e.NgayGioKiem)
                .HasColumnType("datetime")
                .HasColumnName("ngay_gio_kiem");
            entity.Property(e => e.NgayKiemFinal)
                .HasColumnType("datetime")
                .HasColumnName("ngay_kiem_final");
            entity.Property(e => e.NguoiKiem)
                .HasMaxLength(50)
                .HasColumnName("nguoi_kiem");
            entity.Property(e => e.Pass).HasColumnName("pass");
            entity.Property(e => e.PoNo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("po_no");
            entity.Property(e => e.SoLuong).HasColumnName("so_luong");
            entity.Property(e => e.SoLuongKiemAql).HasColumnName("so_luong_kiem_aql");
            entity.Property(e => e.SoLuongPoKiem).HasColumnName("so_luong_po_kiem");
            entity.Property(e => e.SoThuTuThung).HasColumnName("so_thu_tu_thung");
            entity.Property(e => e.TenChuyen)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ten_chuyen");
            entity.Property(e => e.TongSoLoi).HasColumnName("tong_so_loi");
        });

        modelBuilder.Entity<ProFinalChiTietLoi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_FINAL_CHI_TIET_LOI");

            entity.ToTable("pro_final_chi_tiet_loi");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Dx).HasColumnName("dx");
            entity.Property(e => e.Dy).HasColumnName("dy");
            entity.Property(e => e.IsFront).HasColumnName("is_front");
            entity.Property(e => e.IsInside).HasColumnName("is_inside");
            entity.Property(e => e.MaLoi)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ma_loi");
            entity.Property(e => e.NguoiKiem)
                .HasMaxLength(50)
                .HasColumnName("nguoi_kiem");
            entity.Property(e => e.ProFinalId).HasColumnName("pro_final_id");
            entity.Property(e => e.ProLoiId).HasColumnName("pro_loi_id");
            entity.Property(e => e.ThoiGian)
                .HasColumnType("datetime")
                .HasColumnName("thoi_gian");
            entity.Property(e => e.Warning).HasColumnName("warning");

            entity.HasOne(d => d.ProFinal).WithMany(p => p.ProFinalChiTietLois)
                .HasForeignKey(d => d.ProFinalId)
                .HasConstraintName("fk_pro_final_chi_tiet_loi_pro_final_id");

            entity.HasOne(d => d.ProLoi).WithMany(p => p.ProFinalChiTietLois)
                .HasForeignKey(d => d.ProLoiId)
                .HasConstraintName("fk_pro_final_chi_tiet_loi_pro_loi_id");
        });

        modelBuilder.Entity<ProGiaMaHang>(entity =>
        {
            entity.ToTable("pro_gia_ma_hang");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Gia).HasColumnName("gia");
            entity.Property(e => e.MaChungLoaiChiTiet)
                .HasMaxLength(50)
                .HasColumnName("ma_chung_loai_chi_tiet");
            entity.Property(e => e.MaHang)
                .HasMaxLength(250)
                .HasColumnName("ma_hang");
            entity.Property(e => e.Nam).HasColumnName("nam");
            entity.Property(e => e.NgayCapNhat)
                .HasColumnType("datetime")
                .HasColumnName("ngay_cap_nhat");
            entity.Property(e => e.NgayTao)
                .HasColumnType("datetime")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.NguoiCapNhat)
                .HasMaxLength(250)
                .HasColumnName("nguoi_cap_nhat");
            entity.Property(e => e.NguoiTao)
                .HasMaxLength(250)
                .HasColumnName("nguoi_tao");
            entity.Property(e => e.Thang).HasColumnName("thang");
        });

        modelBuilder.Entity<ProGioLamViec>(entity =>
        {
            entity.ToTable("pro_gio_lam_viec");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CaptionTv)
                .HasMaxLength(255)
                .HasColumnName("caption_tv");
            entity.Property(e => e.Chuyen).HasColumnName("chuyen");
            entity.Property(e => e.GioBatDau)
                .HasColumnType("datetime")
                .HasColumnName("gio_bat_dau");
            entity.Property(e => e.GioKetThuc)
                .HasColumnType("datetime")
                .HasColumnName("gio_ket_thuc");
            entity.Property(e => e.GioLam)
                .HasMaxLength(255)
                .HasColumnName("gio_lam");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.SoGiayLamViec).HasColumnName("so_giay_lam_viec");
            entity.Property(e => e.ThoiGian).HasColumnName("thoi_gian");
            entity.Property(e => e.ThoiGianBatDau)
                .HasMaxLength(255)
                .HasColumnName("thoi_gian_bat_dau");
            entity.Property(e => e.ThoiGianKetthuc)
                .HasMaxLength(255)
                .HasColumnName("thoi_gian_ketthuc");
            entity.Property(e => e.ThuBay)
                .HasDefaultValue(false)
                .HasColumnName("thu_bay");
        });

        modelBuilder.Entity<ProHeso>(entity =>
        {
            entity.ToTable("pro_heso");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Heso).HasColumnName("heso");
        });

        modelBuilder.Entity<ProIssue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_ISSUE");

            entity.ToTable("pro_issue");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CheckPointId).HasColumnName("check_point_id");
            entity.Property(e => e.CheckPointName)
                .HasMaxLength(255)
                .HasColumnName("check_point_name");
            entity.Property(e => e.CheckPointType)
                .HasMaxLength(255)
                .HasColumnName("check_point_type");
            entity.Property(e => e.MaHang)
                .HasMaxLength(255)
                .HasColumnName("ma_hang");
            entity.Property(e => e.MaLoi)
                .HasMaxLength(255)
                .HasColumnName("ma_loi");
            entity.Property(e => e.MaMay)
                .HasMaxLength(255)
                .HasColumnName("ma_may");
            entity.Property(e => e.MoTaLoi)
                .HasMaxLength(255)
                .HasColumnName("mo_ta_loi");
            entity.Property(e => e.NgayGioBatDau)
                .HasColumnType("datetime")
                .HasColumnName("ngay_gio_bat_dau");
            entity.Property(e => e.NgayGioKetThuc)
                .HasColumnType("datetime")
                .HasColumnName("ngay_gio_ket_thuc");
            entity.Property(e => e.NguoiTao)
                .HasMaxLength(255)
                .HasColumnName("nguoi_tao");
            entity.Property(e => e.Pono)
                .HasMaxLength(255)
                .HasColumnName("pono");
            entity.Property(e => e.ProChuyenId).HasColumnName("pro_chuyen_id");
            entity.Property(e => e.ProSanPhamId).HasColumnName("pro_san_pham_id");
            entity.Property(e => e.SoTram)
                .HasMaxLength(255)
                .HasColumnName("so_tram");
            entity.Property(e => e.TenChuyen)
                .HasMaxLength(255)
                .HasColumnName("ten_chuyen");
        });

        modelBuilder.Entity<ProIssueCumLoi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_ISSUE_CUM_LOI");

            entity.ToTable("pro_issue_cum_loi");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.KyThuat).HasColumnName("ky_thuat");
            entity.Property(e => e.Mau)
                .HasMaxLength(255)
                .HasColumnName("mau");
            entity.Property(e => e.Qa).HasColumnName("qa");
            entity.Property(e => e.Ten)
                .HasMaxLength(255)
                .HasColumnName("ten");
            entity.Property(e => e.ToTruong).HasColumnName("to_truong");
        });

        modelBuilder.Entity<ProIssueLoi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_ISSUE_LOI");

            entity.ToTable("pro_issue_loi");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CusCode)
                .HasMaxLength(255)
                .HasColumnName("cus_code");
            entity.Property(e => e.GhiChu)
                .HasMaxLength(255)
                .HasColumnName("ghi_chu");
            entity.Property(e => e.Label)
                .HasMaxLength(255)
                .HasColumnName("label");
            entity.Property(e => e.MaLoi)
                .HasMaxLength(255)
                .HasColumnName("ma_loi");
            entity.Property(e => e.MauSac)
                .HasMaxLength(255)
                .HasColumnName("mau_sac");
            entity.Property(e => e.ProIssueCumLoiId).HasColumnName("pro_issue_cum_loi_id");
            entity.Property(e => e.Stt).HasColumnName("stt");
            entity.Property(e => e.TenLoi)
                .HasMaxLength(255)
                .HasColumnName("ten_loi");
            entity.Property(e => e.TenTiengAnh)
                .HasMaxLength(255)
                .HasColumnName("ten_tieng_anh");

            entity.HasOne(d => d.ProIssueCumLoi).WithMany(p => p.ProIssueLois)
                .HasForeignKey(d => d.ProIssueCumLoiId)
                .HasConstraintName("fk_pro_issue_loi_pro_issue_cum_loi_id");
        });

        modelBuilder.Entity<ProKeHoachSanXuat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_KE_HOACH_SAN_XUAT");

            entity.ToTable("pro_ke_hoach_san_xuat", tb => tb.HasTrigger("UPDATE_COMPLETED"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActiveTime)
                .HasColumnType("datetime")
                .HasColumnName("active_time");
            entity.Property(e => e.BoSungSlmayRa)
                .HasDefaultValue(0)
                .HasColumnName("BoSungSLMayRa");
            entity.Property(e => e.BoSungSlnhapKho)
                .HasDefaultValue(0)
                .HasColumnName("BoSungSLNhapKho");
            entity.Property(e => e.CompleteTime)
                .HasColumnType("datetime")
                .HasColumnName("complete_time");
            entity.Property(e => e.GhiChu)
                .HasMaxLength(255)
                .HasColumnName("ghi_chu");
            entity.Property(e => e.IsActived).HasColumnName("isActived");
            entity.Property(e => e.IsAnCongTru).HasColumnName("isAnCongTru");
            entity.Property(e => e.IsCompleted).HasColumnName("isCompleted");
            entity.Property(e => e.LotNo).HasColumnName("lot_no");
            entity.Property(e => e.MaChungLoaiChiTiet)
                .HasMaxLength(50)
                .HasColumnName("ma_chung_loai_chi_tiet");
            entity.Property(e => e.NgaySanXuat)
                .HasColumnType("datetime")
                .HasColumnName("ngay_san_xuat");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.ProChuyenId).HasColumnName("pro_chuyen_id");
            entity.Property(e => e.ProSanPhamId).HasColumnName("pro_san_pham_id");
            entity.Property(e => e.Sam).HasColumnName("sam");
            entity.Property(e => e.SoBamAnLuong1).HasColumnName("so_bam_an_luong");
            entity.Property(e => e.SoBamThucTe).HasColumnName("so_bam_thuc_te");
            entity.Property(e => e.SoLuongYeuCau).HasColumnName("so_luong_yeu_cau");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TinhTrang).HasColumnName("tinh_trang");
            entity.Property(e => e.TongMayRa).HasColumnName("tong_may_ra");

            entity.HasOne(d => d.ProChuyen).WithMany(p => p.ProKeHoachSanXuats)
                .HasForeignKey(d => d.ProChuyenId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_pro_ke_hoach_san_xuat_pro_chuyen_id");

            entity.HasOne(d => d.ProSanPham).WithMany(p => p.ProKeHoachSanXuats)
                .HasForeignKey(d => d.ProSanPhamId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_pro_ke_hoach_san_xuat_pro_san_pham_id");
        });

        modelBuilder.Entity<ProKeHoachSanXuatChiTietMau>(entity =>
        {
            entity.ToTable("pro_ke_hoach_san_xuat_chi_tiet_mau");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GhiChu)
                .HasMaxLength(255)
                .HasColumnName("ghi_chu");
            entity.Property(e => e.IsActived).HasColumnName("isActived");
            entity.Property(e => e.LotNo).HasColumnName("lot_no");
            entity.Property(e => e.MauSanPham)
                .HasMaxLength(500)
                .HasColumnName("mau_san_pham");
            entity.Property(e => e.NgaySanXuat)
                .HasColumnType("datetime")
                .HasColumnName("ngay_san_xuat");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.ProChuyenId).HasColumnName("pro_chuyen_id");
            entity.Property(e => e.ProSanPhamId).HasColumnName("pro_san_pham_id");
            entity.Property(e => e.Sam).HasColumnName("sam");
            entity.Property(e => e.SoLuongYeuCau).HasColumnName("so_luong_yeu_cau");
            entity.Property(e => e.TinhTrang).HasColumnName("tinh_trang");
        });

        modelBuilder.Entity<ProKhachHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_KHACH_HANG");

            entity.ToTable("pro_khach_hang");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DiaChi)
                .HasMaxLength(255)
                .HasColumnName("dia_chi");
            entity.Property(e => e.Nhom)
                .HasMaxLength(255)
                .HasColumnName("nhom");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.Ten)
                .HasMaxLength(255)
                .HasColumnName("ten");
        });

        modelBuilder.Entity<ProKiemKiemVuot>(entity =>
        {
            entity.ToTable("pro_kiem_kiem_vuot");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChuyenId).HasColumnName("chuyen_id");
            entity.Property(e => e.CumPo)
                .HasMaxLength(250)
                .HasColumnName("cum_po");
            entity.Property(e => e.Dhid).HasColumnName("dhid");
            entity.Property(e => e.MaHang)
                .HasMaxLength(250)
                .HasColumnName("ma_hang");
            entity.Property(e => e.ProSanPhamId).HasColumnName("pro_san_pham_id");
            entity.Property(e => e.SoLuongCat).HasColumnName("so_luong_cat");
            entity.Property(e => e.SoLuongDonHang).HasColumnName("so_luong_don_hang");
            entity.Property(e => e.SoLuongMayRa).HasColumnName("so_luong_may_ra");
            entity.Property(e => e.SoLuongNhapKho).HasColumnName("so_luong_nhap_kho");
            entity.Property(e => e.SoLuongVaoChuyen).HasColumnName("so_luong_vao_chuyen");
        });

        modelBuilder.Entity<ProLaoDongHeSo1>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("ProLaoDongHeSo");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_ProLaoDongHeSo");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
        });

        modelBuilder.Entity<ProLaoDongLichSuChuyen>(entity =>
        {
            entity.ToTable("pro_lao_dong_lich_su_chuyen");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DenChuyen)
                .HasMaxLength(250)
                .HasColumnName("den_chuyen");
            entity.Property(e => e.NgayChuyen)
                .HasColumnType("datetime")
                .HasColumnName("ngay_chuyen");
            entity.Property(e => e.NguoiChuyen)
                .HasMaxLength(250)
                .HasColumnName("nguoi_chuyen");
            entity.Property(e => e.SoThe)
                .HasMaxLength(50)
                .HasColumnName("so_the");
            entity.Property(e => e.TuChuyen)
                .HasMaxLength(250)
                .HasColumnName("tu_chuyen");
        });

        modelBuilder.Entity<ProLaodongChamcong>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("pro_laodong_chamcong");

            entity.Property(e => e.Ipadress)
                .HasMaxLength(500)
                .HasColumnName("IPAdress");
            entity.Property(e => e.Ngay).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.UserNo).HasMaxLength(100);
        });

        modelBuilder.Entity<ProLaodongHeso>(entity =>
        {
            entity.ToTable("pro_laodong_heso");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Heso).HasColumnName("heso");
            entity.Property(e => e.Hoten)
                .HasMaxLength(500)
                .HasColumnName("hoten");
            entity.Property(e => e.IsUnlock)
                .HasDefaultValue(false)
                .HasColumnName("is_unlock");
            entity.Property(e => e.IsXacNhan)
                .HasDefaultValue(false)
                .HasColumnName("is_xac_nhan");
            entity.Property(e => e.Laodong).HasColumnName("laodong");
            entity.Property(e => e.MaHang)
                .HasMaxLength(250)
                .HasColumnName("ma_hang");
            entity.Property(e => e.NgaySanXuat).HasColumnName("ngay_san_xuat");
            entity.Property(e => e.ProChuyenId).HasColumnName("pro_chuyen_id");
            entity.Property(e => e.Sothe)
                .HasMaxLength(500)
                .HasColumnName("sothe");
            entity.Property(e => e.Urlhinh)
                .HasMaxLength(500)
                .HasColumnName("urlhinh");
        });

        modelBuilder.Entity<ProLoaiChuyen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_LOAI_CHUYEN");

            entity.ToTable("pro_loai_chuyen");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.Ten)
                .HasMaxLength(255)
                .HasColumnName("ten");
        });

        modelBuilder.Entity<ProLogGapXep>(entity =>
        {
            entity.ToTable("Pro_Log_GapXep");

            entity.Property(e => e.Caption).HasMaxLength(50);
            entity.Property(e => e.IdNscl).HasColumnName("IdNSCL");
            entity.Property(e => e.TenChuyen).HasMaxLength(150);
            entity.Property(e => e.ThoiDiem).HasColumnType("datetime");
        });

        modelBuilder.Entity<ProLoi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_LOI");

            entity.ToTable("pro_loi");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Checked).HasColumnName("checked");
            entity.Property(e => e.CusCode)
                .HasMaxLength(255)
                .HasColumnName("cus_code");
            entity.Property(e => e.GhiChu)
                .HasMaxLength(255)
                .HasColumnName("ghi_chu");
            entity.Property(e => e.Label)
                .HasMaxLength(255)
                .HasColumnName("label");
            entity.Property(e => e.MaLoi)
                .HasMaxLength(255)
                .HasColumnName("ma_loi");
            entity.Property(e => e.MauSac)
                .HasMaxLength(255)
                .HasColumnName("mau_sac");
            entity.Property(e => e.ProCumLoiId).HasColumnName("pro_cum_loi_id");
            entity.Property(e => e.Qa).HasColumnName("qa");
            entity.Property(e => e.Qc).HasColumnName("qc");
            entity.Property(e => e.Stt).HasColumnName("stt");
            entity.Property(e => e.TenLoi)
                .HasMaxLength(255)
                .HasColumnName("ten_loi");
            entity.Property(e => e.TenTiengAnh)
                .HasMaxLength(255)
                .HasColumnName("ten_tieng_anh");

            entity.HasOne(d => d.ProCumLoi).WithMany(p => p.ProLois)
                .HasForeignKey(d => d.ProCumLoiId)
                .HasConstraintName("fk_pro_loi_pro_cum_loi_id");
        });

        modelBuilder.Entity<ProMaLoiRefinalFinal>(entity =>
        {
            entity.ToTable("pro_ma_loi_refinal_final");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasColumnName("code");
            entity.Property(e => e.MoTaEn).HasColumnName("mo_ta_en");
            entity.Property(e => e.MoTaVn).HasColumnName("mo_ta_vn");
        });

        modelBuilder.Entity<ProMucTieuNgayCapNhatTay>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Pro_MucTieuNgay_CapNhatTay");

            entity.Property(e => e.Chuyen).HasMaxLength(50);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<ProNhaMay>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_NHA_MAY");

            entity.ToTable("pro_nha_may");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.ProCongTyId).HasColumnName("pro_cong_ty_id");
            entity.Property(e => e.Stt).HasColumnName("stt");
            entity.Property(e => e.Ten)
                .HasMaxLength(255)
                .HasColumnName("ten");

            entity.HasOne(d => d.ProCongTy).WithMany(p => p.ProNhaMays)
                .HasForeignKey(d => d.ProCongTyId)
                .HasConstraintName("fk_pro_nha_may_pro_cong_ty_id");
        });

        modelBuilder.Entity<ProNhomCongDoan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_NHOM_CONG_DOAN");

            entity.ToTable("pro_nhom_cong_doan");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CheckNangSuat).HasColumnName("check_nang_suat");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.Ten)
                .HasMaxLength(255)
                .HasColumnName("ten");
        });

        modelBuilder.Entity<ProNscl>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_NSCL");

            entity.ToTable("pro_nscl", tb => tb.HasTrigger("insert_COMPLETED"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.BtpCap)
                .HasDefaultValue(0)
                .HasColumnName("btp_cap");
            entity.Property(e => e.Fix10H).HasColumnName("fix_10_h");
            entity.Property(e => e.Fix11H).HasColumnName("fix_11_h");
            entity.Property(e => e.Fix12H).HasColumnName("fix_12_h");
            entity.Property(e => e.Fix13H).HasColumnName("fix_13_h");
            entity.Property(e => e.Fix14H).HasColumnName("fix_14_h");
            entity.Property(e => e.Fix1H).HasColumnName("fix_1_h");
            entity.Property(e => e.Fix2H).HasColumnName("fix_2_h");
            entity.Property(e => e.Fix3H).HasColumnName("fix_3_h");
            entity.Property(e => e.Fix4H).HasColumnName("fix_4_h");
            entity.Property(e => e.Fix5H).HasColumnName("fix_5_h");
            entity.Property(e => e.Fix6H).HasColumnName("fix_6_h");
            entity.Property(e => e.Fix7H).HasColumnName("fix_7_h");
            entity.Property(e => e.Fix8H).HasColumnName("fix_8_h");
            entity.Property(e => e.Fix9H).HasColumnName("fix_9_h");
            entity.Property(e => e.LoiNgay)
                .HasDefaultValue(0)
                .HasColumnName("loi_ngay");
            entity.Property(e => e.Man10H).HasColumnName("man_10_h");
            entity.Property(e => e.Man11H).HasColumnName("man_11_h");
            entity.Property(e => e.Man12H).HasColumnName("man_12_h");
            entity.Property(e => e.Man13H).HasColumnName("man_13_h");
            entity.Property(e => e.Man14H).HasColumnName("man_14_h");
            entity.Property(e => e.Man1H).HasColumnName("man_1_h");
            entity.Property(e => e.Man2H).HasColumnName("man_2_h");
            entity.Property(e => e.Man3H).HasColumnName("man_3_h");
            entity.Property(e => e.Man4H).HasColumnName("man_4_h");
            entity.Property(e => e.Man5H).HasColumnName("man_5_h");
            entity.Property(e => e.Man6H).HasColumnName("man_6_h");
            entity.Property(e => e.Man7H).HasColumnName("man_7_h");
            entity.Property(e => e.Man8H).HasColumnName("man_8_h");
            entity.Property(e => e.Man9H).HasColumnName("man_9_h");
            entity.Property(e => e.ManOnly7Hours).HasColumnName("man_only_7_hours");
            entity.Property(e => e.MucTieuNgay)
                .HasDefaultValue(0)
                .HasColumnName("muc_tieu_ngay");
            entity.Property(e => e.NgaySanXuat)
                .HasColumnType("datetime")
                .HasColumnName("ngay_san_xuat");
            entity.Property(e => e.NgayTao)
                .HasColumnType("datetime")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.ProCheckPointId).HasColumnName("pro_check_point_id");
            entity.Property(e => e.ProKeHoachSanXuatId).HasColumnName("pro_ke_hoach_san_xuat_id");
            entity.Property(e => e.Qty10H).HasColumnName("qty_10_h");
            entity.Property(e => e.Qty10H1).HasColumnName("qty_10_h1");
            entity.Property(e => e.Qty11H).HasColumnName("qty_11_h");
            entity.Property(e => e.Qty11H1).HasColumnName("qty_11_h1");
            entity.Property(e => e.Qty12H).HasColumnName("qty_12_h");
            entity.Property(e => e.Qty12H1).HasColumnName("qty_12_h1");
            entity.Property(e => e.Qty13H).HasColumnName("qty_13_h");
            entity.Property(e => e.Qty13H1).HasColumnName("qty_13_h1");
            entity.Property(e => e.Qty14H).HasColumnName("qty_14_h");
            entity.Property(e => e.Qty14H1).HasColumnName("qty_14_h1");
            entity.Property(e => e.Qty1H).HasColumnName("qty_1_h");
            entity.Property(e => e.Qty1H1).HasColumnName("qty_1_h1");
            entity.Property(e => e.Qty2H).HasColumnName("qty_2_h");
            entity.Property(e => e.Qty2H1).HasColumnName("qty_2_h1");
            entity.Property(e => e.Qty3H).HasColumnName("qty_3_h");
            entity.Property(e => e.Qty3H1).HasColumnName("qty_3_h1");
            entity.Property(e => e.Qty4H).HasColumnName("qty_4_h");
            entity.Property(e => e.Qty4H1).HasColumnName("qty_4_h1");
            entity.Property(e => e.Qty5H).HasColumnName("qty_5_h");
            entity.Property(e => e.Qty5H1).HasColumnName("qty_5_h1");
            entity.Property(e => e.Qty6H).HasColumnName("qty_6_h");
            entity.Property(e => e.Qty6H1).HasColumnName("qty_6_h1");
            entity.Property(e => e.Qty7H).HasColumnName("qty_7_h");
            entity.Property(e => e.Qty7H1).HasColumnName("qty_7_h1");
            entity.Property(e => e.Qty8H).HasColumnName("qty_8_h");
            entity.Property(e => e.Qty8H1).HasColumnName("qty_8_h1");
            entity.Property(e => e.Qty9H).HasColumnName("qty_9_h");
            entity.Property(e => e.Qty9H1).HasColumnName("qty_9_h1");
            entity.Property(e => e.Reject10H).HasColumnName("reject_10_h");
            entity.Property(e => e.Reject11H).HasColumnName("reject_11_h");
            entity.Property(e => e.Reject12H).HasColumnName("reject_12_h");
            entity.Property(e => e.Reject13H).HasColumnName("reject_13_h");
            entity.Property(e => e.Reject14H).HasColumnName("reject_14_h");
            entity.Property(e => e.Reject1H).HasColumnName("reject_1_h");
            entity.Property(e => e.Reject2H).HasColumnName("reject_2_h");
            entity.Property(e => e.Reject3H).HasColumnName("reject_3_h");
            entity.Property(e => e.Reject4H).HasColumnName("reject_4_h");
            entity.Property(e => e.Reject5H).HasColumnName("reject_5_h");
            entity.Property(e => e.Reject6H).HasColumnName("reject_6_h");
            entity.Property(e => e.Reject7H).HasColumnName("reject_7_h");
            entity.Property(e => e.Reject8H).HasColumnName("reject_8_h");
            entity.Property(e => e.Reject9H).HasColumnName("reject_9_h");
            entity.Property(e => e.Stt).HasColumnName("stt");
            entity.Property(e => e.SuaNgay)
                .HasDefaultValue(0)
                .HasColumnName("sua_ngay");
            entity.Property(e => e.TaiKhoan)
                .HasMaxLength(255)
                .HasColumnName("tai_khoan");
            entity.Property(e => e.ThucHienNgay).HasColumnName("thuc_hien_ngay");

            entity.HasOne(d => d.ProCheckPoint).WithMany(p => p.ProNscls)
                .HasForeignKey(d => d.ProCheckPointId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_pro_nscl_pro_check_point_id");

            entity.HasOne(d => d.ProKeHoachSanXuat).WithMany(p => p.ProNscls)
                .HasForeignKey(d => d.ProKeHoachSanXuatId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_pro_nscl_pro_ke_hoach_san_xuat_id");
        });

        modelBuilder.Entity<ProNsclBosungBiMatDuLieu>(entity =>
        {
            entity.ToTable("pro_nscl_bosung_bi_mat_du_lieu");

            entity.Property(e => e.CumPo)
                .HasMaxLength(250)
                .HasColumnName("CumPO");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.SlboSung).HasColumnName("SLBoSung");
            entity.Property(e => e.Sttchuyen).HasColumnName("STTChuyen");
        });

        modelBuilder.Entity<ProNsclChiTietLoi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_NSCL_CHI_TIET_LOI");

            entity.ToTable("pro_nscl_chi_tiet_loi");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Dx).HasColumnName("dx");
            entity.Property(e => e.Dy).HasColumnName("dy");
            entity.Property(e => e.GioLam)
                .HasMaxLength(255)
                .HasColumnName("gio_lam");
            entity.Property(e => e.IsFront).HasColumnName("is_front");
            entity.Property(e => e.IsInside).HasColumnName("is_inside");
            entity.Property(e => e.MaLoi)
                .HasMaxLength(255)
                .HasColumnName("ma_loi");
            entity.Property(e => e.ProLoiId).HasColumnName("pro_loi_id");
            entity.Property(e => e.PronsclId).HasColumnName("pronscl_id");
            entity.Property(e => e.ThoiGian)
                .HasColumnType("datetime")
                .HasColumnName("thoi_gian");
            entity.Property(e => e.Warning).HasColumnName("warning");

            entity.HasOne(d => d.ProLoi).WithMany(p => p.ProNsclChiTietLois)
                .HasForeignKey(d => d.ProLoiId)
                .HasConstraintName("fk_pro_nscl_chi_tiet_loi_pro_loi_id");

            entity.HasOne(d => d.Pronscl).WithMany(p => p.ProNsclChiTietLois)
                .HasForeignKey(d => d.PronsclId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_pro_nscl_chi_tiet_loi_pronscl_id");
        });

        modelBuilder.Entity<ProNsclLuyke>(entity =>
        {
            entity.HasKey(e => new { e.TenChuyen, e.MaHang, e.CumPo });

            entity.ToTable("pro_nscl_luyke");

            entity.Property(e => e.TenChuyen).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(200);
            entity.Property(e => e.CumPo)
                .HasMaxLength(50)
                .HasColumnName("CumPO");
        });

        modelBuilder.Entity<ProRefinal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_REFINAL");

            entity.ToTable("pro_refinal");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CheckPointId).HasColumnName("check_point_id");
            entity.Property(e => e.DoAm).HasColumnName("do_am");
            entity.Property(e => e.HangDatHienTai).HasColumnName("hang_dat_hien_tai");
            entity.Property(e => e.NgayGioKiem)
                .HasColumnType("datetime")
                .HasColumnName("ngay_gio_kiem");
            entity.Property(e => e.ProKhsxId).HasColumnName("pro_khsx_id");
            entity.Property(e => e.ProNsclId).HasColumnName("pro_nscl_id");
            entity.Property(e => e.SoLoi).HasColumnName("so_loi");
            entity.Property(e => e.SoLuongKiem).HasColumnName("so_luong_kiem");
        });

        modelBuilder.Entity<ProRefinalCc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_REFINAL_CC");

            entity.ToTable("pro_refinal_cc");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Aql)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("aql");
            entity.Property(e => e.Completed).HasColumnName("completed");
            entity.Property(e => e.DoAm).HasColumnName("do_am");
            entity.Property(e => e.DoKimMd)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("do_kim_md");
            entity.Property(e => e.KhxhId).HasColumnName("khxh_id");
            entity.Property(e => e.MaHang)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ma_hang");
            entity.Property(e => e.MaxLoiChoPhep).HasColumnName("max_loi_cho_phep");
            entity.Property(e => e.NgayGioKiem)
                .HasColumnType("datetime")
                .HasColumnName("ngay_gio_kiem");
            entity.Property(e => e.NgayKiemFinal)
                .HasColumnType("datetime")
                .HasColumnName("ngay_kiem_final");
            entity.Property(e => e.NguoiKiem)
                .HasMaxLength(50)
                .HasColumnName("nguoi_kiem");
            entity.Property(e => e.PoNo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("po_no");
            entity.Property(e => e.SoLuong).HasColumnName("so_luong");
            entity.Property(e => e.SoLuongKiemAql).HasColumnName("so_luong_kiem_aql");
            entity.Property(e => e.SoThuTuThung)
                .HasMaxLength(255)
                .HasColumnName("so_thu_tu_thung");
            entity.Property(e => e.TenChuyen)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ten_chuyen");
            entity.Property(e => e.TongSoLoi).HasColumnName("tong_so_loi");
        });

        modelBuilder.Entity<ProRefinalCcChiTietLoi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_REFINAL_CC_CHI_TIET_LOI");

            entity.ToTable("pro_refinal_cc_chi_tiet_loi");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Dx).HasColumnName("dx");
            entity.Property(e => e.Dy).HasColumnName("dy");
            entity.Property(e => e.IsFront).HasColumnName("is_front");
            entity.Property(e => e.IsInside).HasColumnName("is_inside");
            entity.Property(e => e.MaLoi)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ma_loi");
            entity.Property(e => e.NguoiKiem)
                .HasMaxLength(50)
                .HasColumnName("nguoi_kiem");
            entity.Property(e => e.ProLoiId).HasColumnName("pro_loi_id");
            entity.Property(e => e.ProRefinalccId).HasColumnName("pro_refinalcc_id");
            entity.Property(e => e.ThoiGian)
                .HasColumnType("datetime")
                .HasColumnName("thoi_gian");
            entity.Property(e => e.Warning).HasColumnName("warning");

            entity.HasOne(d => d.ProLoi).WithMany(p => p.ProRefinalCcChiTietLois)
                .HasForeignKey(d => d.ProLoiId)
                .HasConstraintName("fk_pro_refinal_cc_chi_tiet_loi_pro_loi_id");

            entity.HasOne(d => d.ProRefinalcc).WithMany(p => p.ProRefinalCcChiTietLois)
                .HasForeignKey(d => d.ProRefinalccId)
                .HasConstraintName("fk_pro_refinal_cc_chi_tiet_loi_pro_refinalcc_id");
        });

        modelBuilder.Entity<ProRefinalChiTietLoi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_REFINAL_CHI_TIET_LOI");

            entity.ToTable("pro_refinal_chi_tiet_loi");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Dx).HasColumnName("dx");
            entity.Property(e => e.Dy).HasColumnName("dy");
            entity.Property(e => e.IsFront).HasColumnName("is_front");
            entity.Property(e => e.IsInside).HasColumnName("is_inside");
            entity.Property(e => e.MaLoi)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ma_loi");
            entity.Property(e => e.ProLoiId).HasColumnName("pro_loi_id");
            entity.Property(e => e.ProRefinalId).HasColumnName("pro_refinal_id");
            entity.Property(e => e.ThoiGian)
                .HasColumnType("datetime")
                .HasColumnName("thoi_gian");
            entity.Property(e => e.Warning).HasColumnName("warning");

            entity.HasOne(d => d.ProLoi).WithMany(p => p.ProRefinalChiTietLois)
                .HasForeignKey(d => d.ProLoiId)
                .HasConstraintName("fk_pro_refinal_chi_tiet_loi_pro_loi_id");

            entity.HasOne(d => d.ProRefinal).WithMany(p => p.ProRefinalChiTietLois)
                .HasForeignKey(d => d.ProRefinalId)
                .HasConstraintName("fk_pro_refinal_chi_tiet_loi_pro_refinal_id");
        });

        modelBuilder.Entity<ProSanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_SAN_PHAM");

            entity.ToTable("pro_san_pham");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Color)
                .HasMaxLength(255)
                .HasColumnName("color");
            entity.Property(e => e.HinhMatSauUrl)
                .HasMaxLength(255)
                .HasColumnName("hinh_mat_sau_url");
            entity.Property(e => e.HinhMatTruocUrl)
                .HasMaxLength(255)
                .HasColumnName("hinh_mat_truoc_url");
            entity.Property(e => e.MaDonHang)
                .HasMaxLength(255)
                .HasColumnName("ma_don_hang");
            entity.Property(e => e.MaSanPham)
                .HasMaxLength(255)
                .HasColumnName("ma_san_pham");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.Po)
                .HasMaxLength(255)
                .HasColumnName("po");
            entity.Property(e => e.ProChungLoaiSanPhamId).HasColumnName("pro_chung_loai_san_pham_id");
            entity.Property(e => e.ProKhachHangId).HasColumnName("pro_khach_hang_id");
            entity.Property(e => e.ProTenMuaId).HasColumnName("pro_ten_mua_id");
            entity.Property(e => e.SoLuongSanXuat).HasColumnName("so_luong_san_xuat");
            entity.Property(e => e.ThongSoCaption1)
                .HasMaxLength(255)
                .HasColumnName("thong_so_caption_1");
            entity.Property(e => e.ThongSoCaption10)
                .HasMaxLength(255)
                .HasColumnName("thong_so_caption_10");
            entity.Property(e => e.ThongSoCaption2)
                .HasMaxLength(255)
                .HasColumnName("thong_so_caption_2");
            entity.Property(e => e.ThongSoCaption3)
                .HasMaxLength(255)
                .HasColumnName("thong_so_caption_3");
            entity.Property(e => e.ThongSoCaption4)
                .HasMaxLength(255)
                .HasColumnName("thong_so_caption_4");
            entity.Property(e => e.ThongSoCaption5)
                .HasMaxLength(255)
                .HasColumnName("thong_so_caption_5");
            entity.Property(e => e.ThongSoCaption6)
                .HasMaxLength(255)
                .HasColumnName("thong_so_caption_6");
            entity.Property(e => e.ThongSoCaption7)
                .HasMaxLength(255)
                .HasColumnName("thong_so_caption_7");
            entity.Property(e => e.ThongSoCaption8)
                .HasMaxLength(255)
                .HasColumnName("thong_so_caption_8");
            entity.Property(e => e.ThongSoCaption9)
                .HasMaxLength(255)
                .HasColumnName("thong_so_caption_9");
            entity.Property(e => e.ThongSoCheck1).HasColumnName("thong_so_check_1");
            entity.Property(e => e.ThongSoCheck10).HasColumnName("thong_so_check_10");
            entity.Property(e => e.ThongSoCheck2).HasColumnName("thong_so_check_2");
            entity.Property(e => e.ThongSoCheck3).HasColumnName("thong_so_check_3");
            entity.Property(e => e.ThongSoCheck4).HasColumnName("thong_so_check_4");
            entity.Property(e => e.ThongSoCheck5).HasColumnName("thong_so_check_5");
            entity.Property(e => e.ThongSoCheck6).HasColumnName("thong_so_check_6");
            entity.Property(e => e.ThongSoCheck7).HasColumnName("thong_so_check_7");
            entity.Property(e => e.ThongSoCheck8).HasColumnName("thong_so_check_8");
            entity.Property(e => e.ThongSoCheck9).HasColumnName("thong_so_check_9");
            entity.Property(e => e.ThongSoValue1)
                .HasMaxLength(255)
                .HasColumnName("thong_so_value_1");
            entity.Property(e => e.ThongSoValue10)
                .HasMaxLength(255)
                .HasColumnName("thong_so_value_10");
            entity.Property(e => e.ThongSoValue2)
                .HasMaxLength(255)
                .HasColumnName("thong_so_value_2");
            entity.Property(e => e.ThongSoValue3)
                .HasMaxLength(255)
                .HasColumnName("thong_so_value_3");
            entity.Property(e => e.ThongSoValue4)
                .HasMaxLength(255)
                .HasColumnName("thong_so_value_4");
            entity.Property(e => e.ThongSoValue5)
                .HasMaxLength(255)
                .HasColumnName("thong_so_value_5");
            entity.Property(e => e.ThongSoValue6)
                .HasMaxLength(255)
                .HasColumnName("thong_so_value_6");
            entity.Property(e => e.ThongSoValue7)
                .HasMaxLength(255)
                .HasColumnName("thong_so_value_7");
            entity.Property(e => e.ThongSoValue8)
                .HasMaxLength(255)
                .HasColumnName("thong_so_value_8");
            entity.Property(e => e.ThongSoValue9)
                .HasMaxLength(255)
                .HasColumnName("thong_so_value_9");

            entity.HasOne(d => d.ProChungLoaiSanPham).WithMany(p => p.ProSanPhams)
                .HasForeignKey(d => d.ProChungLoaiSanPhamId)
                .HasConstraintName("fk_pro_san_pham_pro_chung_loai_san_pham_id");

            entity.HasOne(d => d.ProKhachHang).WithMany(p => p.ProSanPhams)
                .HasForeignKey(d => d.ProKhachHangId)
                .HasConstraintName("fk_pro_san_pham_pro_khach_hang_id");

            entity.HasOne(d => d.ProTenMua).WithMany(p => p.ProSanPhams)
                .HasForeignKey(d => d.ProTenMuaId)
                .HasConstraintName("fk_pro_san_pham_pro_ten_mua_id");
        });

        modelBuilder.Entity<ProSoBamAnLuong>(entity =>
        {
            entity.ToTable("pro_so_bam_an_luong");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CumPo)
                .HasMaxLength(250)
                .HasColumnName("cum_po");
            entity.Property(e => e.GhiChu).HasColumnName("ghi_chu");
            entity.Property(e => e.IdChuyen).HasColumnName("id_chuyen");
            entity.Property(e => e.IdKeHoachSanXuat).HasColumnName("id_ke_hoach_san_xuat");
            entity.Property(e => e.MaHang)
                .HasMaxLength(250)
                .HasColumnName("ma_hang");
            entity.Property(e => e.NgayBatDau).HasColumnName("ngay_bat_dau");
            entity.Property(e => e.SoBamAnLuong).HasColumnName("so_bam_an_luong");
            entity.Property(e => e.SoBamThucTe).HasColumnName("so_bam_thuc_te");
            entity.Property(e => e.SoLuongVuot).HasColumnName("so_luong_vuot");
            entity.Property(e => e.TenChuyen)
                .HasMaxLength(250)
                .HasColumnName("ten_chuyen");
            entity.Property(e => e.Thang).HasColumnName("thang");
        });

        modelBuilder.Entity<ProTaiKhoanCheckPoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_TAI_KHOAN_CHECK_POINT");

            entity.ToTable("pro_tai_khoan_check_point");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Checked).HasColumnName("checked");
            entity.Property(e => e.ProCheckPointId).HasColumnName("pro_check_point_id");
            entity.Property(e => e.TaiKhoan)
                .HasMaxLength(255)
                .HasColumnName("tai_khoan");

            entity.HasOne(d => d.ProCheckPoint).WithMany(p => p.ProTaiKhoanCheckPoints)
                .HasForeignKey(d => d.ProCheckPointId)
                .HasConstraintName("fk_pro_tai_khoan_check_point_pro_check_point_id");
        });

        modelBuilder.Entity<ProTenMua>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PRO_TEN_MUA");

            entity.ToTable("pro_ten_mua");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.OidMapping).HasColumnName("oid_mapping");
            entity.Property(e => e.TenMua)
                .HasMaxLength(255)
                .HasColumnName("ten_mua");
        });

        modelBuilder.Entity<QuyCachDo>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("quy_cach_do");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_quy_cach_do");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.GhiChu)
                .HasMaxLength(100)
                .HasColumnName("ghi_chu");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.QuyCach)
                .HasMaxLength(100)
                .HasColumnName("quy_cach");
        });

        modelBuilder.Entity<QuyCachNpl>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_QUY_CACH_NPL");

            entity.ToTable("quy_cach_npl");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.MaNpl)
                .HasMaxLength(255)
                .HasColumnName("ma_npl");
            entity.Property(e => e.NgayTao)
                .HasMaxLength(255)
                .HasColumnName("ngay_tao");
            entity.Property(e => e.NguoiTao)
                .HasMaxLength(255)
                .HasColumnName("nguoi_tao");
            entity.Property(e => e.TenNpl)
                .HasMaxLength(255)
                .HasColumnName("ten_npl");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<QuyCachThietBi>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("quy_cach_thiet_bi");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.MaQuyCach)
                .HasMaxLength(100)
                .HasColumnName("ma_quy_cach");
            entity.Property(e => e.TenQuyCach)
                .HasMaxLength(100)
                .HasColumnName("ten_quy_cach");
        });

        modelBuilder.Entity<ReportDataV2>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("ReportDataV2");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_ReportDataV2");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.ObjectTypeName).HasMaxLength(512);
            entity.Property(e => e.ParametersObjectTypeName).HasMaxLength(512);
            entity.Property(e => e.PredefinedReportType).HasMaxLength(512);
        });

        modelBuilder.Entity<Resource>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("Resource");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_Resource");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Caption).HasMaxLength(100);
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
        });

        modelBuilder.Entity<ResourceResourcesEventEvent>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("ResourceResources_EventEvents");

            entity.HasIndex(e => new { e.Events, e.Resources }, "iEventsResources_ResourceResources_EventEvents").IsUnique();

            entity.HasIndex(e => e.Events, "iEvents_ResourceResources_EventEvents");

            entity.HasIndex(e => e.Resources, "iResources_ResourceResources_EventEvents");

            entity.Property(e => e.Oid)
                .ValueGeneratedNever()
                .HasColumnName("OID");

            entity.HasOne(d => d.EventsNavigation).WithMany(p => p.ResourceResourcesEventEvents)
                .HasForeignKey(d => d.Events)
                .HasConstraintName("FK_ResourceResources_EventEvents_Events");

            entity.HasOne(d => d.ResourcesNavigation).WithMany(p => p.ResourceResourcesEventEvents)
                .HasForeignKey(d => d.Resources)
                .HasConstraintName("FK_ResourceResources_EventEvents_Resources");
        });

        modelBuilder.Entity<Sequence>(entity =>
        {
            entity.HasKey(e => e.TypeName);

            entity.ToTable("Sequence");

            entity.Property(e => e.TypeName).HasMaxLength(100);
        });

        modelBuilder.Entity<SoLuongHangKiem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SO_LUONG_HANG_KIEM");

            entity.ToTable("so_luong_hang_kiem");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.SoLuong).HasColumnName("so_luong");
        });

        modelBuilder.Entity<SysFile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SYS_FILE");

            entity.ToTable("sys_file");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.FileExtension)
                .HasMaxLength(255)
                .HasColumnName("file_extension");
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .HasColumnName("file_name");
            entity.Property(e => e.FileUri)
                .HasMaxLength(255)
                .HasColumnName("file_uri");
            entity.Property(e => e.Size).HasColumnName("size");
            entity.Property(e => e.UploadedAt)
                .HasColumnType("datetime")
                .HasColumnName("uploaded_at");
        });

        modelBuilder.Entity<SysFunction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SYS_FUNCTION");

            entity.ToTable("sys_function");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Caption)
                .HasMaxLength(255)
                .HasColumnName("caption");
            entity.Property(e => e.EventName)
                .HasMaxLength(50)
                .HasColumnName("event_name");
            entity.Property(e => e.Hotkey)
                .HasMaxLength(5)
                .HasColumnName("hotkey");
            entity.Property(e => e.ImageUri)
                .HasMaxLength(255)
                .HasColumnName("image_uri");
            entity.Property(e => e.Level).HasColumnName("level");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.SysModuleId).HasColumnName("sys_module_id");
            entity.Property(e => e.SysPermissionId).HasColumnName("sys_permission_id");

            entity.HasOne(d => d.SysModule).WithMany(p => p.SysFunctions)
                .HasForeignKey(d => d.SysModuleId)
                .HasConstraintName("fk_sys_function_sys_module_id");

            entity.HasOne(d => d.SysPermission).WithMany(p => p.SysFunctions)
                .HasForeignKey(d => d.SysPermissionId)
                .HasConstraintName("fk_sys_function_sys_permission_id");
        });

        modelBuilder.Entity<SysGroupModule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SYS_GROUP_MODULE");

            entity.ToTable("sys_group_module");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Caption)
                .HasMaxLength(255)
                .HasColumnName("caption");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.PrimaryImageUri)
                .HasMaxLength(255)
                .HasColumnName("primary_image_uri");
            entity.Property(e => e.SecondaryImageUri)
                .HasMaxLength(255)
                .HasColumnName("secondary_image_uri");
        });

        modelBuilder.Entity<SysModule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SYS_MODULE");

            entity.ToTable("sys_module");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Caption)
                .HasMaxLength(255)
                .HasColumnName("caption");
            entity.Property(e => e.ImageUri)
                .HasMaxLength(255)
                .HasColumnName("image_uri");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.SysGroupModuleId).HasColumnName("sys_group_module_id");

            entity.HasOne(d => d.SysGroupModule).WithMany(p => p.SysModules)
                .HasForeignKey(d => d.SysGroupModuleId)
                .HasConstraintName("fk_sys_module_sys_group_module_id");
        });

        modelBuilder.Entity<SysPermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SYS_PERMISSION");

            entity.ToTable("sys_permission");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Caption)
                .HasMaxLength(255)
                .HasColumnName("caption");
            entity.Property(e => e.EventName)
                .HasMaxLength(50)
                .HasColumnName("event_name");
            entity.Property(e => e.Hotkey)
                .HasMaxLength(5)
                .HasColumnName("hotkey");
            entity.Property(e => e.ImageUri)
                .HasMaxLength(255)
                .HasColumnName("image_uri");
            entity.Property(e => e.Level).HasColumnName("level");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<SysRoleHasFunction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_SYS_ROLE_HAS_FUNCTION");

            entity.ToTable("sys_role_has_function");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Activated).HasColumnName("activated");
            entity.Property(e => e.AuthorityName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("authority_name");
            entity.Property(e => e.SysFunctionId).HasColumnName("sys_function_id");

            entity.HasOne(d => d.SysFunction).WithMany(p => p.SysRoleHasFunctions)
                .HasForeignKey(d => d.SysFunctionId)
                .HasConstraintName("fk_sys_role_has_function_sys_function_id");
        });

        modelBuilder.Entity<ThongSoDo>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("thong_so_do", tb => tb.HasTrigger("Trigger_GhiLog_XoaThongSo"));

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_thong_so_do");

            entity.HasIndex(e => e.DungSaiMax, "idung_sai_max_thong_so_do");

            entity.HasIndex(e => e.DungSai, "idung_sai_thong_so_do");

            entity.HasIndex(e => e.QuyCach, "iquy_cach_thong_so_do");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.DungSai).HasColumnName("dung_sai");
            entity.Property(e => e.DungSaiId).HasColumnName("dung_sai_id");
            entity.Property(e => e.DungSaiIdMax).HasColumnName("dung_sai_id_max");
            entity.Property(e => e.DungSaiMax).HasColumnName("dung_sai_max");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.QuyCach).HasColumnName("quy_cach");
            entity.Property(e => e.QuyCachId).HasColumnName("quy_cach_id");
            entity.Property(e => e.Ten)
                .HasMaxLength(100)
                .HasColumnName("ten");

            entity.HasOne(d => d.DungSaiNavigation).WithMany(p => p.ThongSoDoDungSaiNavigations)
                .HasForeignKey(d => d.DungSai)
                .HasConstraintName("FK_thong_so_do_dung_sai");

            entity.HasOne(d => d.DungSaiMaxNavigation).WithMany(p => p.ThongSoDoDungSaiMaxNavigations)
                .HasForeignKey(d => d.DungSaiMax)
                .HasConstraintName("FK_thong_so_do_dung_sai_max");

            entity.HasOne(d => d.QuyCachNavigation).WithMany(p => p.ThongSoDos)
                .HasForeignKey(d => d.QuyCach)
                .HasConstraintName("FK_thong_so_do_quy_cach");
        });

        modelBuilder.Entity<ThongSoDoSp>(entity =>
        {
            entity.ToTable("thong_so_do_sp");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Donvido).HasColumnName("donvido");
            entity.Property(e => e.DungSaiId).HasColumnName("dung_sai_id");
            entity.Property(e => e.DungSaiIdMax).HasColumnName("dung_sai_id_max");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.Property(e => e.ProSanPhamId).HasColumnName("pro_san_pham_id");
            entity.Property(e => e.QuyCachDoId).HasColumnName("quy_cach_do_id");
            entity.Property(e => e.Revised)
                .HasDefaultValue(false)
                .HasColumnName("revised");
            entity.Property(e => e.Stt).HasColumnName("stt");
            entity.Property(e => e.ThongSoDoId).HasColumnName("thong_so_do_id");
            entity.Property(e => e.ThongSoDoSpId).HasColumnName("thong_so_do_sp_id");
        });

        modelBuilder.Entity<ThongSoDoSpPo>(entity =>
        {
            entity.ToTable("thong_so_do_sp_po");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DaBanHanh).HasColumnName("da_ban_hanh");
            entity.Property(e => e.Donvido).HasColumnName("donvido");
            entity.Property(e => e.DungSaiId).HasColumnName("dung_sai_id");
            entity.Property(e => e.DungSaiIdMax).HasColumnName("dung_sai_id_max");
            entity.Property(e => e.Machungloai)
                .HasMaxLength(50)
                .HasColumnName("machungloai");
            entity.Property(e => e.NgayBanHanh)
                .HasColumnType("datetime")
                .HasColumnName("ngay_ban_hanh");
            entity.Property(e => e.NgayMoKhoa)
                .HasColumnType("datetime")
                .HasColumnName("ngay_mo_khoa");
            entity.Property(e => e.NguoiBanHanh).HasColumnName("nguoi_ban_hanh");
            entity.Property(e => e.NguoiMoKhoa).HasColumnName("nguoi_mo_khoa");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.Property(e => e.ProSanPhamPoId).HasColumnName("pro_san_pham_po_id");
            entity.Property(e => e.QuyCachDoId).HasColumnName("quy_cach_do_id");
            entity.Property(e => e.Rap).HasColumnName("rap");
            entity.Property(e => e.Revised)
                .HasDefaultValue(false)
                .HasColumnName("revised");
            entity.Property(e => e.Stt).HasColumnName("stt");
            entity.Property(e => e.ThongSoDoId).HasColumnName("thong_so_do_id");
        });

        modelBuilder.Entity<ThongSoDoSpSize>(entity =>
        {
            entity.ToTable("thong_so_do_sp_size");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CmThongSoChuan).HasColumnName("cm_thong_so_chuan");
            entity.Property(e => e.CmThongSoChuanValue).HasColumnName("cm_thong_so_chuan_value");
            entity.Property(e => e.InchThongSoChuan).HasColumnName("inch_thong_so_chuan");
            entity.Property(e => e.InchThongSoChuanValue).HasColumnName("inch_thong_so_chuan_value");
            entity.Property(e => e.Size).HasColumnName("size");
            entity.Property(e => e.ThongSoDoSpSizeMasterId)
                .HasDefaultValue(0L)
                .HasColumnName("thong_so_do_sp_size_master_id");
            entity.Property(e => e.ThongSoDospId).HasColumnName("thong_so_dosp_id");
        });

        modelBuilder.Entity<ThongSoDoSpSizeMaster>(entity =>
        {
            entity.ToTable("thong_so_do_sp_size_master");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CmThongSoChuan).HasColumnName("cm_thong_so_chuan");
            entity.Property(e => e.CmThongSoChuanValue).HasColumnName("cm_thong_so_chuan_value");
            entity.Property(e => e.InchThongSoChuan).HasColumnName("inch_thong_so_chuan");
            entity.Property(e => e.InchThongSoChuanValue).HasColumnName("inch_thong_so_chuan_value");
            entity.Property(e => e.Size).HasColumnName("size");
            entity.Property(e => e.ThongSoDospId).HasColumnName("thong_so_dosp_id");
        });

        modelBuilder.Entity<ThongSoThucThi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_THONG_SO_THUC_THI");

            entity.ToTable("thong_so_thuc_thi");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CheckPointId).HasColumnName("check_point_id");
            entity.Property(e => e.DungSaiId).HasColumnName("dung_sai_id");
            entity.Property(e => e.IsQa).HasColumnName("isQA");
            entity.Property(e => e.MauSanPham).HasMaxLength(255);
            entity.Property(e => e.Po)
                .HasMaxLength(255)
                .HasColumnName("PO");
            entity.Property(e => e.ProKeHoachSanXuatId).HasColumnName("pro_ke_hoach_san_xuat_id");
            entity.Property(e => e.SpIndex)
                .HasMaxLength(255)
                .HasColumnName("sp_index");
            entity.Property(e => e.ThongSoDospsizeId).HasColumnName("thong_so_dospsize_id");

            entity.HasOne(d => d.ProKeHoachSanXuat).WithMany(p => p.ThongSoThucThis)
                .HasForeignKey(d => d.ProKeHoachSanXuatId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_thong_so_thuc_thi_pro_ke_hoach_san_xuat_id");
        });

        modelBuilder.Entity<ThuVienLoi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_THU_VIEN_LOI");

            entity.ToTable("thu_vien_loi");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.MaLoi)
                .HasMaxLength(255)
                .HasColumnName("ma_loi");
            entity.Property(e => e.NgayTao)
                .HasColumnType("datetime")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.NguoiTao)
                .HasMaxLength(255)
                .HasColumnName("nguoi_tao");
            entity.Property(e => e.TenLoi)
                .HasMaxLength(255)
                .HasColumnName("ten_loi");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<Tracking>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TRACKING");

            entity.ToTable("tracking");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.NvButtonId).HasColumnName("nv_button_id");
            entity.Property(e => e.State1Time)
                .HasColumnType("datetime")
                .HasColumnName("state_1_time");
            entity.Property(e => e.State2Time)
                .HasColumnType("datetime")
                .HasColumnName("state_2_time");
            entity.Property(e => e.State3Time)
                .HasColumnType("datetime")
                .HasColumnName("state_3_time");
            entity.Property(e => e.State4Time)
                .HasColumnType("datetime")
                .HasColumnName("state_4_time");
            entity.Property(e => e.State5Time)
                .HasColumnType("datetime")
                .HasColumnName("state_5_time");
            entity.Property(e => e.State6Time)
                .HasColumnType("datetime")
                .HasColumnName("state_6_time");
            entity.Property(e => e.TrackingTypeId).HasColumnName("tracking_type_id");

            entity.HasOne(d => d.TrackingType).WithMany(p => p.Trackings)
                .HasForeignKey(d => d.TrackingTypeId)
                .HasConstraintName("fk_tracking_tracking_type_id");
        });

        modelBuilder.Entity<TyLeHoanThanhThangTruocCuaChuyen>(entity =>
        {
            entity.ToTable("TyLeHoanThanhThangTruocCuaChuyen");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Chuyen).HasColumnName("chuyen");
            entity.Property(e => e.Nam).HasColumnName("nam");
            entity.Property(e => e.Ngaytao)
                .HasMaxLength(150)
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoitao)
                .HasMaxLength(150)
                .HasColumnName("nguoitao");
            entity.Property(e => e.Thang).HasColumnName("thang");
            entity.Property(e => e.Tylehoanthanh).HasColumnName("tylehoanthanh");
        });

        modelBuilder.Entity<Video>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_VIDEO");

            entity.ToTable("video");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(800)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.TimePlay)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("time_play");
        });

        modelBuilder.Entity<WebNangSuatTaiKhoan>(entity =>
        {
            entity.ToTable("WEB_NangSuat_TaiKhoan");

            entity.Property(e => e.MatKhau).HasMaxLength(500);
            entity.Property(e => e.TenDangNhap).HasMaxLength(250);
        });

        modelBuilder.Entity<WebNangSuatTaiKhoanChucNang>(entity =>
        {
            entity.ToTable("WEB_NangSuat_TaiKhoan_ChucNang");

            entity.Property(e => e.ChucNang).HasMaxLength(250);
            entity.Property(e => e.TaiKhoan).HasMaxLength(250);
        });

        modelBuilder.Entity<XpoInstanceKey>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("XpoInstanceKey");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_XpoInstanceKey");

            entity.Property(e => e.Oid).HasColumnName("OID");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
        });

        modelBuilder.Entity<XpoRunningWorkflowInstanceInfo>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("XpoRunningWorkflowInstanceInfo");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_XpoRunningWorkflowInstanceInfo");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.State).HasMaxLength(100);
            entity.Property(e => e.TargetObjectHandle).HasMaxLength(255);
            entity.Property(e => e.WorkflowName).HasMaxLength(255);
            entity.Property(e => e.WorkflowUniqueId).HasMaxLength(255);
        });

        modelBuilder.Entity<XpoStartWorkflowRequest>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("XpoStartWorkflowRequest");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_XpoStartWorkflowRequest");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.TargetObjectKey).HasMaxLength(100);
            entity.Property(e => e.TargetWorkflowUniqueId).HasMaxLength(100);
        });

        modelBuilder.Entity<XpoTrackingRecord>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("XpoTrackingRecord");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_XpoTrackingRecord");

            entity.Property(e => e.Oid).HasColumnName("OID");
            entity.Property(e => e.ActivityId).HasMaxLength(100);
            entity.Property(e => e.DateTime).HasColumnType("datetime");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
        });

        modelBuilder.Entity<XpoUserActivityVersion>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("XpoUserActivityVersion");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_XpoUserActivityVersion");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.WorkflowUniqueId).HasMaxLength(100);
        });

        modelBuilder.Entity<XpoWorkflowDefinition>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("XpoWorkflowDefinition");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_XpoWorkflowDefinition");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<XpoWorkflowInstance>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("XpoWorkflowInstance");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_XpoWorkflowInstance");

            entity.Property(e => e.Oid).HasColumnName("OID");
            entity.Property(e => e.ExpirationDateTime).HasColumnType("datetime");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.Owner).HasMaxLength(100);
        });

        modelBuilder.Entity<XpoWorkflowInstanceControlCommandRequest>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("XpoWorkflowInstanceControlCommandRequest");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_XpoWorkflowInstanceControlCommandRequest");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.TargetWorkflowUniqueId).HasMaxLength(100);
        });

        modelBuilder.Entity<XpobjectType>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("XPObjectType");

            entity.HasIndex(e => e.TypeName, "iTypeName_XPObjectType").IsUnique();

            entity.Property(e => e.Oid).HasColumnName("OID");
            entity.Property(e => e.AssemblyName).HasMaxLength(254);
            entity.Property(e => e.TypeName).HasMaxLength(254);
        });

        modelBuilder.Entity<XpweakReference>(entity =>
        {
            entity.HasKey(e => e.Oid);

            entity.ToTable("XPWeakReference");

            entity.HasIndex(e => e.Gcrecord, "iGCRecord_XPWeakReference");

            entity.HasIndex(e => e.ObjectType, "iObjectType_XPWeakReference");

            entity.HasIndex(e => e.TargetType, "iTargetType_XPWeakReference");

            entity.Property(e => e.Oid).ValueGeneratedNever();
            entity.Property(e => e.Gcrecord).HasColumnName("GCRecord");
            entity.Property(e => e.TargetKey).HasMaxLength(100);

            entity.HasOne(d => d.ObjectTypeNavigation).WithMany(p => p.XpweakReferenceObjectTypeNavigations)
                .HasForeignKey(d => d.ObjectType)
                .HasConstraintName("FK_XPWeakReference_ObjectType");

            entity.HasOne(d => d.TargetTypeNavigation).WithMany(p => p.XpweakReferenceTargetTypeNavigations)
                .HasForeignKey(d => d.TargetType)
                .HasConstraintName("FK_XPWeakReference_TargetType");
        });

        modelBuilder.Entity<XuLyBoSungMayRa>(entity =>
        {
            entity.ToTable("XuLy_BoSungMayRa");

            entity.Property(e => e.CumPo)
                .HasMaxLength(250)
                .HasColumnName("CumPO");
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.Sttchuyen).HasColumnName("STTChuyen");
        });
        modelBuilder.HasSequence("sequence_generator")
            .StartsAt(1050L)
            .IncrementsBy(50);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
