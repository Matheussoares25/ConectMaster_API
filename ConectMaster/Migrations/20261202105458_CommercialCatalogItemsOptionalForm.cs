using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ConectMaster.Migrations
{
    /// <inheritdoc />
    public partial class CommercialCatalogItemsOptionalForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Frascos_FormulariosRepresentantes_FormularioRepresentantesId",
                table: "Frascos");

            migrationBuilder.DropForeignKey(
                name: "FK_Valvulas_FormulariosRepresentantes_FormularioRepresentantes~",
                table: "Valvulas");

            migrationBuilder.AlterColumn<int>(
                name: "FormularioRepresentantesId",
                table: "Valvulas",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "FormularioRepresentantesId",
                table: "Frascos",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.InsertData(
                table: "PerfilPermissoes",
                columns: new[] { "Id", "PerfilId", "PermissaoId" },
                values: new object[,]
                {
                    { 50, 1, 50 },
                    { 51, 1, 51 },
                    { 52, 1, 52 },
                    { 53, 1, 53 }
                });

            migrationBuilder.InsertData(
                table: "Permissoes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 54, "Visualizar válvulas" },
                    { 55, "Criar válvulas" },
                    { 56, "Editar válvulas" },
                    { 57, "Apagar válvulas" },
                    { 58, "Visualizar frascos" },
                    { 59, "Criar frascos" },
                    { 60, "Editar frascos" },
                    { 61, "Apagar frascos" }
                });

            migrationBuilder.InsertData(
                table: "PerfilPermissoes",
                columns: new[] { "Id", "PerfilId", "PermissaoId" },
                values: new object[,]
                {
                    { 54, 1, 54 },
                    { 55, 1, 55 },
                    { 56, 1, 56 },
                    { 57, 1, 57 },
                    { 58, 1, 58 },
                    { 59, 1, 59 },
                    { 60, 1, 60 },
                    { 61, 1, 61 }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Frascos_FormulariosRepresentantes_FormularioRepresentantesId",
                table: "Frascos",
                column: "FormularioRepresentantesId",
                principalTable: "FormulariosRepresentantes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Valvulas_FormulariosRepresentantes_FormularioRepresentantes~",
                table: "Valvulas",
                column: "FormularioRepresentantesId",
                principalTable: "FormulariosRepresentantes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Frascos_FormulariosRepresentantes_FormularioRepresentantesId",
                table: "Frascos");

            migrationBuilder.DropForeignKey(
                name: "FK_Valvulas_FormulariosRepresentantes_FormularioRepresentantes~",
                table: "Valvulas");

            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "PerfilPermissoes",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Permissoes",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.AlterColumn<int>(
                name: "FormularioRepresentantesId",
                table: "Valvulas",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FormularioRepresentantesId",
                table: "Frascos",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Frascos_FormulariosRepresentantes_FormularioRepresentantesId",
                table: "Frascos",
                column: "FormularioRepresentantesId",
                principalTable: "FormulariosRepresentantes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Valvulas_FormulariosRepresentantes_FormularioRepresentantes~",
                table: "Valvulas",
                column: "FormularioRepresentantesId",
                principalTable: "FormulariosRepresentantes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
