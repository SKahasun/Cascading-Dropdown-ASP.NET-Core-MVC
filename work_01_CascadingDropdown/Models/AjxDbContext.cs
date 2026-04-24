using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace work_01_CascadingDropdown.Models;

public partial class AjxDbContext : DbContext
{
    public AjxDbContext()
    {
    }

    public AjxDbContext(DbContextOptions<AjxDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<District> Districts { get; set; }

    public virtual DbSet<DivList> DivLists { get; set; }

    public virtual DbSet<Upazila> Upazilas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=DESKTOP-G97BGI1;Database=AjxDB;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<District>(entity =>
        {
            entity.ToTable("district");

            entity.Property(e => e.DivListId).HasColumnName("DivListID");
            entity.Property(e => e.Name).HasColumnName("name");

            entity.HasOne(d => d.DivList).WithMany(p => p.Districts).HasForeignKey(d => d.DivListId);
        });

        modelBuilder.Entity<DivList>(entity =>
        {
            entity.ToTable("divList");
        });

        modelBuilder.Entity<Upazila>(entity =>
        {
            entity.ToTable("Upazila");

            entity.Property(e => e.DistrictId).HasColumnName("districtId");
            entity.Property(e => e.Name).HasColumnName("name");

            entity.HasOne(d => d.District).WithMany(p => p.Upazilas).HasForeignKey(d => d.DistrictId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
