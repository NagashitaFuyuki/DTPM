using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DTPM.Models;

public partial class DtpmContext : DbContext
{
    public DtpmContext()
    {
    }

    public DtpmContext(DbContextOptions<DtpmContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Case> Cases { get; set; }

    public virtual DbSet<Cooler> Coolers { get; set; }

    public virtual DbSet<Cpu> Cpus { get; set; }

    public virtual DbSet<Ctdon> Ctdons { get; set; }

    public virtual DbSet<Ctgiohang> Ctgiohangs { get; set; }

    public virtual DbSet<Cthd> Cthds { get; set; }

    public virtual DbSet<CthdSpcuthe> CthdSpcuthes { get; set; }

    public virtual DbSet<Ctpnk> Ctpnks { get; set; }

    public virtual DbSet<Datrung> Datrungs { get; set; }

    public virtual DbSet<Don> Dons { get; set; }

    public virtual DbSet<Fan> Fans { get; set; }

    public virtual DbSet<Giohang> Giohangs { get; set; }

    public virtual DbSet<Gpu> Gpus { get; set; }

    public virtual DbSet<Hd> Hds { get; set; }

    public virtual DbSet<Hdd> Hdds { get; set; }

    public virtual DbSet<Linhkien> Linhkiens { get; set; }

    public virtual DbSet<Loaidt> Loaidts { get; set; }

    public virtual DbSet<Loaisp> Loaisps { get; set; }

    public virtual DbSet<Main> Mains { get; set; }

    public virtual DbSet<Pccauhinh> Pccauhinhs { get; set; }

    public virtual DbSet<Pnk> Pnks { get; set; }

    public virtual DbSet<Psu> Psus { get; set; }

    public virtual DbSet<Ram> Rams { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Sp> Sps { get; set; }

    public virtual DbSet<Spcuthe> Spcuthes { get; set; }

    public virtual DbSet<Spdt> Spdts { get; set; }

    public virtual DbSet<Ssd> Ssds { get; set; }

    public virtual DbSet<Thieu> Thieus { get; set; }

    public virtual DbSet<Tkhoan> Tkhoans { get; set; }

    public virtual DbSet<VwDoanhThuNgay> VwDoanhThuNgays { get; set; }

    public virtual DbSet<VwDoanhThuThang> VwDoanhThuThangs { get; set; }

    public virtual DbSet<VwPccauHinh> VwPccauHinhs { get; set; }

    public virtual DbSet<VwSanPhamBanChay> VwSanPhamBanChays { get; set; }

    public virtual DbSet<VwTonKho> VwTonKhos { get; set; }

    public virtual DbSet<Yeuthich> Yeuthiches { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=FUYUKI;Initial Catalog=DTPM;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Vietnamese_CI_AS");

        modelBuilder.Entity<Case>(entity =>
        {
            entity.ToTable("CASE");

            entity.HasIndex(e => new { e.KichThuoc, e.MauSac, e.GputoiDa, e.PhienBan }, "UQ_CASE_Model").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.GputoiDa).HasColumnName("GPUToiDa");
            entity.Property(e => e.KichThuoc)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MauSac).HasMaxLength(30);
            entity.Property(e => e.PhienBan).HasMaxLength(100);

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Case)
                .HasForeignKey<Case>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CASE_LINHKIEN");
        });

