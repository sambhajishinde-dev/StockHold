using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockHold.Domain.Inventory;
using StockHold.Domain.Reservations;

namespace StockHold.Infrastructure.Persistence.Configurations;

public sealed class ReservationConfiguration
    : IEntityTypeConfiguration<Reservation>
{
    public void Configure(
        EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservations", table =>
        {
            table.HasCheckConstraint(
                "CK_Reservations_Quantity",
                "[Quantity] > 0");

            table.HasCheckConstraint(
                "CK_Reservations_Expiry",
                "[ExpiresAtUtc] > [CreatedAtUtc]");

            table.HasCheckConstraint(
                "CK_Reservations_Status",
                "[Status] IN (1, 2, 3, 4)");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Status)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property<byte[]>("RowVersion")
            .IsRowVersion();

        builder.HasIndex(x => new
        {
            x.Status,
            x.ExpiresAtUtc
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.CustomerId
        });

        builder.HasOne<StockBalance>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.StockBalanceId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}