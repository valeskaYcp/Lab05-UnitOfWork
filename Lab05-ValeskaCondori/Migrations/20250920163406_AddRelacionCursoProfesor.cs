using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable

namespace Lab05_ValeskaCondori.Migrations
{
    /// <inheritdoc />
    public partial class AddRelacionCursoProfesor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "id_profesor",
                table: "cursos",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_cursos_id_profesor",
                table: "cursos",
                column: "id_profesor");

            //clave foránea
            migrationBuilder.AddForeignKey(
                name: "cursos_id_profesor_fkey",
                table: "cursos",
                column: "id_profesor",
                principalTable: "profesores",
                principalColumn: "id_profesor",
                onDelete: ReferentialAction.Restrict); 
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Eliminar FK
            migrationBuilder.DropForeignKey(
                name: "cursos_id_profesor_fkey",
                table: "cursos");

            // Eliminar índice
            migrationBuilder.DropIndex(
                name: "IX_cursos_id_profesor",
                table: "cursos");

            // Eliminar columna
            migrationBuilder.DropColumn(
                name: "id_profesor",
                table: "cursos");
        }
    }
}
