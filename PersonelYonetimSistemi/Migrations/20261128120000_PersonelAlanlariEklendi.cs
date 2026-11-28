using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersonelYonetimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class PersonelAlanlariEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Departman",
                table: "Personeller",
                type: "TEXT",
                maxLength: 60,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "IseGirisTarihi",
                table: "Personeller",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Pozisyon",
                table: "Personeller",
                type: "TEXT",
                maxLength: 60,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_Email",
                table: "Personeller",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Personeller_Email",
                table: "Personeller");

            migrationBuilder.DropColumn(
                name: "Departman",
                table: "Personeller");

            migrationBuilder.DropColumn(
                name: "IseGirisTarihi",
                table: "Personeller");

            migrationBuilder.DropColumn(
                name: "Pozisyon",
                table: "Personeller");
        }
    }
}
