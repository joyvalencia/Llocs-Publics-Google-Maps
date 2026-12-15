using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace CMaps.Data.Migrations;

/// <inheritdoc />
public partial class _20261209165508_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Usuaris",
            columns: table => new
            {
                UsuariID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                NomUsuari = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                DataRegistre = table.Column<DateTime>(type: "datetime2", nullable: false),
                Karma = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuaris", x => x.UsuariID);
            });

        migrationBuilder.CreateTable(
            name: "Zones",
            columns: table => new
            {
                IdZona = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nom = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Tipus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IdZonaPare = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Zones", x => x.IdZona);
                table.ForeignKey(
                    name: "FK_Zones_Zones_IdZonaPare",
                    column: x => x.IdZonaPare,
                    principalTable: "Zones",
                    principalColumn: "IdZona",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Llocs",
            columns: table => new
            {
                LlocID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Ubicacio = table.Column<Point>(type: "geography", nullable: false),
                Nom = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Adreca = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Tipus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EsGratuit = table.Column<bool>(type: "bit", nullable: false),
                Preu = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                Accessible = table.Column<bool>(type: "bit", nullable: false),
                TeCanviador = table.Column<bool>(type: "bit", nullable: false),
                Unisex = table.Column<bool>(type: "bit", nullable: false),
                Horari = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Estat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DataAlta = table.Column<DateTime>(type: "datetime2", nullable: false),
                ZonaId = table.Column<int>(type: "int", nullable: false),
                IdCreador = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Llocs", x => x.LlocID);
                table.ForeignKey(
                    name: "FK_Llocs_Usuaris_IdCreador",
                    column: x => x.IdCreador,
                    principalTable: "Usuaris",
                    principalColumn: "UsuariID",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Llocs_Zones_ZonaId",
                    column: x => x.ZonaId,
                    principalTable: "Zones",
                    principalColumn: "IdZona",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Ressenyes",
            columns: table => new
            {
                IdRessenya = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                LlocId = table.Column<int>(type: "int", nullable: false),
                UsuariID = table.Column<int>(type: "int", nullable: false),
                Neteja = table.Column<int>(type: "int", nullable: false),
                Olor = table.Column<int>(type: "int", nullable: false),
                Privacitat = table.Column<int>(type: "int", nullable: false),
                Comentari = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Data = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ressenyes", x => x.IdRessenya);
                table.ForeignKey(
                    name: "FK_Ressenyes_Llocs_LlocId",
                    column: x => x.LlocId,
                    principalTable: "Llocs",
                    principalColumn: "LlocID",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Ressenyes_Usuaris_UsuariID",
                    column: x => x.UsuariID,
                    principalTable: "Usuaris",
                    principalColumn: "UsuariID",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Llocs_IdCreador",
            table: "Llocs",
            column: "IdCreador");

        migrationBuilder.CreateIndex(
            name: "IX_Llocs_ZonaId",
            table: "Llocs",
            column: "ZonaId");

        migrationBuilder.CreateIndex(
            name: "IX_Ressenyes_LlocId_UsuariID",
            table: "Ressenyes",
            columns: new[] { "LlocId", "UsuariID" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Ressenyes_UsuariID",
            table: "Ressenyes",
            column: "UsuariID");

        migrationBuilder.CreateIndex(
            name: "IX_Usuaris_Email",
            table: "Usuaris",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Usuaris_NomUsuari",
            table: "Usuaris",
            column: "NomUsuari",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Zones_IdZonaPare",
            table: "Zones",
            column: "IdZonaPare");
        
        migrationBuilder.Sql(
            "CREATE SPATIAL INDEX IX_Llocs_Ubicacio ON Llocs(Ubicacio)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "DROP INDEX IX_Llocs_Ubicacio ON Llocs");
        
        migrationBuilder.DropTable(
            name: "Ressenyes");

        migrationBuilder.DropTable(
            name: "Llocs");

        migrationBuilder.DropTable(
            name: "Usuaris");

        migrationBuilder.DropTable(
            name: "Zones");
        
        
    }
}
