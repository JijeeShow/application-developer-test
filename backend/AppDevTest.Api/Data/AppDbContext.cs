using System;
using System.Collections.Generic;
using AppDevTest.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AppDevTest.Api.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MasterOccupation> MasterOccupations { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MasterOccupation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Master_O__3214EC072F87209A");

            entity.ToTable("Master_Occupation");

            entity.HasIndex(e => e.NameEn, "UQ_Master_Occupation_Name_En").IsUnique();

            entity.HasIndex(e => e.NameTh, "UQ_Master_Occupation_Name_Th").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NameEn)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Name_En");
            entity.Property(e => e.NameTh)
                .HasMaxLength(200)
                .HasColumnName("Name_Th");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC077E487C47");

            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Phone)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Occupation).WithMany(p => p.Users)
                .HasForeignKey(d => d.OccupationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Master_Occupation");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
