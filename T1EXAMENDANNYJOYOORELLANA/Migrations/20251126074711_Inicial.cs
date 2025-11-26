using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace T1EXAMENDANNYJOYOORELLANA.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "nivel_academico",
                columns: table => new
                {
                    nivel_academico_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descripcion = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    orden = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nivel_academico", x => x.nivel_academico_id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cursos",
                columns: table => new
                {
                    id_curso = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    codigo_curso = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nombre_curso = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    creditos = table.Column<int>(type: "int", nullable: false),
                    horas_semanales = table.Column<int>(type: "int", nullable: false),
                    nivel_academico_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cursos", x => x.id_curso);
                    table.ForeignKey(
                        name: "FK_cursos_nivel_academico_nivel_academico_id",
                        column: x => x.nivel_academico_id,
                        principalTable: "nivel_academico",
                        principalColumn: "nivel_academico_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "nivel_academico",
                columns: new[] { "nivel_academico_id", "descripcion", "orden" },
                values: new object[,]
                {
                    { 1, "Pregrado", 10 },
                    { 2, "Postgrado - Maestría", 20 },
                    { 3, "Educación Continua", 30 }
                });

            migrationBuilder.InsertData(
                table: "cursos",
                columns: new[] { "id_curso", "codigo_curso", "creditos", "horas_semanales", "nivel_academico_id", "nombre_curso" },
                values: new object[,]
                {
                    { 1, "ING-101", 4, 5, 1, "Lógica Algorítmica" },
                    { 2, "WEB-204", 5, 8, 1, "Desarrollo Fullstack con .NET" },
                    { 3, "DB-300", 3, 4, 1, "Modelado de Bases de Datos NoSQL" },
                    { 4, "UX-105", 3, 4, 1, "Diseño de Interfaces Móviles" },
                    { 5, "MBA-800", 6, 4, 2, "Gerencia de Proyectos Ágiles (Scrum)" },
                    { 6, "AI-900", 5, 6, 2, "Machine Learning Empresarial" },
                    { 7, "SEC-750", 4, 5, 2, "Ciberseguridad y Hacking Ético" },
                    { 8, "AWS-001", 3, 3, 3, "Arquitectura en la Nube (AWS)" },
                    { 9, "QA-002", 2, 4, 3, "Automatización de Pruebas (Selenium)" },
                    { 10, "DEV-003", 4, 5, 3, "DevOps con Docker y Kubernetes" },
                    { 11, "MKT-004", 2, 2, 3, "Growth Hacking para Startups" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_cursos_nivel_academico_id",
                table: "cursos",
                column: "nivel_academico_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cursos");

            migrationBuilder.DropTable(
                name: "nivel_academico");
        }
    }
}
