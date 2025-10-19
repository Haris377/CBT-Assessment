using KT.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace KT.DAL;

public partial class KTDbContext : DbContext
{
    public KTDbContext()
    {
    }

    public KTDbContext(DbContextOptions<KTDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<FinancingCard> FinancingCards { get; set; }

    public virtual DbSet<PhoneCode> PhoneCodes { get; set; }

    public virtual DbSet<Policy> Policies { get; set; }

    public virtual DbSet<PrizeOffer> PrizeOffers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FinancingCard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Financin__3214EC07C2B55DD4");

            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<PhoneCode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PhoneCod__3214EC07BBD363C2");

            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.Country).HasMaxLength(100);
        });

        modelBuilder.Entity<Policy>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Policies__3214EC07233F394C");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<PrizeOffer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PrizeOff__3214EC07BCCC9EC1");

            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07EE82BB96");

            entity.Property(e => e.CustomerName).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.EmailOtpCode).HasMaxLength(10);
            entity.Property(e => e.EmailOtpGeneratedAt).HasColumnType("datetime");
            entity.Property(e => e.Icnumber)
                .HasMaxLength(100)
                .HasColumnName("ICNumber");
            entity.Property(e => e.MobileNumber).HasMaxLength(50);
            entity.Property(e => e.PhoneOtpCode).HasMaxLength(10);
            entity.Property(e => e.PhoneOtpGeneratedAt).HasColumnType("datetime");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Pin).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
