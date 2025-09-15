using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HandsOnWorkVII.Migrations
{
    /// <inheritdoc />
    public partial class AttTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Descricao",
                table: "TipoImoveis");

            migrationBuilder.RenameColumn(
                name: "Valor",
                table: "Pagamentos",
                newName: "ValorPagamento");

            migrationBuilder.AddColumn<string>(
                name: "Tipo",
                table: "TipoImoveis",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Descricao",
                table: "Imoveis",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tipo",
                table: "TipoImoveis");

            migrationBuilder.DropColumn(
                name: "Descricao",
                table: "Imoveis");

            migrationBuilder.RenameColumn(
                name: "ValorPagamento",
                table: "Pagamentos",
                newName: "Valor");

            migrationBuilder.AddColumn<string>(
                name: "Descricao",
                table: "TipoImoveis",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }
    }
}
