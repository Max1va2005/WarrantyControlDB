using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WarrantyControlDB.Models;

namespace WarrantyControlDB.Data;

public partial class WarrantyControlDbContext : DbContext
{
    public WarrantyControlDbContext()
    {
    }

    public WarrantyControlDbContext(DbContextOptions<WarrantyControlDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Component> Components { get; set; }

    public virtual DbSet<Repair> Repairs { get; set; }

    public virtual DbSet<Replacement> Replacements { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=WarrantyControlDB;Username=postgres;Password=123456789");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("clients_pkey");

            entity.ToTable("clients");

            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.ContactInfo).HasColumnName("contact_info");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Component>(entity =>
        {
            entity.HasKey(e => e.ComponentId).HasName("components_pkey");

            entity.ToTable("components");

            entity.HasIndex(e => e.SerialNumber, "components_serial_number_key").IsUnique();

            entity.Property(e => e.ComponentId).HasColumnName("component_id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.InstallationDate).HasColumnName("installation_date");
            entity.Property(e => e.Manufacturer)
                .HasMaxLength(100)
                .HasColumnName("manufacturer");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .HasColumnName("model");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.PurchaseDate).HasColumnName("purchase_date");
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(50)
                .HasColumnName("serial_number");
            entity.Property(e => e.WarrantyPeriodMonths).HasColumnName("warranty_period_months");

            entity.HasOne(d => d.Client).WithMany(p => p.Components)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("components_client_id_fkey");
        });

        modelBuilder.Entity<Repair>(entity =>
        {
            entity.HasKey(e => e.RepairId).HasName("repairs_pkey");

            entity.ToTable("repairs");

            entity.Property(e => e.RepairId).HasColumnName("repair_id");
            entity.Property(e => e.ComponentId).HasColumnName("component_id");
            entity.Property(e => e.IsUnderWarranty).HasColumnName("is_under_warranty");
            entity.Property(e => e.ProblemDescription).HasColumnName("problem_description");
            entity.Property(e => e.RepairDate).HasColumnName("repair_date");
            entity.Property(e => e.RepairDetails).HasColumnName("repair_details");
            entity.Property(e => e.RepairedBy)
                .HasMaxLength(100)
                .HasColumnName("repaired_by");

            entity.HasOne(d => d.Component).WithMany(p => p.Repairs)
                .HasForeignKey(d => d.ComponentId)
                .HasConstraintName("repairs_component_id_fkey");
        });

        modelBuilder.Entity<Replacement>(entity =>
        {
            entity.HasKey(e => e.ReplacementId).HasName("replacements_pkey");

            entity.ToTable("replacements");

            entity.Property(e => e.ReplacementId).HasColumnName("replacement_id");
            entity.Property(e => e.NewComponentId).HasColumnName("new_component_id");
            entity.Property(e => e.OldComponentId).HasColumnName("old_component_id");
            entity.Property(e => e.Reason).HasColumnName("reason");
            entity.Property(e => e.ReplacementDate).HasColumnName("replacement_date");

            entity.HasOne(d => d.NewComponent).WithMany(p => p.ReplacementNewComponents)
                .HasForeignKey(d => d.NewComponentId)
                .HasConstraintName("replacements_new_component_id_fkey");

            entity.HasOne(d => d.OldComponent).WithMany(p => p.ReplacementOldComponents)
                .HasForeignKey(d => d.OldComponentId)
                .HasConstraintName("replacements_old_component_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
