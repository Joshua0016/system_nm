using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaFacturacion.Domain.Entities;
using SistemaFacturacion.Domain.Enums;

namespace SistemaFacturacion.Infrastructure.Persistence.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("clients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Code)
            .HasColumnName("code")
            .IsRequired();

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(Client.NameMaxLength)
            .IsRequired();

        builder.Property(x => x.TaxId)
            .HasColumnName("tax_id");

        builder.HasIndex(x => x.TaxId)
            .IsUnique();

        // schema.sql exige 'FISICA' | 'JURIDICA' | 'GUBERNAMENTAL' | 'ESPECIAL' (CHECK constraint)
        builder.Property(x => x.TaxpayerType)
            .HasColumnName("tax_type")
            .HasConversion(
                type => type.ToString().ToUpperInvariant(),
                value => Enum.Parse<TaxpayerType>(value, true))
            .IsRequired();

        builder.Property(x => x.Address)
            .HasColumnName("address")
            .HasMaxLength(Client.AddressMaxLength);

        builder.Property(x => x.City)
            .HasColumnName("city")
            .HasMaxLength(Client.CityMaxLength);

        builder.Property(x => x.PhoneNumber)
            .HasColumnName("phone_number")
            .HasMaxLength(Client.PhoneNumberMaxLength);

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(Client.EmailMaxLength);

        builder.Property(x => x.CreditLimit)
            .HasColumnName("credit_limit")
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active");

        // SQLite guarda texto sin zona horaria; se marca como UTC al leer
        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasConversion(
                value => value,
                value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
            .IsRequired();
    }
}
