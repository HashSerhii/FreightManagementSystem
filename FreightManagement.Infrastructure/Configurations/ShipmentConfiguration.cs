using FreightManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreightManagement.Infrastructure.Configurations;

public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.HasKey(s => s.Id);
        
        builder.OwnsOne(s => s.PickupAddress, a =>
        {
            a.Property(p => p.Country).HasColumnName("PickupCountry").HasMaxLength(100);
            a.Property(p => p.City).HasColumnName("PickupCity").HasMaxLength(100);
            a.Property(p => p.Street).HasColumnName("PickupStreet").HasMaxLength(200);
            a.Property(p => p.ZipCode).HasColumnName("PickupZipCode").HasMaxLength(20);
        });

        builder.OwnsOne(s => s.DeliveryAddress, a =>
        {
            a.Property(p => p.Country).HasColumnName("DeliveryCountry").HasMaxLength(100);
            a.Property(p => p.City).HasColumnName("DeliveryCity").HasMaxLength(100);
            a.Property(p => p.Street).HasColumnName("DeliveryStreet").HasMaxLength(200);
            a.Property(p => p.ZipCode).HasColumnName("DeliveryZipCode").HasMaxLength(20);
        });
        
        builder.Property(s => s.Price)
            .HasPrecision(18, 2);
    }
}