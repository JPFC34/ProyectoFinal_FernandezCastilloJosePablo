using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoFinal_FernandezCastilloJosePablo.Data.Migrations
{
    /// <inheritdoc />
    public partial class EntregaFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Matriculas_EstudianteId",
                table: "Matriculas");

            migrationBuilder.DropColumn(
                name: "Periodo",
                table: "Matriculas");

            migrationBuilder.AddColumn<int>(
                name: "PeriodoAcademicoId",
                table: "Matriculas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AulaId",
                table: "Cursos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Aulas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Edificio = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Capacidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aulas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MatriculaId = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notas_Matriculas_MatriculaId",
                        column: x => x.MatriculaId,
                        principalTable: "Matriculas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Periodos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Abierto = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Periodos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Matriculas_EstudianteId_CursoId_PeriodoAcademicoId",
                table: "Matriculas",
                columns: new[] { "EstudianteId", "CursoId", "PeriodoAcademicoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Matriculas_PeriodoAcademicoId",
                table: "Matriculas",
                column: "PeriodoAcademicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cursos_AulaId",
                table: "Cursos",
                column: "AulaId");

            migrationBuilder.CreateIndex(
                name: "IX_Aulas_Codigo",
                table: "Aulas",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notas_MatriculaId",
                table: "Notas",
                column: "MatriculaId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Cursos_Aulas_AulaId",
                table: "Cursos",
                column: "AulaId",
                principalTable: "Aulas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Matriculas_Periodos_PeriodoAcademicoId",
                table: "Matriculas",
                column: "PeriodoAcademicoId",
                principalTable: "Periodos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cursos_Aulas_AulaId",
                table: "Cursos");

            migrationBuilder.DropForeignKey(
                name: "FK_Matriculas_Periodos_PeriodoAcademicoId",
                table: "Matriculas");

            migrationBuilder.DropTable(
                name: "Aulas");

            migrationBuilder.DropTable(
                name: "Notas");

            migrationBuilder.DropTable(
                name: "Periodos");

            migrationBuilder.DropIndex(
                name: "IX_Matriculas_EstudianteId_CursoId_PeriodoAcademicoId",
                table: "Matriculas");

            migrationBuilder.DropIndex(
                name: "IX_Matriculas_PeriodoAcademicoId",
                table: "Matriculas");

            migrationBuilder.DropIndex(
                name: "IX_Cursos_AulaId",
                table: "Cursos");

            migrationBuilder.DropColumn(
                name: "PeriodoAcademicoId",
                table: "Matriculas");

            migrationBuilder.DropColumn(
                name: "AulaId",
                table: "Cursos");

            migrationBuilder.AddColumn<string>(
                name: "Periodo",
                table: "Matriculas",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Matriculas_EstudianteId",
                table: "Matriculas",
                column: "EstudianteId");
        }
    }
}
