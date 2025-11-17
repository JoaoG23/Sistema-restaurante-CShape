using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sistema_Restaurante.Migrations
{
    /// <inheritdoc />
    public partial class ChangeNameQuantity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "quantidade",
                table: "Pedidos",
                newName: "Quantidade");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Quantidade",
                table: "Pedidos",
                newName: "quantidade");
        }
    }
}
