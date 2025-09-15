using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HandsOnWorkVII.Migrations
{
    /// <inheritdoc />
    public partial class AlterTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Imoveis_TipoImoveis_TipoIdId",
                table: "Imoveis");

            migrationBuilder.RenameColumn(
                name: "TipoIdId",
                table: "Imoveis",
                newName: "TipoImovelId");

            migrationBuilder.RenameIndex(
                name: "IX_Imoveis_TipoIdId",
                table: "Imoveis",
                newName: "IX_Imoveis_TipoImovelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Imoveis_TipoImoveis_TipoImovelId",
                table: "Imoveis",
                column: "TipoImovelId",
                principalTable: "TipoImoveis",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Imoveis_TipoImoveis_TipoImovelId",
                table: "Imoveis");

            migrationBuilder.RenameColumn(
                name: "TipoImovelId",
                table: "Imoveis",
                newName: "TipoIdId");

            migrationBuilder.RenameIndex(
                name: "IX_Imoveis_TipoImovelId",
                table: "Imoveis",
                newName: "IX_Imoveis_TipoIdId");

            migrationBuilder.AddForeignKey(
                name: "FK_Imoveis_TipoImoveis_TipoIdId",
                table: "Imoveis",
                column: "TipoIdId",
                principalTable: "TipoImoveis",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
