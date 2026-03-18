using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArttekIKPanel.Migrations
{
    /// <inheritdoc />
    public partial class BankaHareketModulu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BankaHesaplar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HesapAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IBAN = table.Column<string>(type: "nvarchar(34)", maxLength: 34, nullable: true),
                    HesapNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    BankaAdi = table.Column<int>(type: "int", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankaHesaplar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BankaHareketler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BankaHesapId = table.Column<int>(type: "int", nullable: false),
                    IslemTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    HareketTuru = table.Column<int>(type: "int", nullable: false),
                    Bakiye = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    EslestirmeDurumu = table.Column<int>(type: "int", nullable: false),
                    PersonelId = table.Column<int>(type: "int", nullable: true),
                    MaasOdemeId = table.Column<int>(type: "int", nullable: true),
                    MasrafKaydiId = table.Column<int>(type: "int", nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IslemHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    ImportTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankaHareketler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankaHareketler_BankaHesaplar_BankaHesapId",
                        column: x => x.BankaHesapId,
                        principalTable: "BankaHesaplar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BankaHareketler_MaasOdemeler_MaasOdemeId",
                        column: x => x.MaasOdemeId,
                        principalTable: "MaasOdemeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_BankaHareketler_MasrafKayitlari_MasrafKaydiId",
                        column: x => x.MasrafKaydiId,
                        principalTable: "MasrafKayitlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_BankaHareketler_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BankaHareketler_BankaHesapId",
                table: "BankaHareketler",
                column: "BankaHesapId");

            migrationBuilder.CreateIndex(
                name: "IX_BankaHareketler_IslemHash",
                table: "BankaHareketler",
                column: "IslemHash");

            migrationBuilder.CreateIndex(
                name: "IX_BankaHareketler_MaasOdemeId",
                table: "BankaHareketler",
                column: "MaasOdemeId");

            migrationBuilder.CreateIndex(
                name: "IX_BankaHareketler_MasrafKaydiId",
                table: "BankaHareketler",
                column: "MasrafKaydiId");

            migrationBuilder.CreateIndex(
                name: "IX_BankaHareketler_PersonelId",
                table: "BankaHareketler",
                column: "PersonelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BankaHareketler");

            migrationBuilder.DropTable(
                name: "BankaHesaplar");
        }
    }
}
