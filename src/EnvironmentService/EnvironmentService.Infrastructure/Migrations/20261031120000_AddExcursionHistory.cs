using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace EnvironmentService.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddExcursionHistory : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ExcursionHistory",
            columns: table => new
            {
                Id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                ZoneId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Temperature = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                MinThreshold = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                MaxThreshold = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                OccurredAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                DurationSeconds = table.Column<int>(type: "integer", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ExcursionHistory", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ExcursionHistory_CreatedAtUtc",
            table: "ExcursionHistory",
            column: "CreatedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_ExcursionHistory_ZoneId_OccurredAt",
            table: "ExcursionHistory",
            columns: new[] { "ZoneId", "OccurredAt" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ExcursionHistory");
    }
}
