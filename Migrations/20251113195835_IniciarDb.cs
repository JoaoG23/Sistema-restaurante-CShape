using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Sistema_Restaurante.Migrations
{
    /// <inheritdoc />
    public partial class IniciarDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pedidos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Mesa = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TipoPedido = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    StatusPedido = table.Column<int>(type: "integer", nullable: false),
                    IdUsuario = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedidos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoUsuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Descricao = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoUsuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NomeCompleto = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UsuarioLogin = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Senha = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    IdTipoUsuario = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_TipoUsuarios_IdTipoUsuario",
                        column: x => x.IdTipoUsuario,
                        principalTable: "TipoUsuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdTipoUsuario",
                table: "Usuarios",
                column: "IdTipoUsuario",
                unique: true);

            // --- ADICIONANDO OS SEEDS AQUI ---

            // 1. Seed para TipoUsuarios (Necessário antes de Usuarios)
            migrationBuilder.InsertData(
                table: "TipoUsuarios",
                columns: new[] { "Id", "Descricao" },
                values: new object[,]
                {
                    { 1, "Garçom" },
                    { 2, "Cozinheiro" },
                    { 3, "Barman" }
                }
            );

            // 2. Seed para Usuarios
            // OBS: Lembre-se de usar uma senha hash real em um ambiente de produção!
            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "NomeCompleto", "UsuarioLogin", "Senha", "IdTipoUsuario" },
                values: new object[,] {
                    { 
                        1,
                        "Jose Campos - Garçom",
                        "jose",
                        "$2a$11$Q/NCgBZEbjI6HxttfjGFTenUuX4VsUf7Ih96ZNqOsh/.jm788hJNW", // Use hash na vida real!
                        1 // Relacionado ao Id 1 (Administrador) de TipoUsuarios
                    },
                    { 
                        2,
                        "Maria Silva - Cozinheiro",
                        "maria",
                        "$2a$11$Q/NCgBZEbjI6HxttfjGFTenUuX4VsUf7Ih96ZNqOsh/.jm788hJNW", // Use hash na vida real!
                        2 // Relacionado ao Id 2 (Cozinheiro) de TipoUsuarios
                    },
                    { 
                        3,
                        "Pedro Oliveira - Barman",
                        "pedro",
                        "$2a$11$Q/NCgBZEbjI6HxttfjGFTenUuX4VsUf7Ih96ZNqOsh/.jm788hJNW", // Use hash na vida real!
                        3 // Relacionado ao Id 3 (Barman) de TipoUsuarios
                    }
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pedidos");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "TipoUsuarios");

            // --- REVERTENDO OS SEEDS AQUI (Obrigatório para o método Down funcionar) ---

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1
            );

            migrationBuilder.DeleteData(
                table: "TipoUsuarios",
                keyColumn: "Id",
                keyValue: 1
            );
            migrationBuilder.DeleteData(
               table: "TipoUsuarios",
               keyColumn: "Id",
               keyValue: 2
           );
            migrationBuilder.DeleteData(
               table: "TipoUsuarios",
               keyColumn: "Id",
               keyValue: 3
           );
        }

    }
}
