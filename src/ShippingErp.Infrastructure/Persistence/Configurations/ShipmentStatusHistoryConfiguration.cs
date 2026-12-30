using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShippingErp.Domain.Shipments;

namespace ShippingErp.Infrastructure.Persistence.Configurations;

public sealed class ShipmentStatusHistoryConfiguration : IEntityTypeConfiguration<ShipmentStatusHistory>
{
    public void Configure(EntityTypeBuilder<ShipmentStatusHistory> builder)
    {
        builder.ToTable("ShipmentStatusHistories");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.PreviousStatus)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(h => h.NewStatus)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(h => h.ChangedAt);
        builder.Property(h => h.ChangedByEmployeeId);
        builder.Property(h => h.Remarks).HasMaxLength(500);

        builder.HasIndex(h => h.ShipmentId);
    }
}
