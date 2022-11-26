using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaciGov.API.Data.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Eventos", // Nome da tabela Eventos pois definimos assim dentro do DataContext
                columns: table => new
                {
                    EventoID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Local = table.Column<string>(type: "TEXT", nullable: false),
                    DataEvento = table.Column<string>(type: "TEXT", nullable: false),
                    Tema = table.Column<string>(type: "TEXT", nullable: false),
                    QtdPessoas = table.Column<int>(type: "INTEGER", nullable: false),
                    Lote = table.Column<string>(type: "TEXT", nullable: false),
                    ImagemURL = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Eventos", x => x.EventoID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder) // O DOWN da um Droptable nos eventos
        {
            migrationBuilder.DropTable(
                name: "Eventos");
        }
    }
}