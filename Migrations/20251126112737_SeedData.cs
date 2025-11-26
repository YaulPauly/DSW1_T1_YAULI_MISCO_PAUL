using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DSW1_T1_YAULI_MISCO_PAUL.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "NivelesAcademicos",
                columns: new[] { "NivelAcademicoId", "Descripcion", "Orden" },
                values: new object[,]
                {
                    { 1, "Pregrado", 1 },
                    { 2, "Posgrado", 2 }
                });

            migrationBuilder.InsertData(
                table: "Cursos",
                columns: new[] { "CursoId", "CodigoCurso", "Creditos", "HorasSemanales", "NivelAcademicoId", "NombreCurso" },
                values: new object[,]
                {
                    { 1, "CURS-001", 4, 6, 1, "Programación I" },
                    { 2, "CURS-002", 3, 4, 1, "Base de Datos" },
                    { 3, "CURS-101", 4, 5, 2, "Arquitectura de Software" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cursos",
                keyColumn: "CursoId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cursos",
                keyColumn: "CursoId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cursos",
                keyColumn: "CursoId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "NivelesAcademicos",
                keyColumn: "NivelAcademicoId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "NivelesAcademicos",
                keyColumn: "NivelAcademicoId",
                keyValue: 2);
        }
    }
}
