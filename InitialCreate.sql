IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Tenants] (
    [Id] bigint NOT NULL IDENTITY,
    [Name] nvarchar(200) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    CONSTRAINT [PK_Tenants] PRIMARY KEY ([Id])
);

CREATE TABLE [Products] (
    [Id] bigint NOT NULL IDENTITY,
    [TenantId] bigint NOT NULL,
    [SKU] nvarchar(64) NOT NULL,
    [Name] nvarchar(200) NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Products_TenantId_Id] UNIQUE ([TenantId], [Id]),
    CONSTRAINT [CK_Products_Price] CHECK ([Price] >= 0),
    CONSTRAINT [FK_Products_Tenants_TenantId] FOREIGN KEY ([TenantId]) REFERENCES [Tenants] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Warehouses] (
    [Id] bigint NOT NULL IDENTITY,
    [TenantId] bigint NOT NULL,
    [Name] nvarchar(200) NOT NULL,
    [Code] nvarchar(50) NOT NULL,
    [Location] nvarchar(300) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    CONSTRAINT [PK_Warehouses] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_Warehouses_TenantId_Id] UNIQUE ([TenantId], [Id]),
    CONSTRAINT [FK_Warehouses_Tenants_TenantId] FOREIGN KEY ([TenantId]) REFERENCES [Tenants] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [StockBalances] (
    [Id] bigint NOT NULL IDENTITY,
    [TenantId] bigint NOT NULL,
    [ProductId] bigint NOT NULL,
    [WarehouseId] bigint NOT NULL,
    [OnHand] int NOT NULL,
    [Held] int NOT NULL,
    [Allocated] int NOT NULL,
    [UpdatedAtUtc] datetime2 NOT NULL,
    [RowVersion] rowversion NULL,
    CONSTRAINT [PK_StockBalances] PRIMARY KEY ([Id]),
    CONSTRAINT [AK_StockBalances_TenantId_Id] UNIQUE ([TenantId], [Id]),
    CONSTRAINT [CK_StockBalances_Quantity] CHECK ([OnHand] >= 0
AND [Held] >= 0
AND [Allocated] >= 0
AND CONVERT(bigint, [Held]) + [Allocated] <= [OnHand]),
    CONSTRAINT [FK_StockBalances_Products_TenantId_ProductId] FOREIGN KEY ([TenantId], [ProductId]) REFERENCES [Products] ([TenantId], [Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockBalances_Warehouses_TenantId_WarehouseId] FOREIGN KEY ([TenantId], [WarehouseId]) REFERENCES [Warehouses] ([TenantId], [Id]) ON DELETE NO ACTION
);

CREATE TABLE [Reservations] (
    [Id] uniqueidentifier NOT NULL,
    [TenantId] bigint NOT NULL,
    [StockBalancedId] bigint NOT NULL,
    [CustomerId] bigint NOT NULL,
    [Quantity] int NOT NULL,
    [Status] tinyint NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [ExpiresAtUtc] datetime2 NOT NULL,
    [ConfirmedAtUtc] datetime2 NULL,
    [CancelledAtUtc] datetime2 NULL,
    [ExpiredAtUtc] datetime2 NULL,
    [StockBalanceId] bigint NOT NULL,
    [RowVersion] rowversion NULL,
    CONSTRAINT [PK_Reservations] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Reservations_Expiry] CHECK ([ExpiresAtUtc] > [CreatedAtUtc]),
    CONSTRAINT [CK_Reservations_Quantity] CHECK ([Quantity] > 0),
    CONSTRAINT [CK_Reservations_Status] CHECK ([Status] IN (1, 2, 3, 4)),
    CONSTRAINT [FK_Reservations_StockBalances_TenantId_StockBalanceId] FOREIGN KEY ([TenantId], [StockBalanceId]) REFERENCES [StockBalances] ([TenantId], [Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_Products_TenantId_SKU] ON [Products] ([TenantId], [SKU]);

CREATE INDEX [IX_Reservations_Status_ExpiresAtUtc] ON [Reservations] ([Status], [ExpiresAtUtc]);

CREATE INDEX [IX_Reservations_TenantId_CustomerId] ON [Reservations] ([TenantId], [CustomerId]);

CREATE INDEX [IX_Reservations_TenantId_StockBalanceId] ON [Reservations] ([TenantId], [StockBalanceId]);

CREATE INDEX [IX_StockBalances_TenantId_ProductId] ON [StockBalances] ([TenantId], [ProductId]);

CREATE UNIQUE INDEX [IX_StockBalances_TenantId_WarehouseId_ProductId] ON [StockBalances] ([TenantId], [WarehouseId], [ProductId]);

CREATE UNIQUE INDEX [IX_Warehouses_TenantId_Code] ON [Warehouses] ([TenantId], [Code]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261217140738_InitialCreate', N'10.0.16');

COMMIT;
GO

