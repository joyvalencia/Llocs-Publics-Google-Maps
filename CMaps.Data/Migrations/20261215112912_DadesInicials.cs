using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CMaps.Data.Migrations;

/// <inheritdoc />
public partial class _20261215112912_DadesInicials : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Usuaris",
            columns: new[] { "UsuariID", "DataRegistre", "Email", "Karma", "NomUsuari" },
            values: new object[,]
            {
                { 1, new DateTime(2026, 10, 1, 9, 0, 0, 0, DateTimeKind.Utc), "anna@example.com", 6, "Anna" },
                { 2, new DateTime(2026, 10, 2, 9, 0, 0, 0, DateTimeKind.Utc), "marc@example.com", 6, "Marc" },
                { 3, new DateTime(2026, 10, 3, 9, 0, 0, 0, DateTimeKind.Utc), "laura@example.com", 6, "Laura" },
                { 4, new DateTime(2026, 10, 4, 9, 0, 0, 0, DateTimeKind.Utc), "pau@example.com", 6, "Pau" },
                { 5, new DateTime(2026, 10, 5, 9, 0, 0, 0, DateTimeKind.Utc), "marta@example.com", 6, "Marta" }
            });

        migrationBuilder.InsertData(
            table: "Zones",
            columns: new[] { "IdZona", "IdZonaPare", "Nom", "Tipus" },
            values: new object[,]
            {
                { 1, null, "Catalunya", "PAIS" },
                { 2, 1, "Vallès Occidental", "COMARCA" },
                { 3, 2, "Sabadell", "MUNICIPI" },
                { 4, 2, "Terrassa", "MUNICIPI" },
                { 5, 3, "Centre", "BARRI" },
                { 6, 3, "Can Rull", "BARRI" },
                { 7, 3, "Creu Alta", "BARRI" },
                { 8, 4, "Centre", "BARRI" },
                { 9, 4, "Ca n'Aurell", "BARRI" },
                { 10, 4, "Sant Pere", "BARRI" }
            });

        migrationBuilder.InsertData(
            table: "Llocs",
            columns: new[] { "LlocID", "Accessible", "Adreca", "DataAlta", "EsGratuit", "Estat", "Horari", "IdCreador", "Nom", "Preu", "TeCanviador", "Tipus", "Ubicacio", "Unisex", "ZonaId" },
            values: new object[,]
            {
                { 1, true, "Avinguda de Francesc Macià", new DateTime(2026, 10, 10, 9, 0, 0, 0, DateTimeKind.Utc), true, "ACTIU", "24 hores", 1, "Parc de Catalunya", 0m, false, "PUBLIC", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (2.094 41.55)"), true, 7 },
                { 2, true, "Plaça d'Antoni Llonch", new DateTime(2026, 10, 10, 9, 0, 0, 0, DateTimeKind.Utc), true, "ACTIU", "06:00 - 23:00", 2, "Estació Sabadell Centre", 0m, false, "ESTACIO", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (2.1164 41.5432)"), true, 5 },
                { 3, false, "Can Rull", new DateTime(2026, 10, 10, 9, 0, 0, 0, DateTimeKind.Utc), true, "ACTIU", "24 hores", 3, "Parc de Can Rull", 0m, false, "PUBLIC", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (2.087 41.554)"), true, 6 },
                { 4, true, "Plaça del Mercat", new DateTime(2026, 10, 10, 9, 0, 0, 0, DateTimeKind.Utc), false, "ACTIU", "08:00 - 20:00", 4, "Mercat Central de Sabadell", 0.50m, true, "LAVABO", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (2.105 41.5475)"), false, 5 },
                { 5, true, "Plaça de la Creu Alta", new DateTime(2026, 10, 10, 9, 0, 0, 0, DateTimeKind.Utc), true, "PENDENT_REVISIO", "24 hores", 5, "Plaça de la Creu Alta", 0m, false, "PUBLIC", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (2.104 41.556)"), true, 7 },
                { 6, true, "Parc de Vallparadís", new DateTime(2026, 10, 10, 9, 0, 0, 0, DateTimeKind.Utc), true, "ACTIU", "24 hores", 1, "Parc de Vallparadís", 0m, false, "PUBLIC", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (2.019 41.563)"), true, 10 },
                { 7, true, "Raval de Montserrat", new DateTime(2026, 10, 10, 9, 0, 0, 0, DateTimeKind.Utc), false, "ACTIU", "08:00 - 20:00", 2, "Mercat de la Independència", 1.00m, true, "LAVABO", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (2.009 41.5634)"), false, 8 },
                { 8, false, "Ca n'Aurell", new DateTime(2026, 10, 10, 9, 0, 0, 0, DateTimeKind.Utc), true, "ACTIU", "08:00 - 21:00", 3, "Parc de Sant Jordi", 0m, false, "PUBLIC", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (2.0035 41.562)"), true, 9 },
                { 9, true, "Plaça de l'Estació del Nord", new DateTime(2026, 10, 10, 9, 0, 0, 0, DateTimeKind.Utc), true, "ACTIU", "06:00 - 23:00", 4, "Estació Terrassa Nord", 0m, false, "ESTACIO", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (2.013 41.57)"), true, 10 },
                { 10, true, "Plaça Vella", new DateTime(2026, 10, 10, 9, 0, 0, 0, DateTimeKind.Utc), true, "TANCAT", "24 hores", 5, "Plaça Vella", 0m, false, "PUBLIC", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (2.012 41.5613)"), true, 8 }
            });

        migrationBuilder.InsertData(
            table: "Ressenyes",
            columns: new[] { "IdRessenya", "Comentari", "Data", "LlocId", "Neteja", "Olor", "Privacitat", "UsuariID" },
            values: new object[,]
            {
                { 1, "Molt net i tranquil", new DateTime(2026, 10, 15, 10, 0, 0, 0, DateTimeKind.Utc), 1, 4, 5, 3, 2 },
                { 2, "Molt agradable", new DateTime(2026, 10, 15, 11, 0, 0, 0, DateTimeKind.Utc), 1, 5, 4, 4, 3 },
                { 3, "Bon lloc", new DateTime(2026, 10, 15, 12, 0, 0, 0, DateTimeKind.Utc), 1, 4, 4, 3, 4 },
                { 4, "Molt recomanable", new DateTime(2026, 10, 15, 13, 0, 0, 0, DateTimeKind.Utc), 1, 5, 5, 4, 5 },
                { 5, "Correcte", new DateTime(2026, 10, 16, 10, 0, 0, 0, DateTimeKind.Utc), 2, 3, 3, 2, 1 },
                { 6, "Bastant net", new DateTime(2026, 10, 16, 11, 0, 0, 0, DateTimeKind.Utc), 2, 4, 3, 3, 3 },
                { 7, "Lloc tranquil", new DateTime(2026, 10, 16, 12, 0, 0, 0, DateTimeKind.Utc), 3, 3, 4, 4, 1 },
                { 8, "Es pot millorar", new DateTime(2026, 10, 16, 13, 0, 0, 0, DateTimeKind.Utc), 3, 2, 3, 4, 2 },
                { 9, "Bones instal·lacions", new DateTime(2026, 10, 17, 10, 0, 0, 0, DateTimeKind.Utc), 4, 5, 4, 5, 5 },
                { 10, "Molt correcte", new DateTime(2026, 10, 17, 11, 0, 0, 0, DateTimeKind.Utc), 4, 4, 4, 4, 3 },
                { 11, "Molt agradable", new DateTime(2026, 10, 17, 12, 0, 0, 0, DateTimeKind.Utc), 6, 5, 5, 4, 4 },
                { 12, "Bon ambient", new DateTime(2026, 10, 17, 13, 0, 0, 0, DateTimeKind.Utc), 6, 4, 5, 3, 2 },
                { 13, "Ben cuidat", new DateTime(2026, 10, 18, 10, 0, 0, 0, DateTimeKind.Utc), 7, 4, 4, 5, 1 },
                { 14, "Acceptable", new DateTime(2026, 10, 18, 11, 0, 0, 0, DateTimeKind.Utc), 8, 3, 4, 3, 4 },
                { 15, "Bona experiència", new DateTime(2026, 10, 18, 12, 0, 0, 0, DateTimeKind.Utc), 9, 4, 3, 3, 5 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Llocs",
            keyColumn: "LlocID",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Llocs",
            keyColumn: "LlocID",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 11);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 12);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 13);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 14);

        migrationBuilder.DeleteData(
            table: "Ressenyes",
            keyColumn: "IdRessenya",
            keyValue: 15);

        migrationBuilder.DeleteData(
            table: "Llocs",
            keyColumn: "LlocID",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Llocs",
            keyColumn: "LlocID",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Llocs",
            keyColumn: "LlocID",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Llocs",
            keyColumn: "LlocID",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Llocs",
            keyColumn: "LlocID",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Llocs",
            keyColumn: "LlocID",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Llocs",
            keyColumn: "LlocID",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "Llocs",
            keyColumn: "LlocID",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "Usuaris",
            keyColumn: "UsuariID",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Usuaris",
            keyColumn: "UsuariID",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Usuaris",
            keyColumn: "UsuariID",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Usuaris",
            keyColumn: "UsuariID",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Usuaris",
            keyColumn: "UsuariID",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Zones",
            keyColumn: "IdZona",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Zones",
            keyColumn: "IdZona",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Zones",
            keyColumn: "IdZona",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Zones",
            keyColumn: "IdZona",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "Zones",
            keyColumn: "IdZona",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "Zones",
            keyColumn: "IdZona",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "Zones",
            keyColumn: "IdZona",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Zones",
            keyColumn: "IdZona",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Zones",
            keyColumn: "IdZona",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Zones",
            keyColumn: "IdZona",
            keyValue: 1);
    }
}
