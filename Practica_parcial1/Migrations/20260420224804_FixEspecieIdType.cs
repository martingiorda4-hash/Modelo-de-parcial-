using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Practica_parcial1.Migrations
{
    /// <inheritdoc />
    public partial class FixEspecieIdType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mascotas_Especies_EspecieId1",
                table: "Mascotas");

            migrationBuilder.DropIndex(
                name: "IX_Mascotas_EspecieId1",
                table: "Mascotas");

            migrationBuilder.DropColumn(
                name: "EspecieId1",
                table: "Mascotas");

            migrationBuilder.AlterColumn<int>(
                name: "EspecieId",
                table: "Mascotas",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Especies",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Mascotas_EspecieId",
                table: "Mascotas",
                column: "EspecieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Mascotas_Especies_EspecieId",
                table: "Mascotas",
                column: "EspecieId",
                principalTable: "Especies",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mascotas_Especies_EspecieId",
                table: "Mascotas");

            migrationBuilder.DropIndex(
                name: "IX_Mascotas_EspecieId",
                table: "Mascotas");

            migrationBuilder.AlterColumn<string>(
                name: "EspecieId",
                table: "Mascotas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EspecieId1",
                table: "Mascotas",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Especies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mascotas_EspecieId1",
                table: "Mascotas",
                column: "EspecieId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Mascotas_Especies_EspecieId1",
                table: "Mascotas",
                column: "EspecieId1",
                principalTable: "Especies",
                principalColumn: "Id");
        }
    }
}
