using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo6.Migrations
{
    /// <inheritdoc />
    public partial class v2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NthSan_Pham_NthLoai_San_pham_NthLoai_San_PhamId",
                table: "NthSan_Pham");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NthLoai_San_pham",
                table: "NthLoai_San_pham");

            migrationBuilder.RenameTable(
                name: "NthLoai_San_pham",
                newName: "NthLoai_San_Pham");

            migrationBuilder.RenameIndex(
                name: "IX_NthLoai_San_pham_MaLoai",
                table: "NthLoai_San_Pham",
                newName: "IX_NthLoai_San_Pham_MaLoai");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NthLoai_San_Pham",
                table: "NthLoai_San_Pham",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NthSan_Pham_NthLoai_San_Pham_NthLoai_San_PhamId",
                table: "NthSan_Pham",
                column: "NthLoai_San_PhamId",
                principalTable: "NthLoai_San_Pham",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NthSan_Pham_NthLoai_San_Pham_NthLoai_San_PhamId",
                table: "NthSan_Pham");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NthLoai_San_Pham",
                table: "NthLoai_San_Pham");

            migrationBuilder.RenameTable(
                name: "NthLoai_San_Pham",
                newName: "NthLoai_San_pham");

            migrationBuilder.RenameIndex(
                name: "IX_NthLoai_San_Pham_MaLoai",
                table: "NthLoai_San_pham",
                newName: "IX_NthLoai_San_pham_MaLoai");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NthLoai_San_pham",
                table: "NthLoai_San_pham",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NthSan_Pham_NthLoai_San_pham_NthLoai_San_PhamId",
                table: "NthSan_Pham",
                column: "NthLoai_San_PhamId",
                principalTable: "NthLoai_San_pham",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
