using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditTrailToInventoryMovements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add audit trail columns to inventory_movements table
            migrationBuilder.AddColumn<string>(
                name: "user_id",
                table: "inventory_movements",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "created_at",
                table: "inventory_movements",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "now() at time zone 'utc'");

            migrationBuilder.AddColumn<string>(
                name: "modified_by",
                table: "inventory_movements",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "modified_at",
                table: "inventory_movements",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "notes",
                table: "inventory_movements",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            // Create indexes for the new columns
            migrationBuilder.CreateIndex(
                name: "ix_inventory_movements_user_id",
                table: "inventory_movements",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_movements_created_at",
                table: "inventory_movements",
                column: "created_at");

            // Add composite unique index on AssetTag + SerialNumber
            migrationBuilder.CreateIndex(
                name: "ux_inventory_asset_tag_serial_number",
                table: "inventory_items",
                columns: new[] { "asset_tag", "serial_number" },
                unique: true);

            // Add performance indexes to inventory_items
            migrationBuilder.CreateIndex(
                name: "ix_inventory_status",
                table: "inventory_items",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_department",
                table: "inventory_items",
                column: "department");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_location",
                table: "inventory_items",
                column: "location");

            migrationBuilder.CreateIndex(
                name: "ix_inventory_department_status",
                table: "inventory_items",
                columns: new[] { "department", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_inventory_device_type_status",
                table: "inventory_items",
                columns: new[] { "device_type", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop indexes
            migrationBuilder.DropIndex(
                name: "ix_inventory_movements_user_id",
                table: "inventory_movements");

            migrationBuilder.DropIndex(
                name: "ix_inventory_movements_created_at",
                table: "inventory_movements");

            migrationBuilder.DropIndex(
                name: "ux_inventory_asset_tag_serial_number",
                table: "inventory_items");

            migrationBuilder.DropIndex(
                name: "ix_inventory_status",
                table: "inventory_items");

            migrationBuilder.DropIndex(
                name: "ix_inventory_department",
                table: "inventory_items");

            migrationBuilder.DropIndex(
                name: "ix_inventory_location",
                table: "inventory_items");

            migrationBuilder.DropIndex(
                name: "ix_inventory_department_status",
                table: "inventory_items");

            migrationBuilder.DropIndex(
                name: "ix_inventory_device_type_status",
                table: "inventory_items");

            // Drop columns
            migrationBuilder.DropColumn(
                name: "user_id",
                table: "inventory_movements");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "inventory_movements");

            migrationBuilder.DropColumn(
                name: "modified_by",
                table: "inventory_movements");

            migrationBuilder.DropColumn(
                name: "modified_at",
                table: "inventory_movements");

            migrationBuilder.DropColumn(
                name: "notes",
                table: "inventory_movements");
        }
    }
}
