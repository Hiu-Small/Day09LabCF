using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo6.Migrations
{
    /// <inheritdoc />
    public partial class v4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NthSan_Pham_NthLoai_San_Pham_NthLoai_San_PhamId",
                table: "NthSan_Pham");

            migrationBuilder.DropIndex(
                name: "IX_NthSan_Pham_NthLoai_San_PhamId",
                table: "NthSan_Pham");

            migrationBuilder.DropColumn(
                name: "NthLoai_San_PhamId",
                table: "NthSan_Pham");

            migrationBuilder.AlterColumn<int>(
                name: "MaLoai",
                table: "NthSan_Pham",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.CreateIndex(
                name: "IX_NthSan_Pham_MaLoai",
                table: "NthSan_Pham",
                column: "MaLoai");

            migrationBuilder.AddForeignKey(
                name: "FK_NthSan_Pham_NthLoai_San_Pham_MaLoai",
                table: "NthSan_Pham",
                column: "MaLoai",
                principalTable: "NthLoai_San_Pham",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NthSan_Pham_NthLoai_San_Pham_MaLoai",
                table: "NthSan_Pham");

            migrationBuilder.DropIndex(
                name: "IX_NthSan_Pham_MaLoai",
                table: "NthSan_Pham");

            migrationBuilder.AlterColumn<long>(
                name: "MaLoai",
                table: "NthSan_Pham",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "NthLoai_San_PhamId",
                table: "NthSan_Pham",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_NthSan_Pham_NthLoai_San_PhamId",
                table: "NthSan_Pham",
                column: "NthLoai_San_PhamId");

            migrationBuilder.AddForeignKey(
                name: "FK_NthSan_Pham_NthLoai_San_Pham_NthLoai_San_PhamId",
                table: "NthSan_Pham",
                column: "NthLoai_San_PhamId",
                principalTable: "NthLoai_San_Pham",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
