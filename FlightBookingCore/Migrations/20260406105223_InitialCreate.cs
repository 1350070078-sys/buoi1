using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlightBookingCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KhachHangs",
                columns: table => new
                {
                    MaKH = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhachHangs", x => x.MaKH);
                });

            migrationBuilder.CreateTable(
                name: "SanBays",
                columns: table => new
                {
                    MaSanBay = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    TenSanBay = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThanhPho = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanBays", x => x.MaSanBay);
                });

            migrationBuilder.CreateTable(
                name: "ChuyenBays",
                columns: table => new
                {
                    MaChuyenBay = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSanBayDi = table.Column<string>(type: "nvarchar(3)", nullable: false),
                    MaSanBayDen = table.Column<string>(type: "nvarchar(3)", nullable: false),
                    NgayGioKhoiHanh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GiaVe = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SoGheTrong = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChuyenBays", x => x.MaChuyenBay);
                    table.ForeignKey(
                        name: "FK_ChuyenBays_SanBays_MaSanBayDen",
                        column: x => x.MaSanBayDen,
                        principalTable: "SanBays",
                        principalColumn: "MaSanBay",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChuyenBays_SanBays_MaSanBayDi",
                        column: x => x.MaSanBayDi,
                        principalTable: "SanBays",
                        principalColumn: "MaSanBay",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DatVes",
                columns: table => new
                {
                    MaDatVe = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaChuyenBay = table.Column<int>(type: "int", nullable: false),
                    MaKH = table.Column<int>(type: "int", nullable: false),
                    NgayDat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoLuongVe = table.Column<int>(type: "int", nullable: false),
                    TongTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DatVes", x => x.MaDatVe);
                    table.ForeignKey(
                        name: "FK_DatVes_ChuyenBays_MaChuyenBay",
                        column: x => x.MaChuyenBay,
                        principalTable: "ChuyenBays",
                        principalColumn: "MaChuyenBay",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DatVes_KhachHangs_MaKH",
                        column: x => x.MaKH,
                        principalTable: "KhachHangs",
                        principalColumn: "MaKH",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChuyenBays_MaSanBayDen",
                table: "ChuyenBays",
                column: "MaSanBayDen");

            migrationBuilder.CreateIndex(
                name: "IX_ChuyenBays_MaSanBayDi",
                table: "ChuyenBays",
                column: "MaSanBayDi");

            migrationBuilder.CreateIndex(
                name: "IX_DatVes_MaChuyenBay",
                table: "DatVes",
                column: "MaChuyenBay");

            migrationBuilder.CreateIndex(
                name: "IX_DatVes_MaKH",
                table: "DatVes",
                column: "MaKH");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DatVes");

            migrationBuilder.DropTable(
                name: "ChuyenBays");

            migrationBuilder.DropTable(
                name: "KhachHangs");

            migrationBuilder.DropTable(
                name: "SanBays");
        }
    }
}
