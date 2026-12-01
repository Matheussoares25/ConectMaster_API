using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ConectMaster.Migrations
{
    /// <inheritdoc />
    public partial class AddComercialModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FormulariosRepresentantes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Vendedor = table.Column<string>(type: "text", nullable: false),
                    Data = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RazaoSocial = table.Column<string>(type: "text", nullable: false),
                    CodigoClienteCeros = table.Column<string>(type: "text", nullable: false),
                    AosCuidadosDe = table.Column<string>(type: "text", nullable: false),
                    FormaEnvio = table.Column<string>(type: "text", nullable: false),
                    Observacoes = table.Column<string>(type: "text", nullable: false),
                    AcompanhaFrascos = table.Column<bool>(type: "boolean", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CriadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormulariosRepresentantes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormulariosRepresentantes_Usuarios_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Frascos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FormularioRepresentantesId = table.Column<int>(type: "integer", nullable: false),
                    Registro = table.Column<string>(type: "text", nullable: false),
                    Produto = table.Column<string>(type: "text", nullable: false),
                    Quantidade = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Frascos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Frascos_FormulariosRepresentantes_FormularioRepresentantesId",
                        column: x => x.FormularioRepresentantesId,
                        principalTable: "FormulariosRepresentantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Valvulas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FormularioRepresentantesId = table.Column<int>(type: "integer", nullable: false),
                    Registro = table.Column<string>(type: "text", nullable: false),
                    Produto = table.Column<string>(type: "text", nullable: false),
                    Quantidade = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Valvulas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Valvulas_FormulariosRepresentantes_FormularioRepresentantes~",
                        column: x => x.FormularioRepresentantesId,
                        principalTable: "FormulariosRepresentantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Permissoes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 50, "Visualizar formulários representantes" },
                    { 51, "Criar formulários representantes" },
                    { 52, "Editar formulários representantes" },
                    { 53, "Apagar formulários representantes" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_FormulariosRepresentantes_CriadoPorId",
                table: "FormulariosRepresentantes",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Frascos_FormularioRepresentantesId",
                table: "Frascos",
                column: "FormularioRepresentantesId");

            migrationBuilder.CreateIndex(
                name: "IX_Valvulas_FormularioRepresentantesId",
                table: "Valvulas",
                column: "FormularioRepresentantesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Frascos");

            migrationBuilder.DropTable(
                name: "Valvulas");

            migrationBuilder.DropTable(
                name: "FormulariosRepresentantes");

            migrationBuilder.DeleteData(
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: 53);
        }
    }
}
