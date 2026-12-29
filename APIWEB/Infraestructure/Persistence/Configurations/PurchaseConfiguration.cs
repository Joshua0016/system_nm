using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaFacturacion.Domain.Entities;

namespace SistemaFacturacion.Infrastructure.Persistence.Configurations;

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("purchases");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.InvoiceNumber)
            .HasColumnName("invoice_number")
            .HasMaxLength(Purchase.InvoiceNumberMaxLength)
            .IsRequired();

        builder.Property(x => x.SupplierId)
            .HasColumnName("supplier_id");

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.HasIndex(x => new { x.SupplierId, x.InvoiceNumber })
            .IsUnique();

        builder.Property(x => x.Subtotal)
            .HasColumnName("subtotal")
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.TaxAmount)
            .HasColumnName("tax_amount")
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Total)
            .HasColumnName("total")
            .HasColumnType("decimal(18,2)");

        // SQLite guarda texto sin zona horaria; se marca como UTC al leer
        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasConversion(
                value => value,
                value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
            .IsRequired();

        builder.HasOne(x => x.Supplier)
            .WithMany()
            .HasForeignKey(x => x.SupplierId);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId);

        builder.HasMany(x => x.Details)
            .WithOne(x => x.Purchase)
            .HasForeignKey(x => x.PurchaseId);
    }
}
