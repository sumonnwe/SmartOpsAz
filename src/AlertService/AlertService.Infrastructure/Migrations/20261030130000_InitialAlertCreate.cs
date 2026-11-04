using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AlertService.Infrastructure.Migrations;

/// <inheritdoc />
public partial class InitialAlertCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Alerts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Source = table.Column<int>(type: "integer", nullable: false),
                SourceEventId = table.Column<Guid>(type: "uuid", nullable: false),
                SourceService = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Severity = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                Title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Message = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                RelatedDeviceId = table.Column<Guid>(type: "uuid", nullable: true),
                RelatedSensorId = table.Column<Guid>(type: "uuid", nullable: true),
                RelatedAssetId = table.Column<Guid>(type: "uuid", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                AcknowledgedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                AcknowledgedByUserId = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                ResolvedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ResolvedByUserId = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                ResolutionNotes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                IsPublished = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Alerts", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Alerts_CreatedAtUtc",
            table: "Alerts",
            column: "CreatedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_Alerts_RelatedAssetId",
            table: "Alerts",
            column: "RelatedAssetId");

        migrationBuilder.CreateIndex(
            name: "IX_Alerts_RelatedDeviceId",
            table: "Alerts",
            column: "RelatedDeviceId");

        migrationBuilder.CreateIndex(
            name: "IX_Alerts_RelatedSensorId",
            table: "Alerts",
            column: "RelatedSensorId");

        migrationBuilder.CreateIndex(
            name: "IX_Alerts_Severity",
            table: "Alerts",
            column: "Severity");

        migrationBuilder.CreateIndex(
            name: "IX_Alerts_SourceEventId",
            table: "Alerts",
            column: "SourceEventId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Alerts_Status",
            table: "Alerts",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_Alerts_Status_CreatedAtUtc",
            table: "Alerts",
            columns: new[] { "Status", "CreatedAtUtc" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Alerts");
    }
}