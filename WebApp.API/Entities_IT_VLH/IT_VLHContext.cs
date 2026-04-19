using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApp.API.Entities_IT_VLH;

public partial class IT_VLHContext : DbContext
{
    public IT_VLHContext()
    {
    }

    public IT_VLHContext(DbContextOptions<IT_VLHContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TheTu> TheTus { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Data Source=113.161.232.169,1012;Initial Catalog=IT_VLH;User ID=sa;Password=P@ssw0rd; encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TheTu>(entity =>
        {
            entity.HasKey(e => e.MaNv).HasName("PK_TheTu_1");

            entity.ToTable("TheTu");

            entity.HasIndex(e => e.MaTheTu, "UC_MaTheTu").IsUnique();

            entity.HasIndex(e => e.MaNv, "UQ_MaNV").IsUnique();

            entity.Property(e => e.MaNv)
                .HasMaxLength(50)
                .HasColumnName("MaNV");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.MaTheTu).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
