using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo6.Migrations
{
    /// <inheritdoc />
    public partial class v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NthLoai_San_pham",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaLoai = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TenLoai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NthLoai_San_pham", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NthSan_Pham",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSanPham = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TenSanPham = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HinhAnh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NthLoai_San_PhamId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NthSan_Pham", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NthSan_Pham_NthLoai_San_pham_NthLoai_San_PhamId",
                        column: x => x.NthLoai_San_PhamId,
                        principalTable: "NthLoai_San_pham",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NthLoai_San_pham_MaLoai",
                table: "NthLoai_San_pham",
                column: "MaLoai",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NthSan_Pham_NthLoai_San_PhamId",
                table: "NthSan_Pham",
                column: "NthLoai_San_PhamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NthSan_Pham");

            migrationBuilder.DropTable(
                name: "NthLoai_San_pham");
        }
    }
}