        modelBuilder.Entity<Cooler>(entity =>
        {
            entity.ToTable("COOLER");

            entity.HasIndex(e => new { e.Loai, e.KichThuoc, e.SocketHoTro, e.PhienBan }, "UQ_COOLER_Model").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Loai).HasMaxLength(10);
            entity.Property(e => e.PhienBan).HasMaxLength(100);
            entity.Property(e => e.SocketHoTro)
                .HasMaxLength(60)
                .IsUnicode(false);

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Cooler)
                .HasForeignKey<Cooler>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_COOLER_LINHKIEN");
        });

        modelBuilder.Entity<Cpu>(entity =>
        {
            entity.ToTable("CPU");

            entity.HasIndex(e => new { e.DongChip, e.Gen, e.ModelSo, e.HauTo }, "UQ_CPU_Model").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.DongChip).HasMaxLength(30);
            entity.Property(e => e.HauTo).HasMaxLength(10);
            entity.Property(e => e.ModelSo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Socket)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Tdp).HasColumnName("TDP");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Cpu)
                .HasForeignKey<Cpu>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CPU_LINHKIEN");
        });

        modelBuilder.Entity<Ctdon>(entity =>
        {
            entity.ToTable("CTDON");

            entity.HasIndex(e => new { e.IdDon, e.IdPccauhinh }, "UQ_CTDON_DON_PC")
                .IsUnique()
                .HasFilter("([ID_PCCAUHINH] IS NOT NULL)");

            entity.HasIndex(e => new { e.IdDon, e.IdSp }, "UQ_CTDON_DON_SP")
                .IsUnique()
                .HasFilter("([ID_SP] IS NOT NULL)");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Gia).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.IdDon).HasColumnName("ID_DON");
            entity.Property(e => e.IdPccauhinh).HasColumnName("ID_PCCAUHINH");
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");

            entity.HasOne(d => d.IdDonNavigation).WithMany(p => p.Ctdons)
                .HasForeignKey(d => d.IdDon)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTDON_DON");

            entity.HasOne(d => d.IdPccauhinhNavigation).WithMany(p => p.Ctdons)
                .HasForeignKey(d => d.IdPccauhinh)
                .HasConstraintName("FK_CTDON_PC");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.Ctdons)
                .HasForeignKey(d => d.IdSp)
                .HasConstraintName("FK_CTDON_SP");
        });

        modelBuilder.Entity<Ctgiohang>(entity =>
        {
            entity.ToTable("CTGIOHANG");

            entity.HasIndex(e => new { e.IdGiohang, e.IdPccauhinh }, "UQ_CTGIOHANG_PC")
                .IsUnique()
                .HasFilter("([ID_PCCAUHINH] IS NOT NULL)");

            entity.HasIndex(e => new { e.IdGiohang, e.IdSp }, "UQ_CTGIOHANG_SP")
                .IsUnique()
                .HasFilter("([ID_SP] IS NOT NULL)");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdGiohang).HasColumnName("ID_GIOHANG");
            entity.Property(e => e.IdPccauhinh).HasColumnName("ID_PCCAUHINH");
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");
            entity.Property(e => e.Soluong).HasDefaultValue(1, "DF_CTGIOHANG_SL");

            entity.HasOne(d => d.IdGiohangNavigation).WithMany(p => p.Ctgiohangs)
                .HasForeignKey(d => d.IdGiohang)
                .HasConstraintName("FK_CTGIOHANG_GH");

            entity.HasOne(d => d.IdPccauhinhNavigation).WithMany(p => p.Ctgiohangs)
                .HasForeignKey(d => d.IdPccauhinh)
                .HasConstraintName("FK_CTGIOHANG_PC");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.Ctgiohangs)
                .HasForeignKey(d => d.IdSp)
                .HasConstraintName("FK_CTGIOHANG_SP");
        });

        modelBuilder.Entity<Cthd>(entity =>
        {
            entity.ToTable("CTHD", tb => tb.HasTrigger("trg_CTHD_XuatKho"));

            entity.HasIndex(e => new { e.IdHd, e.IdPccauhinh }, "UQ_CTHD_HD_PC")
                .IsUnique()
                .HasFilter("([ID_PCCAUHINH] IS NOT NULL)");

            entity.HasIndex(e => new { e.IdHd, e.IdSp, e.SerialN }, "UQ_CTHD_HD_SP")
                .IsUnique()
                .HasFilter("([ID_SP] IS NOT NULL)");

            entity.HasIndex(e => e.SerialN, "UQ_CTHD_Serial")
                .IsUnique()
                .HasFilter("([SerialN] IS NOT NULL)");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Gia).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.IdHd).HasColumnName("ID_HD");
            entity.Property(e => e.IdPccauhinh).HasColumnName("ID_PCCAUHINH");
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");
            entity.Property(e => e.SerialN)
                .HasMaxLength(60)
                .IsUnicode(false);

            entity.HasOne(d => d.IdHdNavigation).WithMany(p => p.Cthds)
                .HasForeignKey(d => d.IdHd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHD_HD");

            entity.HasOne(d => d.IdPccauhinhNavigation).WithMany(p => p.Cthds)
                .HasForeignKey(d => d.IdPccauhinh)
                .HasConstraintName("FK_CTHD_PC");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.Cthds)
                .HasForeignKey(d => d.IdSp)
                .HasConstraintName("FK_CTHD_SP");

            entity.HasOne(d => d.SerialNNavigation).WithOne(p => p.Cthd)
                .HasPrincipalKey<Spcuthe>(p => p.SerialN)
                .HasForeignKey<Cthd>(d => d.SerialN)
                .HasConstraintName("FK_CTHD_Serial");
        });

        modelBuilder.Entity<CthdSpcuthe>(entity =>
        {
            entity.HasKey(e => new { e.IdCthd, e.SerialN });

            entity.ToTable("CTHD_SPCUTHE");

            entity.HasIndex(e => e.SerialN, "UQ_CTHD_SPCUTHE_Serial").IsUnique();

            entity.Property(e => e.IdCthd).HasColumnName("ID_CTHD");
            entity.Property(e => e.SerialN)
                .HasMaxLength(60)
                .IsUnicode(false);

            entity.HasOne(d => d.IdCthdNavigation).WithMany(p => p.CthdSpcuthes)
                .HasForeignKey(d => d.IdCthd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHD_SPCUTHE_CTHD");

            entity.HasOne(d => d.SerialNNavigation).WithOne(p => p.CthdSpcuthe)
                .HasPrincipalKey<Spcuthe>(p => p.SerialN)
                .HasForeignKey<CthdSpcuthe>(d => d.SerialN)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTHD_SPCUTHE_SERIAL");
        });

        modelBuilder.Entity<Ctpnk>(entity =>
        {
            entity.ToTable("CTPNK");

            entity.HasIndex(e => new { e.IdPnk, e.IdSp }, "UQ_CTPNK_PNK_SP").IsUnique();

            entity.HasIndex(e => e.SerialN, "UQ_CTPNK_Serial").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Gia).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.IdPnk).HasColumnName("ID_PNK");
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");
            entity.Property(e => e.SerialN)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdPnkNavigation).WithMany(p => p.Ctpnks)
                .HasForeignKey(d => d.IdPnk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTPNK_PNK");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.Ctpnks)
                .HasForeignKey(d => d.IdSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTPNK_SP");
        });

        modelBuilder.Entity<Datrung>(entity =>
        {
            entity.ToTable("DATRUNG");

            entity.HasIndex(e => new { e.IdLdt, e.Name }, "UQ_DATRUNG_Name").IsUnique();

            entity.HasIndex(e => new { e.IdLdt, e.Stt }, "UQ_DATRUNG_STT").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GiaTri)
                .HasMaxLength(50)
                .HasColumnName("Gia_tri");
            entity.Property(e => e.IdLdt).HasColumnName("ID_LDT");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Stt).HasColumnName("STT");

            entity.HasOne(d => d.IdLdtNavigation).WithMany(p => p.Datrungs)
                .HasForeignKey(d => d.IdLdt)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DATRUNG_LOAIDT");
        });

        modelBuilder.Entity<Don>(entity =>
        {
            entity.ToTable("DON");

            entity.HasIndex(e => e.MaDon, "UQ_DON_Ma").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdTkhoan).HasColumnName("ID_TKHOAN");
            entity.Property(e => e.MaDon)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NgayGio)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_DON_Ngay")
                .HasColumnName("Ngay_gio");
            entity.Property(e => e.PhuongThucTt)
                .HasMaxLength(20)
                .HasDefaultValue("COD", "DF_DON_PTTT")
                .HasColumnName("PhuongThucTT");
            entity.Property(e => e.DiaChiGiaoHang).HasMaxLength(500);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Chờ xác nhận", "DF_DON_TT")
                .HasColumnName("Trang_thai");

            entity.HasOne(d => d.IdTkhoanNavigation).WithMany(p => p.Dons)
                .HasForeignKey(d => d.IdTkhoan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DON_TKHOAN");
        });

        modelBuilder.Entity<Fan>(entity =>
        {
            entity.ToTable("FAN");

            entity.HasIndex(e => new { e.KichThuoc, e.SoLuong, e.CoLed, e.PhienBan }, "UQ_FAN_Model").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.CoLed).HasColumnName("CoLED");
            entity.Property(e => e.PhienBan).HasMaxLength(100);

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Fan)
                .HasForeignKey<Fan>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FAN_LINHKIEN");
        });

        modelBuilder.Entity<Giohang>(entity =>
        {
            entity.ToTable("GIOHANG");

            entity.HasIndex(e => e.IdTkhoan, "UQ_GIOHANG_TK").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdTkhoan).HasColumnName("ID_TKHOAN");
            entity.Property(e => e.NgayCapNhat)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_GIOHANG_Ngay")
                .HasColumnName("Ngay_cap_nhat");

            entity.HasOne(d => d.IdTkhoanNavigation).WithOne(p => p.Giohang)
                .HasForeignKey<Giohang>(d => d.IdTkhoan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GIOHANG_TK");
        });

        modelBuilder.Entity<Gpu>(entity =>
        {
            entity.ToTable("GPU");

            entity.HasIndex(e => new { e.HangChip, e.Series, e.HauTo, e.Vram, e.PhienBan }, "UQ_GPU_Model").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.ChuanBoNho)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CongSuatTdp).HasColumnName("CongSuatTDP");
            entity.Property(e => e.HangChip).HasMaxLength(10);
            entity.Property(e => e.HauTo).HasMaxLength(10);
            entity.Property(e => e.PhienBan).HasMaxLength(100);
            entity.Property(e => e.Series).HasMaxLength(30);
            entity.Property(e => e.Vram).HasColumnName("VRAM");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Gpu)
                .HasForeignKey<Gpu>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GPU_LINHKIEN");
        });

        modelBuilder.Entity<Hd>(entity =>
        {
            entity.ToTable("HD");

            entity.HasIndex(e => e.IdDon, "UQ_HD_DON")
                .IsUnique()
                .HasFilter("([ID_DON] IS NOT NULL)");

            entity.HasIndex(e => e.SoHd, "UQ_HD_So").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdDon).HasColumnName("ID_DON");
            entity.Property(e => e.IdTkhoan).HasColumnName("ID_TKHOAN");
            entity.Property(e => e.NgayLap)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_HD_Ngay")
                .HasColumnName("Ngay_lap");
            entity.Property(e => e.SoHd)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SoHD");
            entity.Property(e => e.TongTien)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Tong_tien");

            entity.HasOne(d => d.IdDonNavigation).WithOne(p => p.Hd)
                .HasForeignKey<Hd>(d => d.IdDon)
                .HasConstraintName("FK_HD_DON");

            entity.HasOne(d => d.IdTkhoanNavigation).WithMany(p => p.Hds)
                .HasForeignKey(d => d.IdTkhoan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HD_TKHOAN");
        });

        modelBuilder.Entity<Hdd>(entity =>
        {
            entity.ToTable("HDD");

            entity.HasIndex(e => new { e.DungLuong, e.TocDoQuay, e.PhienBan }, "UQ_HDD_Model").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.PhienBan).HasMaxLength(100);

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Hdd)
                .HasForeignKey<Hdd>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HDD_LINHKIEN");
        });

        modelBuilder.Entity<Linhkien>(entity =>
        {
            entity.ToTable("LINHKIEN");

            entity.HasIndex(e => e.MaLk, "UQ_LINHKIEN_Ma").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.HangSx)
                .HasMaxLength(100)
                .HasColumnName("HangSX");
            entity.Property(e => e.MaLk)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MaLK");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Linhkien)
                .HasForeignKey<Linhkien>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LINHKIEN_SP");
        });

        modelBuilder.Entity<Loaidt>(entity =>
        {
            entity.ToTable("LOAIDT");

            entity.HasIndex(e => e.Name, "UQ_LOAIDT_Name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Loaisp>(entity =>
        {
            entity.ToTable("LOAISP");

            entity.HasIndex(e => e.Name, "UQ_LOAISP_Name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Main>(entity =>
        {
            entity.ToTable("MAIN");

            entity.HasIndex(e => new { e.Chipset, e.Socket, e.KichThuoc, e.LoaiRam, e.PhienBan }, "UQ_MAIN_Model").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Chipset)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.KichThuoc)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.LoaiRam)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("LoaiRAM");
            entity.Property(e => e.PhienBan).HasMaxLength(100);
            entity.Property(e => e.Socket)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Main)
                .HasForeignKey<Main>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MAIN_LINHKIEN");
        });

        modelBuilder.Entity<Pccauhinh>(entity =>
        {
            entity.ToTable("PCCAUHINH", tb => tb.HasTrigger("trg_PCCAUHINH_Auto"));

            entity.HasIndex(e => e.MaPc, "UQ_PCCAUHINH_Ma").IsUnique();

            entity.HasIndex(e => e.Name, "UQ_PCCAUHINH_Name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdCase).HasColumnName("ID_CASE");
            entity.Property(e => e.IdCooler).HasColumnName("ID_COOLER");
            entity.Property(e => e.IdCpu).HasColumnName("ID_CPU");
            entity.Property(e => e.IdFan).HasColumnName("ID_FAN");
            entity.Property(e => e.IdGpu).HasColumnName("ID_GPU");
            entity.Property(e => e.IdHdd).HasColumnName("ID_HDD");
            entity.Property(e => e.IdMain).HasColumnName("ID_MAIN");
            entity.Property(e => e.IdPsu).HasColumnName("ID_PSU");
            entity.Property(e => e.IdRam).HasColumnName("ID_RAM");
            entity.Property(e => e.IdSsd).HasColumnName("ID_SSD");
            entity.Property(e => e.IdThieu).HasColumnName("ID_THIEU");
            entity.Property(e => e.IdTkhoan).HasColumnName("ID_TKHOAN");
            entity.Property(e => e.MaPc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MaPC");
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.NgayTao)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_PC_Ngay")
                .HasColumnName("Ngay_tao");
            entity.Property(e => e.TongTien)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Tong_tien");

            entity.HasOne(d => d.IdCaseNavigation).WithMany(p => p.Pccauhinhs)
                .HasForeignKey(d => d.IdCase)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PC_CASE");

            entity.HasOne(d => d.IdCoolerNavigation).WithMany(p => p.Pccauhinhs)
                .HasForeignKey(d => d.IdCooler)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PC_COOLER");

            entity.HasOne(d => d.IdCpuNavigation).WithMany(p => p.Pccauhinhs)
                .HasForeignKey(d => d.IdCpu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PC_CPU");

            entity.HasOne(d => d.IdFanNavigation).WithMany(p => p.Pccauhinhs)
                .HasForeignKey(d => d.IdFan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PC_FAN");

            entity.HasOne(d => d.IdGpuNavigation).WithMany(p => p.Pccauhinhs)
                .HasForeignKey(d => d.IdGpu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PC_GPU");

            entity.HasOne(d => d.IdHddNavigation).WithMany(p => p.Pccauhinhs)
                .HasForeignKey(d => d.IdHdd)
                .HasConstraintName("FK_PC_HDD");

            entity.HasOne(d => d.IdMainNavigation).WithMany(p => p.Pccauhinhs)
                .HasForeignKey(d => d.IdMain)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PC_MAIN");

            entity.HasOne(d => d.IdPsuNavigation).WithMany(p => p.Pccauhinhs)
                .HasForeignKey(d => d.IdPsu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PC_PSU");

            entity.HasOne(d => d.IdRamNavigation).WithMany(p => p.Pccauhinhs)
                .HasForeignKey(d => d.IdRam)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PC_RAM");

            entity.HasOne(d => d.IdSsdNavigation).WithMany(p => p.Pccauhinhs)
                .HasForeignKey(d => d.IdSsd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PC_SSD");

            entity.HasOne(d => d.IdThieuNavigation).WithMany(p => p.Pccauhinhs)
                .HasForeignKey(d => d.IdThieu)
                .HasConstraintName("FK_PC_THIEU");

            entity.HasOne(d => d.IdTkhoanNavigation).WithMany(p => p.Pccauhinhs)
                .HasForeignKey(d => d.IdTkhoan)
                .HasConstraintName("FK_PC_TKHOAN");
        });

        modelBuilder.Entity<Pnk>(entity =>
        {
            entity.ToTable("PNK");

            entity.HasIndex(e => e.MaPnk, "UQ_PNK_Ma").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdTkhoan).HasColumnName("ID_TKHOAN");
            entity.Property(e => e.MaPnk)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MaPNK");
            entity.Property(e => e.NgayNhap).HasColumnName("Ngay_nhap");

            entity.HasOne(d => d.IdTkhoanNavigation).WithMany(p => p.Pnks)
                .HasForeignKey(d => d.IdTkhoan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PNK_TKHOAN");
        });

        modelBuilder.Entity<Psu>(entity =>
        {
            entity.ToTable("PSU");

            entity.HasIndex(e => new { e.CongSuat, e.ChungNhan, e.Modular, e.PhienBan }, "UQ_PSU_Model").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.ChungNhan).HasMaxLength(30);
            entity.Property(e => e.PhienBan).HasMaxLength(100);

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Psu)
                .HasForeignKey<Psu>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PSU_LINHKIEN");
        });

        modelBuilder.Entity<Ram>(entity =>
        {
            entity.ToTable("RAM");

            entity.HasIndex(e => new { e.Loai, e.DungLuong, e.Bus, e.SoThanh, e.PhienBan }, "UQ_RAM_Model").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Loai)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PhienBan).HasMaxLength(100);

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Ram)
                .HasForeignKey<Ram>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RAM_LINHKIEN");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.ToTable("REVIEW", tb => tb.HasTrigger("trg_REVIEW_KiemTraDaMua"));

            entity.HasIndex(e => new { e.IdTkhoan, e.IdSp }, "UQ_REVIEW_TK_SP").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Danhgia).HasMaxLength(1000);
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");
            entity.Property(e => e.IdTkhoan).HasColumnName("ID_TKHOAN");
            entity.Property(e => e.Ngay)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_REVIEW_Ngay");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.IdSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REVIEW_SP");

            entity.HasOne(d => d.IdTkhoanNavigation).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.IdTkhoan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_REVIEW_TKHOAN");
        });

        modelBuilder.Entity<Sp>(entity =>
        {
            entity.ToTable("SP", tb => tb.HasTrigger("trg_SP_CapNhatGiaPC"));

            entity.HasIndex(e => e.MaSp, "UQ_SP_MaSP").IsUnique();

            entity.HasIndex(e => e.Name, "UQ_SP_Name").IsUnique();

            entity.HasIndex(e => e.Url, "UQ_SP_Url").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GiaBan)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Gia_ban");
            entity.Property(e => e.IdBrand).HasColumnName("ID_Brand");
            entity.Property(e => e.IdLoaiSp).HasColumnName("ID_LoaiSP");
            entity.Property(e => e.MaSp)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MaSP");
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.TgBh)
                .HasDefaultValue(12, "DF_SP_TGBH")
                .HasColumnName("TG_BH");
            entity.Property(e => e.Url)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.IdBrandNavigation).WithMany(p => p.Sps)
                .HasForeignKey(d => d.IdBrand)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SP_THIEU");

            entity.HasOne(d => d.IdLoaiSpNavigation).WithMany(p => p.Sps)
                .HasForeignKey(d => d.IdLoaiSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SP_LOAISP");
        });

        modelBuilder.Entity<Spcuthe>(entity =>
        {
            entity.ToTable("SPCUTHE", tb => tb.HasTrigger("trg_SPCUTHE_CapNhatTonKho"));

            entity.HasIndex(e => e.SerialN, "UQ_SPCUTHE_Serial").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdCtpnk).HasColumnName("ID_CTPNK");
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");
            entity.Property(e => e.NgayMua).HasColumnName("Ngay_mua");
            entity.Property(e => e.SerialN)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("TonKho", "DF_SPCUTHE_TT")
                .HasColumnName("Trang_thai");

            entity.HasOne(d => d.IdCtpnkNavigation).WithMany(p => p.Spcuthes)
                .HasForeignKey(d => d.IdCtpnk)
                .HasConstraintName("FK_SPCUTHE_CTPNK");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.Spcuthes)
                .HasForeignKey(d => d.IdSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SPCUTHE_SP");
        });

        modelBuilder.Entity<Spdt>(entity =>
        {
            entity.ToTable("SPDT");

            entity.HasIndex(e => new { e.IdSp, e.IdDt }, "UQ_SPDT").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdDt).HasColumnName("ID_DT");
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");
            entity.Property(e => e.Note).HasMaxLength(200);

            entity.HasOne(d => d.IdDtNavigation).WithMany(p => p.Spdts)
                .HasForeignKey(d => d.IdDt)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SPDT_DATRUNG");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.Spdts)
                .HasForeignKey(d => d.IdSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SPDT_SP");
        });

        modelBuilder.Entity<Ssd>(entity =>
        {
            entity.ToTable("SSD");

            entity.HasIndex(e => new { e.Loai, e.DungLuong, e.TocDoDoc, e.PhienBan }, "UQ_SSD_Model").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Loai).HasMaxLength(20);
            entity.Property(e => e.PhienBan).HasMaxLength(100);

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Ssd)
                .HasForeignKey<Ssd>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SSD_LINHKIEN");
        });

        modelBuilder.Entity<Thieu>(entity =>
        {
            entity.ToTable("THIEU");

            entity.HasIndex(e => e.Name, "UQ_THIEU_Name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.LoaiTh)
                .HasMaxLength(20)
                .HasDefaultValue("LINHKIEN", "DF_THIEU_LoaiTH")
                .HasColumnName("LoaiTH");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Tkhoan>(entity =>
        {
            entity.ToTable("TKHOAN");

            entity.HasIndex(e => e.Username, "UQ_TKHOAN_Username").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.LoaiTk)
                .HasMaxLength(20)
                .HasColumnName("LoaiTK");
            entity.Property(e => e.Password)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwDoanhThuNgay>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DoanhThuNgay");

            entity.Property(e => e.DoanhThu).HasColumnType("decimal(38, 0)");
        });

        modelBuilder.Entity<VwDoanhThuThang>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DoanhThuThang");

            entity.Property(e => e.DoanhThu).HasColumnType("decimal(38, 0)");
        });

        modelBuilder.Entity<VwPccauHinh>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_PCCauHinh");

            entity.Property(e => e.Cpu)
                .HasMaxLength(200)
                .HasColumnName("CPU");
            entity.Property(e => e.Gpu)
                .HasMaxLength(200)
                .HasColumnName("GPU");
            entity.Property(e => e.Hdd)
                .HasMaxLength(200)
                .HasColumnName("HDD");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaPc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MaPC");
            entity.Property(e => e.Mainboard).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Nguon).HasMaxLength(200);
            entity.Property(e => e.Quat).HasMaxLength(200);
            entity.Property(e => e.Ram)
                .HasMaxLength(200)
                .HasColumnName("RAM");
            entity.Property(e => e.Ssd)
                .HasMaxLength(200)
                .HasColumnName("SSD");
            entity.Property(e => e.TanNhiet).HasMaxLength(200);
            entity.Property(e => e.ThuongHieu).HasMaxLength(100);
            entity.Property(e => e.TongTien)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Tong_tien");
            entity.Property(e => e.VoCase).HasMaxLength(200);
        });

        modelBuilder.Entity<VwSanPhamBanChay>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_SanPhamBanChay");

            entity.Property(e => e.DoanhThuQuyDoi).HasColumnType("decimal(38, 0)");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaSp)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MaSP");
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<VwTonKho>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_TonKho");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaSp)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MaSP");
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<Yeuthich>(entity =>
        {
            entity.ToTable("YEUTHICH");

            entity.HasIndex(e => new { e.IdTkhoan, e.IdSp }, "UQ_YEUTHICH_TK_SP").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");
            entity.Property(e => e.IdTkhoan).HasColumnName("ID_TKHOAN");
            entity.Property(e => e.NgayThem)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_YEUTHICH_Ngay")
                .HasColumnName("Ngay_them");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.Yeuthiches)
                .HasForeignKey(d => d.IdSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_YEUTHICH_SP");

            entity.HasOne(d => d.IdTkhoanNavigation).WithMany(p => p.Yeuthiches)
                .HasForeignKey(d => d.IdTkhoan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_YEUTHICH_TK");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
