using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Prueba3_ReservaLaboratorios_Base.Migrations
{
    /// <inheritdoc />
    public partial class InicialReservaLaboratorios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Reservas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Solicitante = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false),
                    Laboratorio = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false),
                    FechaReserva = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Bloque = table.Column<int>(type: "int", nullable: false),
                    Motivo = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: true),
                    Confirmada = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservas", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reservas");
        }
    }
}
