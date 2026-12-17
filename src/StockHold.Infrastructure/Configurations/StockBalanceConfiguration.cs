using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockHold.Domain.Inventory;
using StockHold.Domain.Products;
using StockHold.Domain.Warehouses;

namespace StockHold.Infrastructure.Persistence.Configurations;

public sealed class StockBalanceConfiguration
    : IEntityTypeConfiguration<StockBalance>
{
    public void Configure(
        EntityTypeBuilder<StockBalance> builder)
    {
        builder.ToTable("StockBalances", table =>
        {
            table.HasCheckConstraint(
                "CK_StockBalances_Quantity",
                """
                [OnHand] >= 0
                AND [Held] >= 0
                AND [Allocated] >= 0
                AND CONVERT(bigint, [Held]) + [Allocated] <= [OnHand]
                """);
        });

        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new
        {
            x.TenantId,
            x.Id
        });

        builder.Ignore(x => x.Available);

        builder.Property<byte[]>("RowVersion")
            .IsRowVersion();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.WarehouseId,
            x.ProductId
        }).IsUnique();

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.ProductId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.TenantId,
                x.WarehouseId
            })
            .HasPrincipalKey(x => new
            {
                x.TenantId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}