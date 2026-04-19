using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApp.API.Entities_HiAndon;

public partial class HiAndonContext : DbContext
{
    public HiAndonContext()
    {
    }

    public HiAndonContext(DbContextOptions<HiAndonContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AndonBox> AndonBoxes { get; set; }

    public virtual DbSet<AndonBoxCongDoan> AndonBoxCongDoans { get; set; }

    public virtual DbSet<AndonBoxDataStatus> AndonBoxDataStatuses { get; set; }

    public virtual DbSet<AndonBoxDatum> AndonBoxData { get; set; }

    public virtual DbSet<AndonBoxLaoDong> AndonBoxLaoDongs { get; set; }

    public virtual DbSet<AndonBoxMapping> AndonBoxMappings { get; set; }

    public virtual DbSet<AndonBoxSoMayThietBi> AndonBoxSoMayThietBis { get; set; }

    public virtual DbSet<AndonNangSuat> AndonNangSuats { get; set; }

    public virtual DbSet<BangTongQuan> BangTongQuans { get; set; }

    public virtual DbSet<BangTongQuanChuyen01> BangTongQuanChuyen01s { get; set; }

    public virtual DbSet<BangTongQuanChuyen02> BangTongQuanChuyen02s { get; set; }

    public virtual DbSet<BangTongQuanChuyen03> BangTongQuanChuyen03s { get; set; }

    public virtual DbSet<BangTongQuanChuyen04> BangTongQuanChuyen04s { get; set; }

    public virtual DbSet<BangTongQuanChuyen05> BangTongQuanChuyen05s { get; set; }

    public virtual DbSet<BangTongQuanChuyen06> BangTongQuanChuyen06s { get; set; }

    public virtual DbSet<BangTongQuanChuyen07> BangTongQuanChuyen07s { get; set; }

    public virtual DbSet<BangTongQuanChuyen08> BangTongQuanChuyen08s { get; set; }

    public virtual DbSet<BangTongQuanChuyen09> BangTongQuanChuyen09s { get; set; }

    public virtual DbSet<BangTongQuanChuyen10> BangTongQuanChuyen10s { get; set; }

    public virtual DbSet<BangTongQuanChuyen1001> BangTongQuanChuyen1001s { get; set; }

    public virtual DbSet<BangTongQuanChuyen11> BangTongQuanChuyen11s { get; set; }

    public virtual DbSet<BangTongQuanChuyen12> BangTongQuanChuyen12s { get; set; }

    public virtual DbSet<BangTongQuanChuyen13> BangTongQuanChuyen13s { get; set; }

    public virtual DbSet<BangTongQuanChuyen14> BangTongQuanChuyen14s { get; set; }

    public virtual DbSet<BangTongQuanChuyen15> BangTongQuanChuyen15s { get; set; }

    public virtual DbSet<BangTongQuanChuyen16> BangTongQuanChuyen16s { get; set; }

    public virtual DbSet<BangTongQuanChuyen17> BangTongQuanChuyen17s { get; set; }

    public virtual DbSet<BangTongQuanChuyen18> BangTongQuanChuyen18s { get; set; }

    public virtual DbSet<BangTongQuanChuyen19> BangTongQuanChuyen19s { get; set; }

    public virtual DbSet<BangTongQuanChuyen20> BangTongQuanChuyen20s { get; set; }

    public virtual DbSet<BangTongQuanChuyen2001> BangTongQuanChuyen2001s { get; set; }

    public virtual DbSet<BangTongQuanChuyen21> BangTongQuanChuyen21s { get; set; }

    public virtual DbSet<BangTongQuanChuyen22> BangTongQuanChuyen22s { get; set; }

    public virtual DbSet<BangTongQuanChuyen23> BangTongQuanChuyen23s { get; set; }

    public virtual DbSet<BangTongQuanChuyen24> BangTongQuanChuyen24s { get; set; }

    public virtual DbSet<BangTongQuanChuyen25> BangTongQuanChuyen25s { get; set; }

    public virtual DbSet<BangTongQuanChuyen26> BangTongQuanChuyen26s { get; set; }

    public virtual DbSet<BangTongQuanChuyen27> BangTongQuanChuyen27s { get; set; }

    public virtual DbSet<BangTongQuanChuyen28> BangTongQuanChuyen28s { get; set; }

    public virtual DbSet<BangTongQuanChuyen29> BangTongQuanChuyen29s { get; set; }

    public virtual DbSet<BangTongQuanChuyen30> BangTongQuanChuyen30s { get; set; }

    public virtual DbSet<BangTongQuanChuyen31> BangTongQuanChuyen31s { get; set; }

    public virtual DbSet<BangTongQuanChuyen32> BangTongQuanChuyen32s { get; set; }

    public virtual DbSet<BangTongQuanChuyen33> BangTongQuanChuyen33s { get; set; }

    public virtual DbSet<BangTongQuanChuyen34> BangTongQuanChuyen34s { get; set; }

    public virtual DbSet<BangTongQuanChuyen35> BangTongQuanChuyen35s { get; set; }

    public virtual DbSet<BangTongQuanChuyen36> BangTongQuanChuyen36s { get; set; }

    public virtual DbSet<BangTongQuanChuyen37> BangTongQuanChuyen37s { get; set; }

    public virtual DbSet<BangTongQuanChuyen38> BangTongQuanChuyen38s { get; set; }

    public virtual DbSet<BangTongQuanChuyen39> BangTongQuanChuyen39s { get; set; }

    public virtual DbSet<BangTongQuanChuyen40> BangTongQuanChuyen40s { get; set; }

    public virtual DbSet<BangTongQuanChuyen62> BangTongQuanChuyen62s { get; set; }

    public virtual DbSet<BangTongQuanNgay> BangTongQuanNgays { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen01> BangTongQuanNgayChuyen01s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen02> BangTongQuanNgayChuyen02s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen03> BangTongQuanNgayChuyen03s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen04> BangTongQuanNgayChuyen04s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen05> BangTongQuanNgayChuyen05s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen06> BangTongQuanNgayChuyen06s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen07> BangTongQuanNgayChuyen07s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen08> BangTongQuanNgayChuyen08s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen09> BangTongQuanNgayChuyen09s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen10> BangTongQuanNgayChuyen10s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen1001> BangTongQuanNgayChuyen1001s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen11> BangTongQuanNgayChuyen11s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen12> BangTongQuanNgayChuyen12s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen13> BangTongQuanNgayChuyen13s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen14> BangTongQuanNgayChuyen14s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen15> BangTongQuanNgayChuyen15s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen16> BangTongQuanNgayChuyen16s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen17> BangTongQuanNgayChuyen17s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen18> BangTongQuanNgayChuyen18s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen19> BangTongQuanNgayChuyen19s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen20> BangTongQuanNgayChuyen20s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen2001> BangTongQuanNgayChuyen2001s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen21> BangTongQuanNgayChuyen21s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen22> BangTongQuanNgayChuyen22s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen23> BangTongQuanNgayChuyen23s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen24> BangTongQuanNgayChuyen24s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen25> BangTongQuanNgayChuyen25s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen26> BangTongQuanNgayChuyen26s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen27> BangTongQuanNgayChuyen27s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen28> BangTongQuanNgayChuyen28s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen29> BangTongQuanNgayChuyen29s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen30> BangTongQuanNgayChuyen30s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen31> BangTongQuanNgayChuyen31s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen32> BangTongQuanNgayChuyen32s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen33> BangTongQuanNgayChuyen33s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen34> BangTongQuanNgayChuyen34s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen35> BangTongQuanNgayChuyen35s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen36> BangTongQuanNgayChuyen36s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen37> BangTongQuanNgayChuyen37s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen38> BangTongQuanNgayChuyen38s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen39> BangTongQuanNgayChuyen39s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen40> BangTongQuanNgayChuyen40s { get; set; }

    public virtual DbSet<BangTongQuanNgayChuyen62> BangTongQuanNgayChuyen62s { get; set; }

    public virtual DbSet<BangTongQuanYamazumi> BangTongQuanYamazumis { get; set; }

    public virtual DbSet<Tam> Tams { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=113.161.232.169,1012;Initial Catalog=HiAndon;User ID=sa;Password=P@ssw0rd; encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AndonBox>(entity =>
        {
            entity.HasKey(e => new { e.TramId, e.Prefix }).HasName("PK__Andon_Bo__F7CD6980A4F0283D");

            entity.ToTable("Andon_Box");

            entity.Property(e => e.Prefix).HasMaxLength(10);
            entity.Property(e => e.SoDoChuyenTram)
                .HasMaxLength(50)
                .HasColumnName("SoDoChuyen_Tram");
            entity.Property(e => e.TenChuyen).HasMaxLength(50);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<AndonBoxCongDoan>(entity =>
        {
            entity.HasKey(e => new { e.TramId, e.Prefix, e.CongDoan, e.SoDoChuyenTram });

            entity.ToTable("Andon_Box_CongDoan");

            entity.Property(e => e.Prefix).HasMaxLength(10);
            entity.Property(e => e.CongDoan).HasMaxLength(50);
            entity.Property(e => e.SoDoChuyenTram)
                .HasMaxLength(50)
                .HasColumnName("SoDoChuyen_Tram");
            entity.Property(e => e.Ngay).HasColumnType("datetime");
        });

        modelBuilder.Entity<AndonBoxDataStatus>(entity =>
        {
            entity.ToTable("Andon_Box_Data_Status");

            entity.Property(e => e.BoxDate)
                .HasColumnType("datetime")
                .HasColumnName("Box_Date");
            entity.Property(e => e.BoxType)
                .HasMaxLength(50)
                .HasColumnName("Box_Type");
            entity.Property(e => e.BoxValue).HasColumnName("Box_Value");
            entity.Property(e => e.BoxXacNhan).HasColumnName("Box_XacNhan");
            entity.Property(e => e.BoxXacNhanDate)
                .HasColumnType("datetime")
                .HasColumnName("Box_XacNhan_Date");
        });

        modelBuilder.Entity<AndonBoxDatum>(entity =>
        {
            entity.ToTable("Andon_Box_Data");

            entity.Property(e => e.BoxDate)
                .HasColumnType("datetime")
                .HasColumnName("Box_Date");
            entity.Property(e => e.BoxType)
                .HasMaxLength(50)
                .HasColumnName("Box_Type");
            entity.Property(e => e.BoxValue).HasColumnName("Box_Value");
        });

        modelBuilder.Entity<AndonBoxLaoDong>(entity =>
        {
            entity.HasKey(e => new { e.TramId, e.Prefix, e.LaoDong, e.SoDoChuyenTram });

            entity.ToTable("Andon_Box_LaoDong");

            entity.Property(e => e.Prefix).HasMaxLength(10);
            entity.Property(e => e.LaoDong).HasMaxLength(50);
            entity.Property(e => e.SoDoChuyenTram)
                .HasMaxLength(50)
                .HasColumnName("SoDoChuyen_Tram");
            entity.Property(e => e.Ngay).HasColumnType("datetime");
        });

        modelBuilder.Entity<AndonBoxMapping>(entity =>
        {
            entity.ToTable("Andon_Box_Mapping");

            entity.Property(e => e.TenDen).HasMaxLength(50);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<AndonBoxSoMayThietBi>(entity =>
        {
            entity.HasKey(e => new { e.TramId, e.Prefix, e.SoMayThietBi, e.SoDoChuyenTram }).HasName("PK_Andon_Box_ThietBi");

            entity.ToTable("Andon_Box_SoMayThietBi");

            entity.Property(e => e.Prefix).HasMaxLength(10);
            entity.Property(e => e.SoMayThietBi).HasMaxLength(50);
            entity.Property(e => e.SoDoChuyenTram)
                .HasMaxLength(50)
                .HasColumnName("SoDoChuyen_Tram");
            entity.Property(e => e.Ngay).HasColumnType("datetime");
        });

        modelBuilder.Entity<AndonNangSuat>(entity =>
        {
            entity.ToTable("Andon_NangSuat");

            entity.Property(e => e.Qty10H).HasColumnName("qty_10_h");
            entity.Property(e => e.Qty11H).HasColumnName("qty_11_h");
            entity.Property(e => e.Qty12H).HasColumnName("qty_12_h");
            entity.Property(e => e.Qty13H).HasColumnName("qty_13_h");
            entity.Property(e => e.Qty14H).HasColumnName("qty_14_h");
            entity.Property(e => e.Qty1H).HasColumnName("qty_1_h");
            entity.Property(e => e.Qty2H).HasColumnName("qty_2_h");
            entity.Property(e => e.Qty3H).HasColumnName("qty_3_h");
            entity.Property(e => e.Qty4H).HasColumnName("qty_4_h");
            entity.Property(e => e.Qty5H).HasColumnName("qty_5_h");
            entity.Property(e => e.Qty6H).HasColumnName("qty_6_h");
            entity.Property(e => e.Qty7H).HasColumnName("qty_7_h");
            entity.Property(e => e.Qty8H).HasColumnName("qty_8_h");
            entity.Property(e => e.Qty9H).HasColumnName("qty_9_h");
            entity.Property(e => e.Stttram).HasColumnName("STTTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuan>(entity =>
        {
            entity.ToTable("Bang_Tong_Quan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Stttram).HasColumnName("STTTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen01>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC0728B5BB74");

            entity.ToTable("Bang_Tong_Quan_Chuyen_01");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Stttram).HasColumnName("STTTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen02>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07E62963CD");

            entity.ToTable("Bang_Tong_Quan_Chuyen_02");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen03>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07902D87EA");

            entity.ToTable("Bang_Tong_Quan_Chuyen_03");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen04>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07BBFC1A61");

            entity.ToTable("Bang_Tong_Quan_Chuyen_04");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen05>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07A0EFF82F");

            entity.ToTable("Bang_Tong_Quan_Chuyen_05");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen06>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC0767AE7385");

            entity.ToTable("Bang_Tong_Quan_Chuyen_06");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen07>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07EBBC089B");

            entity.ToTable("Bang_Tong_Quan_Chuyen_07");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen08>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07459EAE32");

            entity.ToTable("Bang_Tong_Quan_Chuyen_08");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Stttram).HasColumnName("STTTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen09>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC0745A8164F");

            entity.ToTable("Bang_Tong_Quan_Chuyen_09");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen10>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07EB06EF0F");

            entity.ToTable("Bang_Tong_Quan_Chuyen_10");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen1001>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07EC84C15F");

            entity.ToTable("Bang_Tong_Quan_Chuyen_1001");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen11>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC070CC4FA14");

            entity.ToTable("Bang_Tong_Quan_Chuyen_11");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen12>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07F7756C32");

            entity.ToTable("Bang_Tong_Quan_Chuyen_12");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen13>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07CC89C1F4");

            entity.ToTable("Bang_Tong_Quan_Chuyen_13");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen14>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC075F5D48D7");

            entity.ToTable("Bang_Tong_Quan_Chuyen_14");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen15>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07AA186039");

            entity.ToTable("Bang_Tong_Quan_Chuyen_15");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen16>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07FFECB80D");

            entity.ToTable("Bang_Tong_Quan_Chuyen_16");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen17>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC079F1F8C2A");

            entity.ToTable("Bang_Tong_Quan_Chuyen_17");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen18>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC074D696AD9");

            entity.ToTable("Bang_Tong_Quan_Chuyen_18");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen19>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07EA6B7965");

            entity.ToTable("Bang_Tong_Quan_Chuyen_19");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen20>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC0733E09816");

            entity.ToTable("Bang_Tong_Quan_Chuyen_20");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen2001>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07302BDBAE");

            entity.ToTable("Bang_Tong_Quan_Chuyen_2001");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Stttram).HasColumnName("STTTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen21>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07014EB84B");

            entity.ToTable("Bang_Tong_Quan_Chuyen_21");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen22>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07B792DFF1");

            entity.ToTable("Bang_Tong_Quan_Chuyen_22");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen23>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC078D7E2DB0");

            entity.ToTable("Bang_Tong_Quan_Chuyen_23");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen24>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC0736AA9A81");

            entity.ToTable("Bang_Tong_Quan_Chuyen_24");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen25>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07CAAAA038");

            entity.ToTable("Bang_Tong_Quan_Chuyen_25");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen26>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC0734B1DF17");

            entity.ToTable("Bang_Tong_Quan_Chuyen_26");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen27>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07D88E90B5");

            entity.ToTable("Bang_Tong_Quan_Chuyen_27");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen28>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC079EBD152B");

            entity.ToTable("Bang_Tong_Quan_Chuyen_28");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen29>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC0771B3F063");

            entity.ToTable("Bang_Tong_Quan_Chuyen_29");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen30>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07B63349C4");

            entity.ToTable("Bang_Tong_Quan_Chuyen_30");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Stttram).HasColumnName("STTTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen31>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07D52ED25A");

            entity.ToTable("Bang_Tong_Quan_Chuyen_31");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen32>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC0783C71A2B");

            entity.ToTable("Bang_Tong_Quan_Chuyen_32");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen33>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07E8219B71");

            entity.ToTable("Bang_Tong_Quan_Chuyen_33");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen34>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07AF782108");

            entity.ToTable("Bang_Tong_Quan_Chuyen_34");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen35>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC0773975943");

            entity.ToTable("Bang_Tong_Quan_Chuyen_35");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen36>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07B337DCD5");

            entity.ToTable("Bang_Tong_Quan_Chuyen_36");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen37>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC0725FF5AC7");

            entity.ToTable("Bang_Tong_Quan_Chuyen_37");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen38>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC0795D79D20");

            entity.ToTable("Bang_Tong_Quan_Chuyen_38");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen39>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07974B04C6");

            entity.ToTable("Bang_Tong_Quan_Chuyen_39");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen40>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07ED184E29");

            entity.ToTable("Bang_Tong_Quan_Chuyen_40");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanChuyen62>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bang_Ton__3214EC07D1361B9C");

            entity.ToTable("Bang_Tong_Quan_Chuyen_62");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.GioCapNhatNs)
                .HasColumnType("datetime")
                .HasColumnName("GioCapNhatNS");
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenCongDoan).HasMaxLength(250);
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgay>(entity =>
        {
            entity.HasKey(e => new { e.TramId, e.NgayCapNhat });

            entity.ToTable("Bang_Tong_Quan_Ngay");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Stttram).HasColumnName("STTTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen01>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_01");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_01");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen02>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_02");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_02");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen03>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_03");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_03");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen04>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_04");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_04");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen05>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_05");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_05");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen06>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_06");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_06");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen07>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_07");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_07");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen08>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_08");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_08");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Stttram).HasColumnName("STTTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen09>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_09");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_09");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen10>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_10");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_10");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen1001>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_1001");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_1001");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen11>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_11");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_11");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen12>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_12");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_12");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen13>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_13");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_13");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen14>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_14");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_14");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen15>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_15");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_15");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen16>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_16");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_16");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen17>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_17");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_17");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen18>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_18");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_18");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen19>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_19");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_19");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen20>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_20");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_20");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen2001>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_2001");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_2001");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Stttram).HasColumnName("STTTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen21>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_21");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_21");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen22>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_22");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_22");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen23>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_23");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_23");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen24>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_24");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_24");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen25>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_25");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_25");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen26>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_26");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_26");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen27>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_27");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_27");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen28>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_28");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_28");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen29>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_29");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_29");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen30>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_30");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_30");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Stttram).HasColumnName("STTTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen31>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_31");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_31");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen32>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_32");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_32");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen33>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_33");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_33");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen34>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_34");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_34");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen35>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_35");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_35");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen36>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_36");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_36");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen37>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_37");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_37");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen38>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_38");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_38");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen39>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_39");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_39");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen40>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_40");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_40");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanNgayChuyen62>(entity =>
        {
            entity.HasKey(e => new { e.NgayCapNhat, e.TramId }).HasName("PK_BTQ_CHUYEN_Chuyen_62");

            entity.ToTable("Bang_Tong_Quan_Ngay_Chuyen_62");

            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.Sttram).HasColumnName("STTram");
            entity.Property(e => e.TenTram).HasMaxLength(50);
        });

        modelBuilder.Entity<BangTongQuanYamazumi>(entity =>
        {
            entity.ToTable("Bang_Tong_Quan_Yamazumi");

            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TenTram).HasMaxLength(50);
            entity.Property(e => e.TtgtkMucTieu).HasColumnName("TTGTK_MucTieu");
            entity.Property(e => e.TtgtkThucHien).HasColumnName("TTGTK_ThucHien");
        });

        modelBuilder.Entity<Tam>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Tam");

            entity.Property(e => e.TramCu).HasMaxLength(50);
            entity.Property(e => e.TramMoi).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
