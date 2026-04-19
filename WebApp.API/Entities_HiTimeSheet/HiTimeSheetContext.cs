using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.EntityFrameworkCore;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HiTimeSheetContext : DbContext
{
    private string _dynamicTableName;
    //public HiTimeSheetContext()
    //{
    //}

    public HiTimeSheetContext(DbContextOptions<HiTimeSheetContext> options, string dynamicTableName = "HrNhanVienChamCongHangNgays")
        : base(options)
    {
        _dynamicTableName = dynamicTableName;
    }

    public virtual DbSet<ATam> ATams { get; set; }

    public virtual DbSet<ATam1> ATam1s { get; set; }

    public virtual DbSet<HrCaLamViec> HrCaLamViecs { get; set; }

    public virtual DbSet<HrCaLamViecBaoVe> HrCaLamViecBaoVes { get; set; }

    public virtual DbSet<HrCaLamViecThuTrongTuan> HrCaLamViecThuTrongTuans { get; set; }

    public virtual DbSet<HrCaLamViecThuTrongTuanNhanVien2023> HrCaLamViecThuTrongTuanNhanVien2023s { get; set; }

    public virtual DbSet<HrCaLamViecThuTrongTuanNhanVien2024> HrCaLamViecThuTrongTuanNhanVien2024s { get; set; }

    public virtual DbSet<HrCauHinh> HrCauHinhs { get; set; }

    public virtual DbSet<HrChamCongTuNhanSu> HrChamCongTuNhanSus { get; set; }

    public virtual DbSet<HrChamCongTuNhanSuLk> HrChamCongTuNhanSuLks { get; set; }

    public virtual DbSet<HrCongViec> HrCongViecs { get; set; }

    public virtual DbSet<HrDonXinNghiPhep2022> HrDonXinNghiPhep2022s { get; set; }

    public virtual DbSet<HrEmail> HrEmails { get; set; }

    public virtual DbSet<HrEmailBaoCao> HrEmailBaoCaos { get; set; }

    public virtual DbSet<HrGioLamThem> HrGioLamThems { get; set; }

    public virtual DbSet<HrKhoaHuanLuyen> HrKhoaHuanLuyens { get; set; }

    public virtual DbSet<HrKhoaHuanLuyenNhanVien2023> HrKhoaHuanLuyenNhanVien2023s { get; set; }

    public virtual DbSet<HrLoaiBaoCao> HrLoaiBaoCaos { get; set; }

    public virtual DbSet<HrLuongKhaiBaoThang> HrLuongKhaiBaoThangs { get; set; }

    public virtual DbSet<HrLyDoVang> HrLyDoVangs { get; set; }

    public virtual DbSet<HrNgayNghi> HrNgayNghis { get; set; }

    public virtual DbSet<HrNhanVien> HrNhanViens { get; set; }
    public virtual DbSet<HrNhanVienLichSuChuyenPhong> HrNhanVienLichSuChuyenPhongs { get; set; }
    public virtual DbSet<HrNhanVienLichSuChuyenPhongViTri> HrNhanVienLichSuChuyenPhongViTris { get; set; }

    public virtual DbSet<HrNhanVienChamCongHangNgay> HrNhanVienChamCongHangNgays { get; set; }

    public virtual DbSet<HrNhanVienComChay> HrNhanVienComChays { get; set; }

    public virtual DbSet<HrNhanVienLuong2023> HrNhanVienLuong2023s { get; set; }

    public virtual DbSet<HrNhanVienLuong2024> HrNhanVienLuong2024s { get; set; }

    public virtual DbSet<HrNhanVienLuongBanHanh> HrNhanVienLuongBanHanhs { get; set; }

    public virtual DbSet<HrPhieuGioLamThem2023> HrPhieuGioLamThem2023s { get; set; }

    public virtual DbSet<HrPhongBan> HrPhongBans { get; set; }

    public virtual DbSet<HrPhongBanLuongCoDinh> HrPhongBanLuongCoDinhs { get; set; }

    public virtual DbSet<HrThongTinBaoCao> HrThongTinBaoCaos { get; set; }

    public virtual DbSet<HrTinhSanLuong72024> HrTinhSanLuong72024s { get; set; }

    public virtual DbSet<LayRandom> LayRandoms { get; set; }

    public virtual DbSet<NsEmployee> NsEmployees { get; set; }

    public virtual DbSet<NsUser> NsUsers { get; set; }

    public virtual DbSet<ProLaodongChamcong> ProLaodongChamcongs { get; set; }

    public virtual DbSet<ProLaodongChamcongOld> ProLaodongChamcongOlds { get; set; }

    public virtual DbSet<Table1> Table1s { get; set; }

    public virtual DbSet<Table2> Table2s { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Data Source=113.161.232.169,1012;Initial Catalog=HiTimeSheet;User ID=sa;Password=P@ssw0rd; encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<HrNhanVienChamCongHangNgay>().ToTable(_dynamicTableName);
        modelBuilder.Entity<HrNhanVienChamCongHangNgay>().HasKey(x => new { x.SoThe, x.NgayThang });
        modelBuilder.Entity<ATam>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_TAM");

            entity.Property(e => e.Kcc).HasColumnName("KCC");
            entity.Property(e => e.Ncn).HasColumnName("NCN");
            entity.Property(e => e.Nct).HasColumnName("NCT");
            entity.Property(e => e.SoThe).HasMaxLength(50);
            entity.Property(e => e.Tt7).HasColumnName("TT7");
        });

        modelBuilder.Entity<ATam1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("A_TAM_1");

            entity.Property(e => e.SoThe).HasMaxLength(50);
        });

        modelBuilder.Entity<HrCaLamViec>(entity =>
        {
            entity.ToTable("Hr_CaLamViec");

            entity.HasIndex(e => e.MaCa, "IX_Hr_CaLamViec").IsUnique();

            entity.Property(e => e.IsCa3)
                .HasDefaultValue(false)
                .HasColumnName("isCa3");
            entity.Property(e => e.MaCa).HasMaxLength(50);
            entity.Property(e => e.TenCa).HasMaxLength(500);
        });

        modelBuilder.Entity<HrCaLamViecBaoVe>(entity =>
        {
            entity.ToTable("Hr_CaLamViec_BaoVe");

            entity.Property(e => e.BatDau)
                .HasComputedColumnSql("(case when [LoaiCa]='Ca1' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 6:00:00') when [LoaiCa]='Ca2' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 14:00:00') when [LoaiCa]='Ca3' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 22:00:00') when [LoaiCa]='CaHC' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 07:30:00')  end)", false)
                .HasColumnType("datetime");
            entity.Property(e => e.IsActived).HasColumnName("isActived");
            entity.Property(e => e.IsCa3).HasColumnName("isCa3");
            entity.Property(e => e.KetThuc)
                .HasComputedColumnSql("(case when [LoaiCa]='Ca1' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 14:00:00') when [LoaiCa]='Ca2' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 22:00:00') when [LoaiCa]='Ca3' then CONVERT([datetime],CONVERT([nvarchar](50),format(dateadd(day,(1),[NgayThang]),'yyyy-MM-dd'))+' 6:00:00') when [LoaiCa]='CaHC' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 16:30:00')  end)", false)
                .HasColumnType("datetime");
            entity.Property(e => e.LoaiCa).HasMaxLength(50);
            entity.Property(e => e.NgayActived).HasColumnType("datetime");
            entity.Property(e => e.NgayDisactived).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.NgayThang).HasColumnType("datetime");
            entity.Property(e => e.SoPhut).HasComputedColumnSql("(datediff(minute,case when [LoaiCa]='Ca1' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 6:00:00') when [LoaiCa]='Ca2' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 14:00:00') when [LoaiCa]='Ca3' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 22:00:00') when [LoaiCa]='CaHC' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 07:30:00')  end,case when [LoaiCa]='Ca1' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 14:00:00') when [LoaiCa]='Ca2' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 22:00:00') when [LoaiCa]='Ca3' then CONVERT([datetime],CONVERT([nvarchar](50),format(dateadd(day,(1),[NgayThang]),'yyyy-MM-dd'))+' 6:00:00') when [LoaiCa]='CaHC' then CONVERT([datetime],CONVERT([nvarchar](50),format([NgayThang],'yyyy-MM-dd'))+' 16:30:00')  end))", false);
            entity.Property(e => e.SoPhutNghiGiaiLao).HasComputedColumnSql("(case when [LoaiCa]='CaHC' then (60) else (0) end)", false);
            entity.Property(e => e.SoThe).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);
        });

        modelBuilder.Entity<HrCaLamViecThuTrongTuan>(entity =>
        {
            entity.ToTable("Hr_CaLamViec_ThuTrongTuan");

            entity.Property(e => e.IsCa3).HasColumnName("isCa3");
            entity.Property(e => e.MaCa).HasMaxLength(50);
            entity.Property(e => e.SoPhutGiaiLao).HasDefaultValue(0);
            entity.Property(e => e.ThuTrongTuan).HasMaxLength(50);
            entity.Property(e => e.TongSoPhut).HasComputedColumnSql("(case when [isCa3]=(1) then ((([DenGio]+(24))-[TuGio])*(60)+([DenPhut]-[TuPhut]))-[SoPhutGiaiLao] else (([DenGio]-[TuGio])*(60)+([DenPhut]-[TuPhut]))-[SoPhutGiaiLao] end)", false);

            entity.HasOne(d => d.MaCaNavigation).WithMany(p => p.HrCaLamViecThuTrongTuans)
                .HasPrincipalKey(p => p.MaCa)
                .HasForeignKey(d => d.MaCa)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Hr_CaLamViec_ThuTrongTuan_Hr_CaLamViec");
        });

        modelBuilder.Entity<HrCaLamViecThuTrongTuanNhanVien2023>(entity =>
        {
            entity.ToTable("Hr_CaLamViec_ThuTrongTuan_NhanVien_2023");

            entity.Property(e => e.BatDau).HasColumnType("datetime");
            entity.Property(e => e.IsActived).HasColumnName("isActived");
            entity.Property(e => e.KetThuc).HasColumnType("datetime");
            entity.Property(e => e.NgayActived).HasColumnType("datetime");
            entity.Property(e => e.NgayDisactived).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoThe).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);

            entity.HasOne(d => d.CaThuTrongTuan).WithMany(p => p.HrCaLamViecThuTrongTuanNhanVien2023s)
                .HasForeignKey(d => d.CaThuTrongTuanId)
                .HasConstraintName("FK_Hr_CaLamViec_ThuTrongTuan_NhanVien_2023_Hr_CaLamViec_ThuTrongTuan");
        });

        modelBuilder.Entity<HrCaLamViecThuTrongTuanNhanVien2024>(entity =>
        {
            entity.ToTable("Hr_CaLamViec_ThuTrongTuan_NhanVien_2024");

            entity.Property(e => e.BatDau).HasColumnType("datetime");
            entity.Property(e => e.IsActived).HasColumnName("isActived");
            entity.Property(e => e.KetThuc).HasColumnType("datetime");
            entity.Property(e => e.NgayActived).HasColumnType("datetime");
            entity.Property(e => e.NgayDisactived).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.SoThe).HasMaxLength(50);
            entity.Property(e => e.TenNguoiTao).HasMaxLength(500);

            entity.HasOne(d => d.CaThuTrongTuan).WithMany(p => p.HrCaLamViecThuTrongTuanNhanVien2024s)
                .HasForeignKey(d => d.CaThuTrongTuanId)
                .HasConstraintName("FK_Hr_CaLamViec_ThuTrongTuan_NhanVien_2024_Hr_CaLamViec_ThuTrongTuan");
        });

        modelBuilder.Entity<HrCauHinh>(entity =>
        {
            entity.ToTable("Hr_CauHinh");

            entity.Property(e => e.IsAuToFix).HasColumnName("isAuToFix");
            entity.Property(e => e.ThoiGianGuiMail).HasColumnType("datetime");
        });

        modelBuilder.Entity<HrChamCongTuNhanSu>(entity =>
        {
            entity.ToTable("Hr_ChamCongTuNhanSu");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Ca)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("CA");
            entity.Property(e => e.Cb)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("cb");
            entity.Property(e => e.Cbtt7cc)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CBTT7CC");
            entity.Property(e => e.Cd)
                .HasMaxLength(50)
                .HasColumnName("CD");
            entity.Property(e => e.Cgcn)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("cgcn");
            entity.Property(e => e.Cl)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CL");
            entity.Property(e => e.Cn)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CN");
            entity.Property(e => e.Co)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("co");
            entity.Property(e => e.Cokt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("COKT");
            entity.Property(e => e.Conbu)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CONBU");
            entity.Property(e => e.Ct)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ct");
            entity.Property(e => e.Ctac)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ctac");
            entity.Property(e => e.Dd)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("dd");
            entity.Property(e => e.Ds)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ds");
            entity.Property(e => e.Dtvs)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("DTVS");
            entity.Property(e => e.F)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("f");
            entity.Property(e => e.Fep)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("FEP");
            entity.Property(e => e.Fkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("FKT");
            entity.Property(e => e.Gccn)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCCN");
            entity.Property(e => e.Gcgc)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCGC");
            entity.Property(e => e.Gchocng)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCHOCNG");
            entity.Property(e => e.Gchocnn)
                .HasMaxLength(50)
                .HasColumnName("GCHOCNN");
            entity.Property(e => e.Gchoctg)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCHOCTG");
            entity.Property(e => e.Gclt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCLT");
            entity.Property(e => e.Gcltt7)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCLTT7");
            entity.Property(e => e.Gct6)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCT6");
            entity.Property(e => e.Gct7)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCT7");
            entity.Property(e => e.Gctb)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCTB");
            entity.Property(e => e.Gctt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCTT");
            entity.Property(e => e.Gd)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("gd");
            entity.Property(e => e.H).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Hc)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("hc");
            entity.Property(e => e.Het12)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("HET12");
            entity.Property(e => e.Ho)
                .HasMaxLength(512)
                .HasColumnName("HO");
            entity.Property(e => e.Hoten)
                .HasMaxLength(1025)
                .HasComputedColumnSql("(([HO]+N' ')+[TEN])", false)
                .HasColumnName("HOTEN");
            entity.Property(e => e.Huanluyen)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("huanluyen");
            entity.Property(e => e.K)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("k");
            entity.Property(e => e.Kh)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("kh");
            entity.Property(e => e.Kt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("kt");
            entity.Property(e => e.Ktkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("KTKT");
            entity.Property(e => e.L)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("l");
            entity.Property(e => e.Lc)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("LC");
            entity.Property(e => e.Lkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("LKT");
            entity.Property(e => e.Manhansu)
                .HasMaxLength(50)
                .HasColumnName("manhansu");
            entity.Property(e => e.N).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Nb)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("nb");
            entity.Property(e => e.Nbdttt7)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NBDTTT7");
            entity.Property(e => e.Ncc1)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCC1");
            entity.Property(e => e.Ncc2)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCC2");
            entity.Property(e => e.Ncc3)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCC3");
            entity.Property(e => e.Ncgc)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCGC");
            entity.Property(e => e.Ncgc1)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCGC1");
            entity.Property(e => e.Ncgc10)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCGC10");
            entity.Property(e => e.Ncgckt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCGCKT");
            entity.Property(e => e.Nchoc)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCHOC");
            entity.Property(e => e.Nchockt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCHOCKT");
            entity.Property(e => e.Nchocng)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCHOCNG");
            entity.Property(e => e.Nchocng1)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCHOCNG1");
            entity.Property(e => e.Nchocnn)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCHOCNN");
            entity.Property(e => e.Nchoctg)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCHOCTG");
            entity.Property(e => e.Nclc1)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLC1");
            entity.Property(e => e.Nclc1c2)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLC1C2");
            entity.Property(e => e.Nclc2)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLC2");
            entity.Property(e => e.Nclc3)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLC3");
            entity.Property(e => e.Nclt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLT");
            entity.Property(e => e.Nclt10)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLT10");
            entity.Property(e => e.Ncltc1c2)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLTC1C2");
            entity.Property(e => e.Ncltc3)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLTC3");
            entity.Property(e => e.Ncltkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLTKT");
            entity.Property(e => e.Ncm)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCM");
            entity.Property(e => e.Ncong)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCONG");
            entity.Property(e => e.Ncshp)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ncshp");
            entity.Property(e => e.Nctg)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTG");
            entity.Property(e => e.Nctt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTT");
            entity.Property(e => e.Nctt09)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTT09");
            entity.Property(e => e.Nctt1)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTT1");
            entity.Property(e => e.Nctt10)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTT10");
            entity.Property(e => e.Nctt11)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTT11");
            entity.Property(e => e.Ncttkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTTKT");
            entity.Property(e => e.Ngaylamviec).HasColumnName("ngaylamviec");
            entity.Property(e => e.Ngayvao).HasColumnName("NGAYVAO");
            entity.Property(e => e.Ngv)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ngv");
            entity.Property(e => e.Nh)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("nh");
            entity.Property(e => e.Nhom)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("NHOM");
            entity.Property(e => e.Nscon)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("NSCON");
            entity.Property(e => e.Nv)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("nv");
            entity.Property(e => e.O)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("o");
            entity.Property(e => e.Okt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("OKT");
            entity.Property(e => e.Om)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("om");
            entity.Property(e => e.Omkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("OMKT");
            entity.Property(e => e.Phanxg)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("PHANXG");
            entity.Property(e => e.R)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("r");
            entity.Property(e => e.Rasom)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("rasom");
            entity.Property(e => e.Rkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("RKT");
            entity.Property(e => e.Ro)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ro");
            entity.Property(e => e.Rocd)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("rocd");
            entity.Property(e => e.Rokt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ROKT");
            entity.Property(e => e.Sothe)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("SOTHE");
            entity.Property(e => e.Tcnctt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("TCNCTT");
            entity.Property(e => e.Ten)
                .HasMaxLength(512)
                .HasColumnName("TEN");
            entity.Property(e => e.Tgbdcb)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TGBDCB");
            entity.Property(e => e.Tgbdts)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TGBDTS");
            entity.Property(e => e.Tgbdtt7)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TGBDTT7");
            entity.Property(e => e.Tgktcb)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TGKTCB");
            entity.Property(e => e.Tgktts)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TGKTTS");
            entity.Property(e => e.Tgkttt7)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TGKTTT7");
            entity.Property(e => e.Tm)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("tm");
            entity.Property(e => e.To)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TO");
            entity.Property(e => e.Ts)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ts");
            entity.Property(e => e.Tt7)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("tt7");
            entity.Property(e => e.Tt7cn)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("tt7cn");
            entity.Property(e => e.Ttt7)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TTT7");
            entity.Property(e => e.Vaotre)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("vaotre");
            entity.Property(e => e.Vipham)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("VIPHAM");
        });

        modelBuilder.Entity<HrChamCongTuNhanSuLk>(entity =>
        {
            entity.ToTable("Hr_ChamCongTuNhanSu_LK");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Ca)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("CA");
            entity.Property(e => e.Cb)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("cb");
            entity.Property(e => e.Cbtt7cc)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CBTT7CC");
            entity.Property(e => e.Cd)
                .HasMaxLength(50)
                .HasColumnName("CD");
            entity.Property(e => e.Cgcn)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("cgcn");
            entity.Property(e => e.Cl)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CL");
            entity.Property(e => e.Cn)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CN");
            entity.Property(e => e.Co)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("co");
            entity.Property(e => e.Cokt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("COKT");
            entity.Property(e => e.Conbu)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CONBU");
            entity.Property(e => e.Ct)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ct");
            entity.Property(e => e.Ctac)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ctac");
            entity.Property(e => e.Dd)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("dd");
            entity.Property(e => e.Ds)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ds");
            entity.Property(e => e.Dtvs)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("DTVS");
            entity.Property(e => e.F)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("f");
            entity.Property(e => e.Fep)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("FEP");
            entity.Property(e => e.Fkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("FKT");
            entity.Property(e => e.Gccn)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCCN");
            entity.Property(e => e.Gcgc)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCGC");
            entity.Property(e => e.Gchocng)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCHOCNG");
            entity.Property(e => e.Gchocnn)
                .HasMaxLength(50)
                .HasColumnName("GCHOCNN");
            entity.Property(e => e.Gchoctg)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCHOCTG");
            entity.Property(e => e.Gclt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCLT");
            entity.Property(e => e.Gcltt7)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCLTT7");
            entity.Property(e => e.Gct6)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCT6");
            entity.Property(e => e.Gct7)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCT7");
            entity.Property(e => e.Gctb)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCTB");
            entity.Property(e => e.Gctt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("GCTT");
            entity.Property(e => e.Gd)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("gd");
            entity.Property(e => e.H).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Hc)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("hc");
            entity.Property(e => e.Het12)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("HET12");
            entity.Property(e => e.Ho)
                .HasMaxLength(512)
                .HasColumnName("HO");
            entity.Property(e => e.Hoten)
                .HasMaxLength(1025)
                .HasComputedColumnSql("(([HO]+N' ')+[TEN])", false)
                .HasColumnName("HOTEN");
            entity.Property(e => e.Huanluyen)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("huanluyen");
            entity.Property(e => e.K)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("k");
            entity.Property(e => e.Kh)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("kh");
            entity.Property(e => e.Kt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("kt");
            entity.Property(e => e.Ktkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("KTKT");
            entity.Property(e => e.L)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("l");
            entity.Property(e => e.Lc)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("LC");
            entity.Property(e => e.Lkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("LKT");
            entity.Property(e => e.Manhansu)
                .HasMaxLength(50)
                .HasColumnName("manhansu");
            entity.Property(e => e.N).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Nb)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("nb");
            entity.Property(e => e.Nbdttt7)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NBDTTT7");
            entity.Property(e => e.Ncc1)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCC1");
            entity.Property(e => e.Ncc2)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCC2");
            entity.Property(e => e.Ncc3)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCC3");
            entity.Property(e => e.Ncgc)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCGC");
            entity.Property(e => e.Ncgc1)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCGC1");
            entity.Property(e => e.Ncgc10)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCGC10");
            entity.Property(e => e.Ncgckt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCGCKT");
            entity.Property(e => e.Nchoc)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCHOC");
            entity.Property(e => e.Nchockt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCHOCKT");
            entity.Property(e => e.Nchocng)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCHOCNG");
            entity.Property(e => e.Nchocng1)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCHOCNG1");
            entity.Property(e => e.Nchocnn)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCHOCNN");
            entity.Property(e => e.Nchoctg)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCHOCTG");
            entity.Property(e => e.Nclc1)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLC1");
            entity.Property(e => e.Nclc1c2)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLC1C2");
            entity.Property(e => e.Nclc2)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLC2");
            entity.Property(e => e.Nclc3)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLC3");
            entity.Property(e => e.Nclt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLT");
            entity.Property(e => e.Nclt10)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLT10");
            entity.Property(e => e.Ncltc1c2)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLTC1C2");
            entity.Property(e => e.Ncltc3)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLTC3");
            entity.Property(e => e.Ncltkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCLTKT");
            entity.Property(e => e.Ncm)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCM");
            entity.Property(e => e.Ncong)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCONG");
            entity.Property(e => e.Ncshp)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ncshp");
            entity.Property(e => e.Nctg)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTG");
            entity.Property(e => e.Nctt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTT");
            entity.Property(e => e.Nctt09)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTT09");
            entity.Property(e => e.Nctt1)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTT1");
            entity.Property(e => e.Nctt10)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTT10");
            entity.Property(e => e.Nctt11)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTT11");
            entity.Property(e => e.Ncttkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NCTTKT");
            entity.Property(e => e.Ngaylamviec).HasColumnName("ngaylamviec");
            entity.Property(e => e.Ngayvao).HasColumnName("NGAYVAO");
            entity.Property(e => e.Ngv)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ngv");
            entity.Property(e => e.Nh)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("nh");
            entity.Property(e => e.Nhom)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("NHOM");
            entity.Property(e => e.Nscon)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("NSCON");
            entity.Property(e => e.Nv)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("nv");
            entity.Property(e => e.O)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("o");
            entity.Property(e => e.Okt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("OKT");
            entity.Property(e => e.Om)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("om");
            entity.Property(e => e.Omkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("OMKT");
            entity.Property(e => e.Phanxg)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("PHANXG");
            entity.Property(e => e.R)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("r");
            entity.Property(e => e.Rasom)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("rasom");
            entity.Property(e => e.Rkt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("RKT");
            entity.Property(e => e.Ro)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ro");
            entity.Property(e => e.Rocd)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("rocd");
            entity.Property(e => e.Rokt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ROKT");
            entity.Property(e => e.Sothe)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("SOTHE");
            entity.Property(e => e.Tcnctt)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("TCNCTT");
            entity.Property(e => e.Ten)
                .HasMaxLength(512)
                .HasColumnName("TEN");
            entity.Property(e => e.Tgbdcb)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TGBDCB");
            entity.Property(e => e.Tgbdts)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TGBDTS");
            entity.Property(e => e.Tgbdtt7)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TGBDTT7");
            entity.Property(e => e.Tgktcb)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TGKTCB");
            entity.Property(e => e.Tgktts)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TGKTTS");
            entity.Property(e => e.Tgkttt7)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TGKTTT7");
            entity.Property(e => e.Tm)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("tm");
            entity.Property(e => e.To)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TO");
            entity.Property(e => e.Ts)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ts");
            entity.Property(e => e.Tt7)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("tt7");
            entity.Property(e => e.Tt7cn)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("tt7cn");
            entity.Property(e => e.Ttt7)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("TTT7");
            entity.Property(e => e.Vaotre)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("vaotre");
            entity.Property(e => e.Vipham)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("VIPHAM");
        });

        modelBuilder.Entity<HrCongViec>(entity =>
        {
            entity.ToTable("Hr_CongViec");

            entity.Property(e => e.TenCongViec).HasMaxLength(500);
        });

        modelBuilder.Entity<HrDonXinNghiPhep2022>(entity =>
        {
            entity.ToTable("Hr_DonXinNghiPhep_2022");

            entity.Property(e => e.DenNgay).HasColumnType("datetime");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.LeaveCode).HasMaxLength(50);
            entity.Property(e => e.SoGio).HasComputedColumnSql("(datediff(hour,[TuNgay],[DenNgay])*(8))", false);
            entity.Property(e => e.SoNgay).HasComputedColumnSql("(datediff(day,[TuNgay],[DenNgay]))", false);
            entity.Property(e => e.SoPhut).HasComputedColumnSql("((datediff(minute,[TuNgay],[DenNgay])*(8))*(60))", false);
            entity.Property(e => e.SoThe).HasMaxLength(50);
            entity.Property(e => e.TaiKhoanTao).HasMaxLength(500);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("M?i t?o");
            entity.Property(e => e.TuNgay).HasColumnType("datetime");

            entity.HasOne(d => d.LeaveCodeNavigation).WithMany(p => p.HrDonXinNghiPhep2022s)
                .HasPrincipalKey(p => p.LeaveCode)
                .HasForeignKey(d => d.LeaveCode)
                .HasConstraintName("FK_Hr_DonXinNghiPhep_2022_Hr_LyDoVang");
        });

        modelBuilder.Entity<HrEmail>(entity =>
        {
            entity.ToTable("Hr_Email");

            entity.Property(e => e.Email).HasMaxLength(500);
        });

        modelBuilder.Entity<HrEmailBaoCao>(entity =>
        {
            entity.ToTable("Hr_Email_BaoCao");

            entity.Property(e => e.Email).HasMaxLength(500);
        });

        modelBuilder.Entity<HrGioLamThem>(entity =>
        {
            entity.ToTable("Hr_GioLamThem");

            entity.Property(e => e.MoTa).HasMaxLength(500);
        });

        modelBuilder.Entity<HrKhoaHuanLuyen>(entity =>
        {
            entity.ToTable("Hr_KhoaHuanLuyen");

            entity.Property(e => e.TenKhoaHuanLuyen).HasMaxLength(500);
        });

        modelBuilder.Entity<HrKhoaHuanLuyenNhanVien2023>(entity =>
        {
            entity.ToTable("Hr_KhoaHuanLuyen_NhanVien_2023");

            entity.Property(e => e.BatDau).HasColumnType("datetime");
            entity.Property(e => e.KetThuc).HasColumnType("datetime");
            entity.Property(e => e.SoThe).HasMaxLength(50);
            entity.Property(e => e.TaiKhoanTao).HasMaxLength(500);
            entity.Property(e => e.TongSoPhut).HasComputedColumnSql("(datediff(minute,[BatDau],[KetThuc]))", false);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Mới tạo");
        });

        modelBuilder.Entity<HrLoaiBaoCao>(entity =>
        {
            entity.ToTable("Hr_LoaiBaoCao");

            entity.Property(e => e.TenBaoCao).HasMaxLength(500);
            entity.Property(e => e.TenReport).HasMaxLength(500);
        });

        modelBuilder.Entity<HrLuongKhaiBaoThang>(entity =>
        {
            entity.ToTable("Hr_Luong_KhaiBaoThang");
        });

        modelBuilder.Entity<HrLyDoVang>(entity =>
        {
            entity.ToTable("Hr_LyDoVang");

            entity.HasIndex(e => e.LeaveCode, "IX_Hr_LyDoVang").IsUnique();

            entity.Property(e => e.LeaveCode).HasMaxLength(50);
            entity.Property(e => e.LyDoVang).HasMaxLength(500);
            entity.Property(e => e.Stt).HasColumnName("STT");
        });

        modelBuilder.Entity<HrNgayNghi>(entity =>
        {
            entity.ToTable("Hr_NgayNghi");

            entity.Property(e => e.NgayLe).HasDefaultValue(false);
            entity.Property(e => e.NgayNghiPhepTapTrung).HasDefaultValue(false);
            entity.Property(e => e.NgayThang).HasColumnType("datetime");
            entity.Property(e => e.TenNgayNghi).HasMaxLength(500);
        });

        modelBuilder.Entity<HrNhanVien>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Hr_NhanBien");

            entity.ToTable("Hr_NhanVien");

            entity.Property(e => e.Cmnd)
                .HasMaxLength(500)
                .HasColumnName("CMND");
            entity.Property(e => e.CongViecPhuTrach).HasMaxLength(500);
            entity.Property(e => e.DienThoai).HasMaxLength(50);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioiTinh).HasMaxLength(50);
            entity.Property(e => e.HoTen).HasMaxLength(500);
            entity.Property(e => e.MaSoThue).HasMaxLength(500);
            entity.Property(e => e.MatKhau)
                .HasMaxLength(500)
                .HasDefaultValue("89K7IbyUs4GDza0Eu85TRg==");
            entity.Property(e => e.Ncn).HasColumnName("NCN");
            entity.Property(e => e.Nct).HasColumnName("NCT");
            entity.Property(e => e.NgayCapCmnd)
                .HasMaxLength(500)
                .HasColumnName("NgayCapCMND");
            entity.Property(e => e.NgayHetHanCmnd)
                .HasMaxLength(500)
                .HasColumnName("NgayHetHanCMND");
            entity.Property(e => e.NgayKetThuc).HasMaxLength(50);
            entity.Property(e => e.NgayNghiViec).HasColumnType("datetime");
            entity.Property(e => e.NgaySinh).HasColumnType("datetime");
            entity.Property(e => e.NgayVaoLam).HasColumnType("datetime");
            entity.Property(e => e.NoiCap).HasMaxLength(500);
            entity.Property(e => e.PayGrade).HasColumnName("Pay_Grade");
            entity.Property(e => e.Shift).HasMaxLength(50);
            entity.Property(e => e.SoBhxh)
                .HasMaxLength(500)
                .HasColumnName("SoBHXH");
            entity.Property(e => e.SoTaiKhoan).HasMaxLength(500);
            entity.Property(e => e.SoThe).HasMaxLength(50);
            entity.Property(e => e.SubBranchId).HasColumnName("Sub_Branch_Id");
            entity.Property(e => e.TrangThai).HasMaxLength(50);
            entity.Property(e => e.Tt7).HasColumnName("TT7");
            entity.Property(e => e.ToTruong).HasColumnName("ToTruong").ValueGeneratedNever();
        });
        modelBuilder.Entity<HrNhanVienLichSuChuyenPhong>(entity =>
        {
            entity.ToTable("Hr_NhanVien_LichSuChuyenPhong");
        });

        modelBuilder.Entity<HrNhanVienLichSuChuyenPhongViTri>(entity =>
        {
            entity.ToTable("Hr_NhanVien_LichSuChuyenPhong_ViTri");
        });

        modelBuilder.Entity<HrNhanVienComChay>(entity =>
        {
            entity.ToTable("Hr_NhanVien_ComChay");

            entity.Property(e => e.SoThe).HasMaxLength(50);
        });

        modelBuilder.Entity<HrNhanVienLuong2023>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Hr_NhanVien_Luong_2022");

            entity.ToTable("Hr_NhanVien_Luong_2023");

            entity.Property(e => e.Atm).HasColumnName("ATM");
            entity.Property(e => e.IsChotThang).HasColumnName("isChotThang");
            entity.Property(e => e.IsDongBaoHiem).HasColumnName("isDongBaoHiem");
            entity.Property(e => e.NcTt7Cb).HasColumnName("NC_TT7_CB");
            entity.Property(e => e.NcfepNctg).HasColumnName("NCFEP_NCTG");
            entity.Property(e => e.Nchl).HasColumnName("NCHL");
            entity.Property(e => e.NgaySinhCon1).HasColumnName("NgaySinhCon_1");
            entity.Property(e => e.NgaySinhCon2).HasColumnName("NgaySinhCon_2");
            entity.Property(e => e.NgaySinhCon3).HasColumnName("NgaySinhCon_3");
            entity.Property(e => e.QuyThuongHtkh).HasColumnName("QuyThuongHTKH");
            entity.Property(e => e.QuyThuongKqsx).HasColumnName("QuyThuongKQSX");
            entity.Property(e => e.QuyThuongKqsx1).HasColumnName("QuyThuongKQSX_1");
            entity.Property(e => e.QuyThuongKqsx2).HasColumnName("QuyThuongKQSX_2");
            entity.Property(e => e.SoThe).HasMaxLength(50);
            entity.Property(e => e.SumCongHeSoCaNhanThang).HasColumnName("SumCong_HeSo_CaNhanThang");
            entity.Property(e => e.SumCongHeSoToThang).HasColumnName("SumCong_HeSo_ToThang");
            entity.Property(e => e.ThuongCbcnv).HasColumnName("ThuongCBCNV");
            entity.Property(e => e.ThuongHtkh).HasColumnName("ThuongHTKH");
            entity.Property(e => e.ThuongKqsx).HasColumnName("ThuongKQSX");
            entity.Property(e => e.UsdhoTro).HasColumnName("USDHoTro");
            entity.Property(e => e.UsdthucTe).HasColumnName("USDThucTe");
            entity.Property(e => e.UsdtinhLuong).HasColumnName("USDTinhLuong");
        });

        modelBuilder.Entity<HrNhanVienLuong2024>(entity =>
        {
            entity.ToTable("Hr_NhanVien_Luong_2024");

            entity.Property(e => e.Atm).HasColumnName("ATM");
            entity.Property(e => e.IsChotThang).HasColumnName("isChotThang");
            entity.Property(e => e.IsDongBaoHiem).HasColumnName("isDongBaoHiem");
            entity.Property(e => e.NcTt7Cb).HasColumnName("NC_TT7_CB");
            entity.Property(e => e.NcfepNctg).HasColumnName("NCFEP_NCTG");
            entity.Property(e => e.Nchl).HasColumnName("NCHL");
            entity.Property(e => e.NgaySinhCon1).HasColumnName("NgaySinhCon_1");
            entity.Property(e => e.NgaySinhCon2).HasColumnName("NgaySinhCon_2");
            entity.Property(e => e.NgaySinhCon3).HasColumnName("NgaySinhCon_3");
            entity.Property(e => e.QuyThuongHtkh).HasColumnName("QuyThuongHTKH");
            entity.Property(e => e.QuyThuongKqsx).HasColumnName("QuyThuongKQSX");
            entity.Property(e => e.QuyThuongKqsx1).HasColumnName("QuyThuongKQSX_1");
            entity.Property(e => e.QuyThuongKqsx2).HasColumnName("QuyThuongKQSX_2");
            entity.Property(e => e.SoThe).HasMaxLength(50);
            entity.Property(e => e.SumCongHeSoCaNhanThang).HasColumnName("SumCong_HeSo_CaNhanThang");
            entity.Property(e => e.SumCongHeSoToThang).HasColumnName("SumCong_HeSo_ToThang");
            entity.Property(e => e.ThuongCbcnv).HasColumnName("ThuongCBCNV");
            entity.Property(e => e.ThuongHtkh).HasColumnName("ThuongHTKH");
            entity.Property(e => e.ThuongKqsx).HasColumnName("ThuongKQSX");
            entity.Property(e => e.UsdhoTro).HasColumnName("USDHoTro");
            entity.Property(e => e.UsdthucTe).HasColumnName("USDThucTe");
            entity.Property(e => e.UsdtinhLuong).HasColumnName("USDTinhLuong");
        });

        modelBuilder.Entity<HrNhanVienLuongBanHanh>(entity =>
        {
            entity.ToTable("Hr_NhanVien_Luong_BanHanh");

            entity.Property(e => e.GcltNgayThuong).HasColumnName("GCLT_NgayThuong");
            entity.Property(e => e.GcltNn).HasColumnName("GCLT_NN");
            entity.Property(e => e.HoTen).HasMaxLength(200);
            entity.Property(e => e.LuongThoiGianPhep).HasColumnName("LuongThoiGian_Phep");
            entity.Property(e => e.MaPhongBan).HasMaxLength(50);
            entity.Property(e => e.MaSoThue).HasMaxLength(50);
            entity.Property(e => e.MucLghdld).HasColumnName("Muc_LGHDLD");
            entity.Property(e => e.NcTt7Cb).HasColumnName("NC_TT7_CB");
            entity.Property(e => e.NcfepNctg).HasColumnName("NCFEP_NCTG");
            entity.Property(e => e.Nchl).HasColumnName("NCHL");
            entity.Property(e => e.Nctt).HasColumnName("NCTT");
            entity.Property(e => e.NgayThanhToan).HasMaxLength(50);
            entity.Property(e => e.SoThe).HasMaxLength(50);
            entity.Property(e => e.ThuongCbcnv).HasColumnName("ThuongCBCNV");
            entity.Property(e => e.ThuongHtkh).HasColumnName("ThuongHTKH");
            entity.Property(e => e.ThuongKqsx).HasColumnName("ThuongKQSX");
        });

        modelBuilder.Entity<HrPhieuGioLamThem2023>(entity =>
        {
            entity.ToTable("Hr_PhieuGioLamThem_2023");

            entity.Property(e => e.BatDau).HasColumnType("datetime");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.KetThuc).HasColumnType("datetime");
            entity.Property(e => e.SoThe).HasMaxLength(50);
            entity.Property(e => e.TaiKhoanTao).HasMaxLength(500);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Mới tạo");

            entity.HasOne(d => d.GioLamThem).WithMany(p => p.HrPhieuGioLamThem2023s)
                .HasForeignKey(d => d.GioLamThemId)
                .HasConstraintName("FK_Hr_PhieuGioLamThem_2023_Hr_GioLamThem");
        });

        modelBuilder.Entity<HrPhongBan>(entity =>
        {
            entity.ToTable("Hr_PhongBan");

            entity.Property(e => e.IsActived).HasColumnName("isActived");
            entity.Property(e => e.MaChuyen).HasMaxLength(50);
            entity.Property(e => e.MaPhongBan).HasMaxLength(50);
            entity.Property(e => e.PhuTrach).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenPhongBan).HasMaxLength(250);
        });

        modelBuilder.Entity<HrPhongBanLuongCoDinh>(entity =>
        {
            entity.ToTable("Hr_PhongBan_Luong_CoDinh");

            entity.Property(e => e.ThuongHtkh).HasColumnName("ThuongHTKH");
            entity.Property(e => e.UsdhoTro).HasColumnName("USDHoTro");
            entity.Property(e => e.UsdthucHien).HasColumnName("USDThucHien");
            entity.Property(e => e.UsdthucTe).HasColumnName("USDThucTe");
        });

        modelBuilder.Entity<HrThongTinBaoCao>(entity =>
        {
            entity.ToTable("Hr_ThongTinBaoCao");

            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
        });

        modelBuilder.Entity<HrTinhSanLuong72024>(entity =>
        {
            entity.ToTable("Hr_TinhSanLuong_72024");

            entity.Property(e => e.HoTen).HasMaxLength(500);
            entity.Property(e => e.KiemTraTongSanLuong).HasMaxLength(50);
            entity.Property(e => e.MaHang).HasMaxLength(250);
            entity.Property(e => e.NgayBanHanh).HasColumnType("datetime");
            entity.Property(e => e.SoGioChoMuonTangCa)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SoGioChoMuon_TangCa");
            entity.Property(e => e.SoGioChoMuonTrongGio)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SoGioChoMuon_TrongGio");
            entity.Property(e => e.SoGioMuonTangCa)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SoGioMuon_TangCa");
            entity.Property(e => e.SoGioMuonTrongGio)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SoGioMuon_TrongGio");
            entity.Property(e => e.SoPhutChoMuonTangCa)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SoPhutChoMuon_TangCa");
            entity.Property(e => e.SoPhutChoMuonTrongGio)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SoPhutChoMuon_TrongGio");
            entity.Property(e => e.SoPhutMuonTangCa)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SoPhutMuon_TangCa");
            entity.Property(e => e.SoPhutMuonTrongGio)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SoPhutMuon_TrongGio");
            entity.Property(e => e.SoThe).HasMaxLength(50);
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenChuyen).HasMaxLength(50);
            entity.Property(e => e.TenChuyenChoMuon).HasMaxLength(50);
            entity.Property(e => e.TenChuyenMuon).HasMaxLength(50);
            entity.Property(e => e.TenTram).HasMaxLength(50);
            entity.Property(e => e.ToLamViec).HasMaxLength(50);
        });

        modelBuilder.Entity<LayRandom>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("LayRandom");
        });

        modelBuilder.Entity<NsEmployee>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NS_Employee");

            entity.Property(e => e.Address1)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("address1");
            entity.Property(e => e.Address2)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("address2");
            entity.Property(e => e.Approver1)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("approver1");
            entity.Property(e => e.Approver2)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("approver2");
            entity.Property(e => e.Approver3)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("approver3");
            entity.Property(e => e.Birthday)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("birthday");
            entity.Property(e => e.BranchId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("branch_id");
            entity.Property(e => e.City)
                .HasMaxLength(150)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("city");
            entity.Property(e => e.ConfirmationDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("confirmation_date");
            entity.Property(e => e.Country)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValueSql("(NULL)")
                .IsFixedLength()
                .HasColumnName("country");
            entity.Property(e => e.Custom10)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("custom10");
            entity.Property(e => e.Custom4)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("custom4");
            entity.Property(e => e.Custom5)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("custom5");
            entity.Property(e => e.Custom6)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("custom6");
            entity.Property(e => e.Custom7)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("custom7");
            entity.Property(e => e.Custom8)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("custom8");
            entity.Property(e => e.Custom9)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("custom9");
            entity.Property(e => e.Department)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("department");
            entity.Property(e => e.DrivingLicense)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("driving_license");
            entity.Property(e => e.DrivingLicenseExpDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("driving_license_exp_date");
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("employee_id");
            entity.Property(e => e.EmploymentStatus)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("employment_status");
            entity.Property(e => e.Ethnicity)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("ethnicity");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasDefaultValue("")
                .HasColumnName("first_name");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("gender");
            entity.Property(e => e.GroupId)
                .HasDefaultValue(1)
                .HasColumnName("group_id");
            entity.Property(e => e.HomePhone)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("home_phone");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ImmigrationStatus)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("immigration_status");
            entity.Property(e => e.IndirectSupervisors)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("indirect_supervisors");
            entity.Property(e => e.JobTitle)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("job_title");
            entity.Property(e => e.JoinedDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("joined_date");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("last_name");
            entity.Property(e => e.MaritalStatus)
                .HasMaxLength(25)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("marital_status");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("middle_name");
            entity.Property(e => e.MobilePhone)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("mobile_phone");
            entity.Property(e => e.Nationality)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("nationality");
            entity.Property(e => e.NicNum)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("nic_num");
            entity.Property(e => e.Notes)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("notes");
            entity.Property(e => e.OtherId)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("other_id");
            entity.Property(e => e.PayGrade)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("pay_grade");
            entity.Property(e => e.PostalCode)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("postal_code");
            entity.Property(e => e.PrivateEmail)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("private_email");
            entity.Property(e => e.Province)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("province");
            entity.Property(e => e.QuitDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("quit_date");
            entity.Property(e => e.Seniority)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("seniority");
            entity.Property(e => e.Shift)
                .HasMaxLength(250)
                .HasDefaultValue("")
                .HasColumnName("shift");
            entity.Property(e => e.SsnNum)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("ssn_num");
            entity.Property(e => e.Status)
                .HasMaxLength(25)
                .HasDefaultValue("Active")
                .HasColumnName("status");
            entity.Property(e => e.SubBranchId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("sub_branch_id");
            entity.Property(e => e.Supervisor)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("supervisor");
            entity.Property(e => e.TerminationDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("termination_date");
            entity.Property(e => e.WorkEmail)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("work_email");
            entity.Property(e => e.WorkPhone)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("work_phone");
            entity.Property(e => e.WorkStationId)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("work_station_id");
        });

        modelBuilder.Entity<NsUser>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("NS_User");

            entity.Property(e => e.AccessMenu).HasColumnName("access_menu");
            entity.Property(e => e.AdministrativeCouncil)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("administrative_council");
            entity.Property(e => e.AtmAccountNumber)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("atm_account_number");
            entity.Property(e => e.BackWork)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("back_work");
            entity.Property(e => e.Bank)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasColumnName("bank");
            entity.Property(e => e.BankAccountNumber)
                .HasMaxLength(24)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("bank_account_number");
            entity.Property(e => e.BankAccountType)
                .HasMaxLength(45)
                .HasDefaultValue("")
                .HasColumnName("bank_account_type");
            entity.Property(e => e.BankAddress)
                .HasMaxLength(200)
                .HasDefaultValue("")
                .HasColumnName("bank_address");
            entity.Property(e => e.BankBranch)
                .HasMaxLength(80)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("bank_branch");
            entity.Property(e => e.Bietmay)
                .HasDefaultValueSql("('0')")
                .HasColumnName("bietmay");
            entity.Property(e => e.BirthPlace)
                .HasMaxLength(80)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("birth_place");
            entity.Property(e => e.BirthPlaceDistrict)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("birth_place_district");
            entity.Property(e => e.BirthPlaceProvince)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("birth_place_province");
            entity.Property(e => e.BirthPlaceWard)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("birth_place_ward");
            entity.Property(e => e.Birthday)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("birthday");
            entity.Property(e => e.Bonus)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("bonus");
            entity.Property(e => e.BranchId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("branch_id");
            entity.Property(e => e.CareerCode)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("career_code");
            entity.Property(e => e.CareerId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("career_id");
            entity.Property(e => e.Citizen)
                .HasDefaultValueSql("('-1')")
                .HasColumnName("citizen");
            entity.Property(e => e.Comment).HasColumnName("comment");
            entity.Property(e => e.Computer)
                .HasMaxLength(10)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("computer");
            entity.Property(e => e.ConditionWork)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("condition_work");
            entity.Property(e => e.CountryId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("country_id");
            entity.Property(e => e.Created)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("created");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("created_at");
            entity.Property(e => e.DateOfTaxIssue)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("date_of_tax_issue");
            entity.Property(e => e.DateUpdateAtmAccount)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("date_update_atm_account");
            entity.Property(e => e.Dathanhtoanluong)
                .HasDefaultValueSql("('0')")
                .HasColumnName("dathanhtoanluong");
            entity.Property(e => e.DecisionNo)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("decision_no");
            entity.Property(e => e.DepartmentId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("department_id");
            entity.Property(e => e.Direct)
                .HasDefaultValueSql("('0')")
                .HasColumnName("direct");
            entity.Property(e => e.Discipline)
                .HasMaxLength(200)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("discipline");
            entity.Property(e => e.EducationId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("education_id");
            entity.Property(e => e.ElderlyLabor)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("elderly_labor");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("email");
            entity.Property(e => e.EmployeeStatusId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("employee_status_id");
            entity.Property(e => e.EndSuspendAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("end_suspend_at");
            entity.Property(e => e.EthnicityId)
                .HasDefaultValueSql("('0')")
                .HasColumnName("ethnicity_id");
            entity.Property(e => e.Experience)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("experience");
            entity.Property(e => e.FileCode)
                .HasMaxLength(20)
                .HasColumnName("file_code");
            entity.Property(e => e.FireDepartment)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("fire_department");
            entity.Property(e => e.Firstname)
                .HasMaxLength(10)
                .HasColumnName("firstname");
            entity.Property(e => e.FullName)
                .HasMaxLength(50)
                .HasColumnName("full_name");
            entity.Property(e => e.GroupAccessId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("group_access_id");
            entity.Property(e => e.GroupId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("group_id");
            entity.Property(e => e.GroupSalaryId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("group_salary_id");
            entity.Property(e => e.Groupactionid)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("groupactionid");
            entity.Property(e => e.HealthCareNo)
                .HasMaxLength(25)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("health_care_no");
            entity.Property(e => e.HomeAddress)
                .HasMaxLength(200)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("home_address");
            entity.Property(e => e.HomeAddressDistrict)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("home_address_district");
            entity.Property(e => e.HomeAddressProvince)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("home_address_province");
            entity.Property(e => e.HomeAddressWard)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("home_address_ward");
            entity.Property(e => e.Homephone)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("homephone");
            entity.Property(e => e.HometownDistrict)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("hometown_district");
            entity.Property(e => e.HometownProvince)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("hometown_province");
            entity.Property(e => e.HometownWard)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("hometown_ward");
            entity.Property(e => e.HostBirthday)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("host_birthday");
            entity.Property(e => e.HostFullname)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("host_fullname");
            entity.Property(e => e.HostIdNumber)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("host_id_number");
            entity.Property(e => e.HostNumber)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("host_number");
            entity.Property(e => e.HostPhone)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("host_phone");
            entity.Property(e => e.HostRelationId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("host_relation_id");
            entity.Property(e => e.HostSex)
                .HasDefaultValueSql("('0')")
                .HasColumnName("host_sex");
            entity.Property(e => e.HostYearOfBirth)
                .HasDefaultValueSql("(NULL)")
                .HasColumnType("numeric(4, 0)")
                .HasColumnName("host_year_of_birth");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdIssueDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("id_issue_date");
            entity.Property(e => e.IdIssuePlace)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("id_issue_place");
            entity.Property(e => e.Idnumber)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("idnumber");
            entity.Property(e => e.InsuranceCode)
                .HasMaxLength(25)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("insurance_code");
            entity.Property(e => e.InsuranceEndAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("insurance_end_at");
            entity.Property(e => e.InsuranceId)
                .HasMaxLength(25)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("insurance_id");
            entity.Property(e => e.InsuranceIdnumber)
                .HasMaxLength(30)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("insurance_idnumber");
            entity.Property(e => e.InsuranceJoinDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("insurance_join_date");
            entity.Property(e => e.InsuranceNo)
                .HasMaxLength(25)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("insurance_no");
            entity.Property(e => e.InsuranceStartMonth)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("insurance_start_month");
            entity.Property(e => e.IpLastLogin)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("ip_last_login");
            entity.Property(e => e.IsAdmin)
                .HasDefaultValueSql("('0')")
                .HasColumnName("is_admin");
            entity.Property(e => e.IsDirector)
                .HasDefaultValueSql("('0')")
                .HasColumnName("is_director");
            entity.Property(e => e.IsManageAll)
                .HasDefaultValueSql("('0')")
                .HasColumnName("is_manage_all");
            entity.Property(e => e.Isforeign)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("isforeign");
            entity.Property(e => e.JobCode)
                .HasMaxLength(10)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("job_code");
            entity.Property(e => e.JobDescription).HasColumnName("job_description");
            entity.Property(e => e.JobId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("job_id");
            entity.Property(e => e.JoinArmyAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("join_army_at");
            entity.Property(e => e.JoinDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("join_date");
            entity.Property(e => e.JoinLaborUnionAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("join_labor_union_at");
            entity.Property(e => e.JoinPartyAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("join_party_at");
            entity.Property(e => e.JoinPrePartyAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("join_pre_party_at");
            entity.Property(e => e.JoinUnionAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("join_union_at");
            entity.Property(e => e.KindOfHealth)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("kind_of_health");
            entity.Property(e => e.LaborUnionId)
                .HasMaxLength(10)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("labor_union_id");
            entity.Property(e => e.Language)
                .HasMaxLength(30)
                .HasDefaultValue("en")
                .HasColumnName("language");
            entity.Property(e => e.LastLogon)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("last_logon");
            entity.Property(e => e.Lastname)
                .HasMaxLength(30)
                .HasColumnName("lastname");
            entity.Property(e => e.LeaveArmyAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("leave_army_at");
            entity.Property(e => e.LicenseKey).HasColumnName("license_key");
            entity.Property(e => e.Mahogiadinh)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("mahogiadinh");
            entity.Property(e => e.MajorId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("major_id");
            entity.Property(e => e.MarriedId)
                .HasDefaultValueSql("('0')")
                .HasColumnName("married_id");
            entity.Property(e => e.Mobilephone)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("mobilephone");
            entity.Property(e => e.Modified)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("modified");
            entity.Property(e => e.NationId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("nation_id");
            entity.Property(e => e.Ndtt)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("ndtt");
            entity.Property(e => e.NoteForKindOfHealth)
                .HasMaxLength(250)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("note_for_kind_of_health");
            entity.Property(e => e.Notes)
                .HasMaxLength(200)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("notes");
            entity.Property(e => e.NumberOfFired)
                .HasMaxLength(15)
                .HasDefaultValue("0")
                .HasColumnName("number_of_fired");
            entity.Property(e => e.OldIdnumber)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("old_idnumber");
            entity.Property(e => e.OldLaborAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("old_labor_at");
            entity.Property(e => e.OldUsercode)
                .HasMaxLength(10)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("old_usercode");
            entity.Property(e => e.ParentId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("parent_id");
            entity.Property(e => e.PartyCellId)
                .HasDefaultValueSql("('0')")
                .HasColumnName("party_cell_id");
            entity.Property(e => e.PartyId)
                .HasMaxLength(10)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("party_id");
            entity.Property(e => e.PartyPayMethod)
                .HasDefaultValueSql("('0')")
                .HasColumnName("party_pay_method");
            entity.Property(e => e.PassportExpriedDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("passport_expried_date");
            entity.Property(e => e.PassportIssueDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("passport_issue_date");
            entity.Property(e => e.PassportIssuePlace)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("passport_issue_place");
            entity.Property(e => e.PassportNo)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("passport_no");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("phone");
            entity.Property(e => e.Picture)
                .HasMaxLength(255)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("picture");
            entity.Property(e => e.PositionCode)
                .HasMaxLength(10)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("position_code");
            entity.Property(e => e.PositionId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("position_id");
            entity.Property(e => e.PositionSubJobId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("position_sub_job_id");
            entity.Property(e => e.PrivateEmail)
                .HasMaxLength(55)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("private_email");
            entity.Property(e => e.ProbationEnd)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("probation_end");
            entity.Property(e => e.ProbationStart)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("probation_start");
            entity.Property(e => e.ProvinceCodeIssue)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("province_code_issue");
            entity.Property(e => e.ProvinceIdentificationCode)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("province_identification_code");
            entity.Property(e => e.QualificationId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("qualification_id");
            entity.Property(e => e.ReasonTerminate)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("reason_terminate");
            entity.Property(e => e.Regwdate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("regwdate");
            entity.Property(e => e.ReligionId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("religion_id");
            entity.Property(e => e.ReservationEndAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("reservation_end_at");
            entity.Property(e => e.ReservationStartAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("reservation_start_at");
            entity.Property(e => e.RetirementDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("retirement_date");
            entity.Property(e => e.RoleId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("role_id");
            entity.Property(e => e.SafetySanitationDepartment)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("safety_sanitation_department");
            entity.Property(e => e.SalarySubJob)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("salary_sub_job");
            entity.Property(e => e.SalaryType)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("salary_type");
            entity.Property(e => e.SchoolId)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("school_id");
            entity.Property(e => e.SeniorityCompany)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("seniority_company");
            entity.Property(e => e.SeniorityWork)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("seniority_work");
            entity.Property(e => e.Sex)
                .HasDefaultValueSql("('1')")
                .HasColumnName("sex");
            entity.Property(e => e.StartSuspendAt)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("start_suspend_at");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("('0')")
                .HasColumnName("status");
            entity.Property(e => e.Stopwdate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("stopwdate");
            entity.Property(e => e.TaxIdentificationNumber)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("tax_identification_number");
            entity.Property(e => e.Taxcode)
                .HasMaxLength(20)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("taxcode");
            entity.Property(e => e.TempAddress)
                .HasMaxLength(200)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("temp_address");
            entity.Property(e => e.TempAddressDistrict)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("temp_address_district");
            entity.Property(e => e.TempAddressProvince)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("temp_address_province");
            entity.Property(e => e.TempAddressWard)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("temp_address_ward");
            entity.Property(e => e.TerminateDate)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("terminate_date");
            entity.Property(e => e.TimeNotUseForInsurance)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("time_not_use_for_insurance");
            entity.Property(e => e.Tinhluongnhuphongban)
                .HasDefaultValueSql("('0')")
                .HasColumnName("tinhluongnhuphongban");
            entity.Property(e => e.Token).HasColumnName("token");
            entity.Property(e => e.UniformShirtSize)
                .HasMaxLength(5)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("uniform_shirt_size");
            entity.Property(e => e.UniformTrousersSize)
                .HasMaxLength(5)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("uniform_trousers_size");
            entity.Property(e => e.UnionId)
                .HasMaxLength(10)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("union_id");
            entity.Property(e => e.Usercode)
                .HasMaxLength(10)
                .HasColumnName("usercode");
            entity.Property(e => e.YearOfBirth)
                .HasDefaultValueSql("(NULL)")
                .HasColumnType("numeric(4, 0)")
                .HasColumnName("year_of_birth");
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
            entity.Property(e => e.UserNo)
                .HasMaxLength(100)
                .HasComment("aa");
        });

        modelBuilder.Entity<ProLaodongChamcongOld>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("pro_laodong_chamcong_old");

            entity.Property(e => e.Ipadress)
                .HasMaxLength(500)
                .HasColumnName("IPAdress");
            entity.Property(e => e.Ngay).HasColumnType("datetime");
            entity.Property(e => e.NgayTao).HasColumnType("datetime");
            entity.Property(e => e.UserNo)
                .HasMaxLength(100)
                .HasComment("aa");
        });

        modelBuilder.Entity<Table1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Table_1");

            entity.Property(e => e.MaSoThue).HasMaxLength(50);
            entity.Property(e => e.SoBhxh)
                .HasMaxLength(50)
                .HasColumnName("SoBHXH");
            entity.Property(e => e.SoTaiKhoan).HasMaxLength(50);
            entity.Property(e => e.SoThe).HasMaxLength(50);
        });

        modelBuilder.Entity<Table2>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Table_2");

            entity.Property(e => e.Cmnd)
                .HasMaxLength(50)
                .HasColumnName("CMND");
            entity.Property(e => e.NgayCap).HasMaxLength(50);
            entity.Property(e => e.SoThe).HasMaxLength(50);
        });
        modelBuilder.Entity<LyDoVangTre>().HasNoKey();
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    public void ChangeTableName(string tableName)
    {
        _dynamicTableName = tableName;
    }

    public async Task<List<LyDoVangTre>> VangTre(string maPB, DateTime date)
    {
        var result = await this.Set<LyDoVangTre>()
            .FromSqlRaw("EXEC ToTruongDangKyVangTre_PhongBan @MaPhongBan = {0}, @TuNgay = {1}, @DenNgay = {2}", maPB, date, date)
            .ToListAsync();

        return result;
    }

    public void CapNhatVangTre(string userCode, DateTime date, string leaveCode, string Note)
    {
        this.Database.ExecuteSqlRaw(
            "exec Update_ToTruongCapNhatLyDoTre @SoThe = {0},@NgayThang = {1},@LeaveCode = {2},@GhiChu = {3}", userCode, date, leaveCode, Note);
    }

    public class LyDoVangTre
    {
        public string SoThe { get; set; }
        public DateTime NgayThang { get; set; }
        public string? HoTen { get; set; }
        public string? LeaveCode { get; set; }
        public DateTime GioVaoChuan { get; set; }
        public DateTime GioRaChuan { get; set; }
        public int VaoTre {  get; set; }
        public int RaSom {  get; set; }
        public string? GhiChu { get; set; }
        public string? TinhTrangXetDuyet {  get; set; }
        public bool DaNopGiay { get; set; }
        public string? LinkGiay { get; set; }
        public int PhongBanId { get; set; }
        public int TangCa {  get; set; }
        public bool IsBaoVe { get; set; }
        public string? MoTa { get; set; }
        public string? ThongTin { get; set; }

    }
}
