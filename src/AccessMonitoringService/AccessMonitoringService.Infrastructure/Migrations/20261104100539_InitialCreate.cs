using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AccessMonitoringService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DoorAccessLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoorId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DoorName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CardId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PersonName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    AccessType = table.Column<int>(type: "integer", nullable: false),
                    AccessTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Location = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsAlertGenerated = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoorAccessLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DoorAccessLogs_AccessTime",
                table: "DoorAccessLogs",
                column: "AccessTime");

            migrationBuilder.CreateIndex(
                name: "IX_DoorAccessLogs_AccessType",
                table: "DoorAccessLogs",
                column: "AccessType");

            migrationBuilder.CreateIndex(
                name: "IX_DoorAccessLogs_DoorId",
                table: "DoorAccessLogs",
                column: "DoorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoorAccessLogs_IsAlertGenerated",
                table: "DoorAccessLogs",
                column: "IsAlertGenerated");

            migrationBuilder.CreateIndex(
                name: "IX_DoorAccessLogs_IsDeleted",
                table: "DoorAccessLogs",
                column: "IsDeleted");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DoorAccessLogs");
        }
    }
}
