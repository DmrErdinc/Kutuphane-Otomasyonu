using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KutuphaneOtomasyon_DataAccess.Migrations
{
    public partial class mig_db2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // =====================
            // ASP.NET IDENTITY
            // =====================

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(nullable: false),
                    UserName = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(maxLength: 256, nullable: true),
                    Email = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(nullable: false),
                    PasswordHash = table.Column<string>(nullable: true),
                    SecurityStamp = table.Column<string>(nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true),
                    PhoneNumber = table.Column<string>(nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(nullable: false),
                    TwoFactorEnabled = table.Column<bool>(nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(nullable: true),
                    LockoutEnabled = table.Column<bool>(nullable: false),
                    AccessFailedCount = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            // =====================
            // KÜTÜPHANE TABLOLARI
            // =====================

            migrationBuilder.CreateTable(
                name: "Kitaplar",
                columns: table => new
                {
                    KitapId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Isbn = table.Column<string>(maxLength: 20, nullable: false),
                    Baslik = table.Column<string>(maxLength: 200, nullable: false),
                    Yazar = table.Column<string>(maxLength: 100, nullable: false),
                    YayinYili = table.Column<int>(nullable: false),
                    Kategori = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kitaplar", x => x.KitapId);
                });

            migrationBuilder.CreateTable(
                name: "Uyeler",
                columns: table => new
                {
                    UyeId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(maxLength: 100, nullable: false),
                    Email = table.Column<string>(maxLength: 100, nullable: false),
                    Telefon = table.Column<string>(maxLength: 20, nullable: true),
                    KatilmaTarihi = table.Column<DateTime>(nullable: false),
                    Durum = table.Column<int>(nullable: false),
                    Tur = table.Column<int>(nullable: false),
                    Puan = table.Column<int>(nullable: false),
                    ToplamCeza = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uyeler", x => x.UyeId);
                });

            migrationBuilder.CreateTable(
                name: "KitapKopyalari",
                columns: table => new
                {
                    KopyaId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KitapId = table.Column<int>(nullable: false),
                    RafKonumu = table.Column<string>(maxLength: 50, nullable: true),
                    Durum = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KitapKopyalari", x => x.KopyaId);
                    table.ForeignKey(
                        name: "FK_KitapKopyalari_Kitaplar_KitapId",
                        column: x => x.KitapId,
                        principalTable: "Kitaplar",
                        principalColumn: "KitapId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Oduncler",
                columns: table => new
                {
                    OduncId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KopyaId = table.Column<int>(nullable: false),
                    UyeId = table.Column<int>(nullable: false),
                    VerilmeTarihi = table.Column<DateTime>(nullable: false),
                    SonTeslimTarihi = table.Column<DateTime>(nullable: false),
                    IadeTarihi = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Oduncler", x => x.OduncId);
                    table.ForeignKey(
                        name: "FK_Oduncler_KitapKopyalari_KopyaId",
                        column: x => x.KopyaId,
                        principalTable: "KitapKopyalari",
                        principalColumn: "KopyaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Oduncler_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "UyeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GecikmeCezalari",
                columns: table => new
                {
                    CezaId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OduncId = table.Column<int>(nullable: false),
                    UyeId = table.Column<int>(nullable: false),
                    GecikmeGunSayisi = table.Column<int>(nullable: false),
                    GunlukCezaTutari = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ToplamCezaTutari = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DusulenPuan = table.Column<int>(nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(nullable: false),
                    OdenmeDurumu = table.Column<bool>(nullable: false),
                    OdemeTarihi = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GecikmeCezalari", x => x.CezaId);
                    table.ForeignKey(
                        name: "FK_GecikmeCezalari_Oduncler_OduncId",
                        column: x => x.OduncId,
                        principalTable: "Oduncler",
                        principalColumn: "OduncId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GecikmeCezalari_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "UyeId",
                        onDelete: ReferentialAction.Restrict);
                });

            // =====================
            // INDEXLER
            // =====================

            migrationBuilder.CreateIndex(
                name: "IX_Kitaplar_Isbn",
                table: "Kitaplar",
                column: "Isbn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Uyeler_Email",
                table: "Uyeler",
                column: "Email",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "GecikmeCezalari");
            migrationBuilder.DropTable(name: "Oduncler");
            migrationBuilder.DropTable(name: "KitapKopyalari");
            migrationBuilder.DropTable(name: "Uyeler");
            migrationBuilder.DropTable(name: "Kitaplar");
            migrationBuilder.DropTable(name: "AspNetUsers");
            migrationBuilder.DropTable(name: "AspNetRoles");
        }
    }
}
