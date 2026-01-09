using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StockAlertBot.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddZerodhaSession : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StockAlerts_Symbol_IsActive",
                table: "StockAlerts");

            migrationBuilder.DropColumn(
                name: "Symbol",
                table: "StockAlerts");

            migrationBuilder.AddColumn<string>(
                name: "Market",
                table: "StockAlerts",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "TriggeredAt",
                table: "StockAlerts",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ZerodhaSession",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AccessToken = table.Column<string>(type: "TEXT", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZerodhaSession", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StockAlerts_StockSymbol_IsActive",
                table: "StockAlerts",
                columns: new[] { "StockSymbol", "IsActive" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ZerodhaSession");

            migrationBuilder.DropIndex(
                name: "IX_StockAlerts_StockSymbol_IsActive",
                table: "StockAlerts");

            migrationBuilder.DropColumn(
                name: "Market",
                table: "StockAlerts");

            migrationBuilder.DropColumn(
                name: "TriggeredAt",
                table: "StockAlerts");

            migrationBuilder.AddColumn<bool>(
                name: "Symbol",
                table: "StockAlerts",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_StockAlerts_Symbol_IsActive",
                table: "StockAlerts",
                columns: new[] { "Symbol", "IsActive" });
        }
    }
}
