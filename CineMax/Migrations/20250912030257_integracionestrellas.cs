using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineMax.Migrations
{
    /// <inheritdoc />
    public partial class integracionestrellas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Puntaje",
                table: "Calificaciones");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Calificaciones");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Puntaje",
                table: "Calificaciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Calificaciones",
                type: "datetime2",
                nullable: true);
        }
    }
}
