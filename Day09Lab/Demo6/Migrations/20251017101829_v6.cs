using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo6.Migrations
{
    /// <inheritdoc />
    public partial class v6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_NthSan_Pham_MaSanPham",
                table: "NthSan_Pham",
                column: "MaSanPham",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NthSan_Pham_MaSanPham",
                table: "NthSan_Pham");
        }
    }
}
