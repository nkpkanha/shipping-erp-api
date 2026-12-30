using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShippingErp.Domain.Shipments;

namespace ShippingErp.Infrastructure.Persistence.Configurations;

public sealed class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("Shipments");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.ShipmentNumber)
            .IsRequired()
            .HasMaxLength(40);

        builder.Property(s => s.CustomerName).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Origin).IsRequired().HasMaxLength(120);
        builder.Property(s => s.Destination).IsRequired().HasMaxLength(120);

        // Store enums as readable strings so the database and reports stay legible and
        // resilient to future enum reordering.
        builder.Property(s => s.Mode)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(s => s.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(s => s.EstimatedRevenue).HasPrecision(18, 2);
        builder.Property(s => s.EstimatedCost).HasPrecision(18, 2);

        builder.Property(s => s.ExpectedDepartureDate).HasColumnType("date");
        builder.Property(s => s.ExpectedArrivalDate).HasColumnType("date");

        builder.Property(s => s.CreatedAt);
        builder.Property(s => s.UpdatedAt);

        // Optimistic concurrency token.
        builder.Property(s => s.RowVersion).IsRowVersion();

        // EstimatedProfit is computed in the domain; never persisted.
        builder.Ignore(s => s.EstimatedProfit);

        // Map the status-history collection through its backing field.
        builder.HasMany(s => s.StatusHistory)
            .WithOne(h => h.Shipment!)
            .HasForeignKey(h => h.ShipmentId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Metadata
            .FindNavigation(nameof(Shipment.StatusHistory))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        // Indexes supporting the required filters and the delayed-shipment report.
        builder.HasIndex(s => s.ShipmentNumber).IsUnique();
        builder.HasIndex(s => s.Status);
        builder.HasIndex(s => s.BranchId);
        builder.HasIndex(s => s.AssignedEmployeeId);
        builder.HasIndex(s => s.ExpectedArrivalDate);
        builder.HasIndex(s => new { s.Status, s.ExpectedArrivalDate });
        builder.HasIndex(s => new { s.BranchId, s.Status });
    }
}
