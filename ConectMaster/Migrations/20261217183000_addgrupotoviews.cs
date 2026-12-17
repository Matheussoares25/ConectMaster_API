using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConectMaster.Migrations
{
    /// <inheritdoc />
    public partial class addgrupotoviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GrupoView",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NomeGrupo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrupoView", x => x.Id);
                });

            migrationBuilder.AddColumn<int>(
                name: "GrupoId",
                table: "Views",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Views_GrupoId",
                table: "Views",
                column: "GrupoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Views_GrupoView_GrupoId",
                table: "Views",
                column: "GrupoId",
                principalTable: "GrupoView",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Seed dados de GrupoView
            migrationBuilder.InsertData(
                table: "GrupoView",
                columns: new[] { "Id", "NomeGrupo" },
                values: new object[, ]
                {
                    { 1, "CHAMADOS_TI" },
                    { 2, "CHAMADOS_COMPRAS" },
                    { 3, "CONFIGURACOES" },
                    { 4, "PORTARIA" },
                    { 5, "CADASTROS" },
                    { 6, "DEPARTAMENTOS" }
                });

            // Atualizar Views com GrupoId correspondente
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 1,
                column: "GrupoId",
                value: 1);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 2,
                column: "GrupoId",
                value: 1);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 9,
                column: "GrupoId",
                value: 1);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 40,
                column: "GrupoId",
                value: 1);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 41,
                column: "GrupoId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 15,
                column: "GrupoId",
                value: 2);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 16,
                column: "GrupoId",
                value: 2);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 17,
                column: "GrupoId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 3,
                column: "GrupoId",
                value: 3);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 4,
                column: "GrupoId",
                value: 3);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 5,
                column: "GrupoId",
                value: 3);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 6,
                column: "GrupoId",
                value: 3);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 7,
                column: "GrupoId",
                value: 3);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 8,
                column: "GrupoId",
                value: 3);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 10,
                column: "GrupoId",
                value: 3);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 11,
                column: "GrupoId",
                value: 3);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 13,
                column: "GrupoId",
                value: 3);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 14,
                column: "GrupoId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 12,
                column: "GrupoId",
                value: 4);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 31,
                column: "GrupoId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 33,
                column: "GrupoId",
                value: 5);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 34,
                column: "GrupoId",
                value: 5);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 35,
                column: "GrupoId",
                value: 5);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 36,
                column: "GrupoId",
                value: 5);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 32,
                column: "GrupoId",
                value: 5);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 37,
                column: "GrupoId",
                value: 5);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 38,
                column: "GrupoId",
                value: 5);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 39,
                column: "GrupoId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 18,
                column: "GrupoId",
                value: 6);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 19,
                column: "GrupoId",
                value: 6);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 20,
                column: "GrupoId",
                value: 6);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 21,
                column: "GrupoId",
                value: 6);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 22,
                column: "GrupoId",
                value: 6);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 23,
                column: "GrupoId",
                value: 6);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 24,
                column: "GrupoId",
                value: 6);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 25,
                column: "GrupoId",
                value: 6);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 26,
                column: "GrupoId",
                value: 6);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 27,
                column: "GrupoId",
                value: 6);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 28,
                column: "GrupoId",
                value: 6);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 29,
                column: "GrupoId",
                value: 6);
            migrationBuilder.UpdateData(
                table: "Views",
                keyColumn: "Id",
                keyValue: 30,
                column: "GrupoId",
                value: 6);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Views_GrupoView_GrupoId",
                table: "Views");

            migrationBuilder.DropIndex(
                name: "IX_Views_GrupoId",
                table: "Views");

            migrationBuilder.DropColumn(
                name: "GrupoId",
                table: "Views");

            migrationBuilder.DropTable(
                name: "GrupoView");
        }
    }
}
