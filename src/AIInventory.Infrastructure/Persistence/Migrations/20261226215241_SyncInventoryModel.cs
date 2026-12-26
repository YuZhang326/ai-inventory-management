using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIInventory.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261226215241_SyncInventoryModel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "categories",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_categories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "warehouses",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_warehouses", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "products",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SKU = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                UnitOfMeasure = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                CostPrice = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                SellingPrice = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_products", x => x.Id);
                table.CheckConstraint("ck_products_cost_price", "\"CostPrice\" >= 0");
                table.CheckConstraint("ck_products_selling_price", "\"SellingPrice\" >= 0");
                table.ForeignKey(
                    name: "FK_products_categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "stocks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                WarehouseId = table.Column<Guid>(type: "uuid", nullable: false),
                QuantityOnHand = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                ReservedQuantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                ReorderLevel = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_stocks", x => x.Id);
                table.CheckConstraint("ck_stocks_quantity_on_hand", "\"QuantityOnHand\" >= 0");
                table.CheckConstraint("ck_stocks_reorder_level", "\"ReorderLevel\" >= 0");
                table.CheckConstraint("ck_stocks_reserved_limit", "\"ReservedQuantity\" <= \"QuantityOnHand\"");
                table.CheckConstraint("ck_stocks_reserved_quantity", "\"ReservedQuantity\" >= 0");
                table.ForeignKey(
                    name: "FK_stocks_products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_stocks_warehouses_WarehouseId",
                    column: x => x.WarehouseId,
                    principalTable: "warehouses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "stock_movements",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                StockId = table.Column<Guid>(type: "uuid", nullable: false),
                MovementType = table.Column<int>(type: "integer", nullable: false),
                Quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                QuantityBefore = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                QuantityAfter = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                ReferenceNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_stock_movements", x => x.Id);
                table.CheckConstraint("ck_stock_movements_quantity", "\"Quantity\" > 0");
                table.CheckConstraint("ck_stock_movements_quantity_after", "\"QuantityAfter\" >= 0");
                table.CheckConstraint("ck_stock_movements_quantity_before", "\"QuantityBefore\" >= 0");
                table.ForeignKey(
                    name: "FK_stock_movements_stocks_StockId",
                    column: x => x.StockId,
                    principalTable: "stocks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_categories_Name",
            table: "categories",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_products_CategoryId",
            table: "products",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_products_Name",
            table: "products",
            column: "Name");

        migrationBuilder.CreateIndex(
            name: "IX_products_SKU",
            table: "products",
            column: "SKU",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_OccurredAt",
            table: "stock_movements",
            column: "OccurredAt");

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_ReferenceNumber",
            table: "stock_movements",
            column: "ReferenceNumber");

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_StockId_OccurredAt",
            table: "stock_movements",
            columns: new[] { "StockId", "OccurredAt" });

        migrationBuilder.CreateIndex(
            name: "IX_stocks_ProductId_WarehouseId",
            table: "stocks",
            columns: new[] { "ProductId", "WarehouseId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_stocks_WarehouseId",
            table: "stocks",
            column: "WarehouseId");

        migrationBuilder.CreateIndex(
            name: "IX_warehouses_Code",
            table: "warehouses",
            column: "Code",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "stock_movements");

        migrationBuilder.DropTable(
            name: "stocks");

        migrationBuilder.DropTable(
            name: "products");

        migrationBuilder.DropTable(
            name: "warehouses");

        migrationBuilder.DropTable(
            name: "categories");
    }
}
