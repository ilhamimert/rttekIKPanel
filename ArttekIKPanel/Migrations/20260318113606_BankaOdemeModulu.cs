using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArttekIKPanel.Migrations
{
    /// <inheritdoc />
    public partial class BankaOdemeModulu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BankaAdi",
                table: "Personeller",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BrutMaas",
                table: "Personeller",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "HesapSahibiAdi",
                table: "Personeller",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IBAN",
                table: "Personeller",
                type: "nvarchar(34)",
                maxLength: 34,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NetMaas",
                table: "Personeller",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "MaasOdemeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonelId = table.Column<int>(type: "int", nullable: false),
                    Ay = table.Column<int>(type: "int", nullable: false),
                    Yil = table.Column<int>(type: "int", nullable: false),
                    BrutMaas = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NetMaas = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Kesintiler = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OdemeKapsami = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    OdemeReferansNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OdemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IBAN = table.Column<string>(type: "nvarchar(34)", maxLength: 34, nullable: true),
                    HesapSahibiAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BankaAdi = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaasOdemeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaasOdemeler_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaasOdemeler_PersonelId_Ay_Yil_OdemeKapsami",
                table: "MaasOdemeler",
                columns: new[] { "PersonelId", "Ay", "Yil", "OdemeKapsami" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaasOdemeler");

            migrationBuilder.DropColumn(
                name: "BankaAdi",
                table: "Personeller");

            migrationBuilder.DropColumn(
                name: "BrutMaas",
                table: "Personeller");

            migrationBuilder.DropColumn(
                name: "HesapSahibiAdi",
                table: "Personeller");

            migrationBuilder.DropColumn(
                name: "IBAN",
                table: "Personeller");

            migrationBuilder.DropColumn(
                name: "NetMaas",
                table: "Personeller");
        }
    }
}
