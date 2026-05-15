#nullable disable

using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using OILWebApp.Models;

namespace OILWebApp.Services;

public partial class OilDbContext : DbContext
{
    public OilDbContext() { }

    public OilDbContext(DbContextOptions<OilDbContext> options) : base(options) { }

    public virtual DbSet<OilwebOilDepartmentDetail> OilwebOilDepartmentDetails { get; set; }
    public virtual DbSet<OilwebOilDeptEvent> OilwebOilDeptEvents { get; set; }
    public virtual DbSet<OilwebOilDeptModule> OilwebOilDeptModules { get; set; }

    // ── NEW ───────────────────────────────────────────────────
    public virtual DbSet<OilwebOilDepartment> OilwebOilDepartments { get; set; }
    public virtual DbSet<OilwebOilSphere> OilwebOilSpheres { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:OILDatabase");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ── Existing ───────────────────────────────────────────

        modelBuilder.Entity<OilwebOilDepartmentDetail>(entity =>
        {
            entity.HasKey(e => new { e.SphereCode, e.Dcode, e.DeptModuleName, e.DeptSubModid });
            entity.ToTable("OILWEB_OIL_Department_Details");
            entity.Property(e => e.SphereCode).HasColumnName("sphere_code");
            entity.Property(e => e.Dcode).HasColumnName("dcode");
            entity.Property(e => e.DeptModuleName).HasMaxLength(100).HasColumnName("dept_module_name");
            entity.Property(e => e.DeptSubModid).HasColumnName("dept_sub_modid");
            entity.Property(e => e.DeptModuleid).HasColumnName("dept_moduleid");
            entity.Property(e => e.DeptSubModuleContent).HasColumnName("dept_sub_module_content");
            entity.Property(e => e.DeptSubModuleText).HasMaxLength(100).HasColumnName("dept_sub_module_text");
            entity.Property(e => e.Dname).HasMaxLength(100).HasColumnName("dname");
            entity.Property(e => e.HodMsg).HasMaxLength(500).HasColumnName("hod_msg");
            entity.Property(e => e.HodPhoto).HasMaxLength(100).IsUnicode(false).HasColumnName("hod_photo");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.ModuleType).HasMaxLength(100).HasColumnName("module_type");
        });

        modelBuilder.Entity<OilwebOilDeptEvent>(entity =>
        {
            entity.HasKey(e => new { e.DeptEventId, e.DatePublished });
            entity.ToTable("OILWEB_OIL_Dept_Events");
            entity.Property(e => e.DeptEventId).HasMaxLength(50).IsUnicode(false).HasColumnName("dept_event_id");
            entity.Property(e => e.DatePublished).HasColumnType("datetime").HasColumnName("date_published");
            entity.Property(e => e.Dcode).HasColumnName("dcode");
            entity.Property(e => e.EventText).HasColumnName("event_text");
            entity.Property(e => e.EventUrl).HasMaxLength(150).HasColumnName("event_url");
            entity.Property(e => e.SphereCode).HasColumnName("sphere_code");
        });

        modelBuilder.Entity<OilwebOilDeptModule>(entity =>
        {
            entity.HasKey(e => new { e.Dcode, e.SphereCode, e.DeptModuleid });
            entity.ToTable("OILWEB_OIL_Dept_Module");
            entity.Property(e => e.Dcode).HasColumnName("dcode");
            entity.Property(e => e.SphereCode).HasColumnName("sphere_code");
            entity.Property(e => e.DeptModuleid).HasColumnName("dept_moduleid");
            entity.Property(e => e.DeptModuleName).HasMaxLength(100).HasColumnName("dept_module_name");
            entity.Property(e => e.ModuleType).HasMaxLength(100).HasColumnName("module_type");
        });

        // ── NEW: Department ────────────────────────────────────
        // Primary key: (sphere_code, dcode) — multiple dcodes can exist per sphere
        modelBuilder.Entity<OilwebOilDepartment>(entity =>
        {
            entity.HasKey(e => new { e.SphereCode, e.Dcode });
            entity.ToTable("OILWEB_OIL_Department");
            entity.Property(e => e.SphereCode).HasColumnName("sphere_code");
            entity.Property(e => e.Dcode).HasColumnName("dcode");
            entity.Property(e => e.Status).HasMaxLength(20).HasColumnName("status");
            entity.Property(e => e.Dname).HasMaxLength(100).HasColumnName("dname");
            entity.Property(e => e.DepyUrl).HasMaxLength(200).HasColumnName("depy_url");
            entity.Property(e => e.Hits).HasColumnName("hits");
        });

        // ── NEW: Sphere ────────────────────────────────────────
        modelBuilder.Entity<OilwebOilSphere>(entity =>
        {
            entity.HasKey(e => e.SphereCode);
            entity.ToTable("OILWEB_OIL_Sphere");
            entity.Property(e => e.SphereCode).HasColumnName("sphere_code");
            entity.Property(e => e.SphereName).HasMaxLength(100).HasColumnName("sphere_name");
            entity.Property(e => e.AddressCode).HasColumnName("address_code");
            entity.Property(e => e.ImageUrl).HasMaxLength(200).HasColumnName("image_url");
            entity.Property(e => e.SphereLink).HasMaxLength(200).HasColumnName("sphere_link");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}