using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ConectMaster.Migrations
{
    /// <inheritdoc />
    public partial class suporteti3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "UsuarioView",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "UsuarioView",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.InsertData(
                table: "UsuarioView",
                columns: new[] { "Id", "UsuarioId", "ViewId" },
                values: new object[,]
                {
                    { 34, 1, 40 },
                    { 35, 1, 41 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UsuarioView",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "UsuarioView",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.InsertData(
                table: "PerfilPermissoes",
                columns: new[] { "Id", "PerfilId", "PermissaoId" },
                values: new object[] { 70, 1, 66 });

            migrationBuilder.InsertData(
                table: "UsuarioView",
                columns: new[] { "Id", "UsuarioId", "ViewId" },
                values: new object[,]
                {
                    { 100, 1, 40 },
                    { 101, 1, 41 }
                });
        }
    }
}
