using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data;

public class Seed
{
    public static void Aplicar(ModelBuilder mb)
    {
        //zona
        mb.Entity<Zona>().HasData(
            new Zona { IdZona = 1, Nom = "Catalunya", Tipus = TipusZona.PAIS, IdZonaPare = null },
            new Zona { IdZona = 2, Nom = "Vallès Occidental", Tipus = TipusZona.COMARCA, IdZonaPare = 1 },

            new Zona { IdZona = 3, Nom = "Sabadell", Tipus = TipusZona.MUNICIPI, IdZonaPare = 2 },
            new Zona { IdZona = 4, Nom = "Terrassa", Tipus = TipusZona.MUNICIPI, IdZonaPare = 2 },

            new Zona { IdZona = 5, Nom = "Centre", Tipus = TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 6, Nom = "Can Rull", Tipus = TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 7, Nom = "Creu Alta", Tipus = TipusZona.BARRI, IdZonaPare = 3 },

            new Zona { IdZona = 8, Nom = "Centre", Tipus = TipusZona.BARRI, IdZonaPare = 4 },
            new Zona { IdZona = 9, Nom = "Ca n'Aurell", Tipus = TipusZona.BARRI, IdZonaPare = 4 },
            new Zona { IdZona = 10, Nom = "Sant Pere", Tipus = TipusZona.BARRI, IdZonaPare = 4 }
        );
        
        //usuari
        mb.Entity<Usuari>().HasData(
            new Usuari
            {
                UsuariID = 1,
                NomUsuari = "Anna",
                Email = "anna@example.com",
                DataRegistre = new DateTime(2026, 10, 1, 9, 0, 0, DateTimeKind.Utc),
                Karma = 6
            },
            new Usuari
            {
                UsuariID = 2,
                NomUsuari = "Marc",
                Email = "marc@example.com",
                DataRegistre = new DateTime(2026, 10, 2, 9, 0, 0, DateTimeKind.Utc),
                Karma = 6
            },
            new Usuari
            {
                UsuariID = 3,
                NomUsuari = "Laura",
                Email = "laura@example.com",
                DataRegistre = new DateTime(2026, 10, 3, 9, 0, 0, DateTimeKind.Utc),
                Karma = 6
            },
            new Usuari
            {
                UsuariID = 4,
                NomUsuari = "Pau",
                Email = "pau@example.com",
                DataRegistre = new DateTime(2026, 10, 4, 9, 0, 0, DateTimeKind.Utc),
                Karma = 6
            },
            new Usuari
            {
                UsuariID = 5,
                NomUsuari = "Marta",
                Email = "marta@example.com",
                DataRegistre = new DateTime(2026, 10, 5, 9, 0, 0, DateTimeKind.Utc),
                Karma = 6
            }
        );
        
        //lloc
        mb.Entity<LlocPublic>().HasData(
            new LlocPublic
            {
                LlocID = 1,
                Nom = "Parc de Catalunya",
                Adreca = "Avinguda de Francesc Macià",
                Tipus = TipusLloc.PUBLIC,
                Ubicacio = Geo.Punt(41.5500, 2.0940),
                EsGratuit = true,
                Preu = 0m,
                Accessible = true,
                TeCanviador = false,
                Unisex = true,
                Horari = "24 hores",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 10, 9, 0, 0, DateTimeKind.Utc),
                ZonaId = 7,
                IdCreador = 1
            },
            new LlocPublic
            {
                LlocID = 2,
                Nom = "Estació Sabadell Centre",
                Adreca = "Plaça d'Antoni Llonch",
                Tipus = TipusLloc.ESTACIO,
                Ubicacio = Geo.Punt(41.5432, 2.1164),
                EsGratuit = true,
                Preu = 0m,
                Accessible = true,
                TeCanviador = false,
                Unisex = true,
                Horari = "06:00 - 23:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 10, 9, 0, 0, DateTimeKind.Utc),
                ZonaId = 5,
                IdCreador = 2
            },
            new LlocPublic
            {
                LlocID = 3,
                Nom = "Parc de Can Rull",
                Adreca = "Can Rull",
                Tipus = TipusLloc.PUBLIC,
                Ubicacio = Geo.Punt(41.5540, 2.0870),
                EsGratuit = true,
                Preu = 0m,
                Accessible = false,
                TeCanviador = false,
                Unisex = true,
                Horari = "24 hores",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 10, 9, 0, 0, DateTimeKind.Utc),
                ZonaId = 6,
                IdCreador = 3
            },
            new LlocPublic
            {
                LlocID = 4,
                Nom = "Mercat Central de Sabadell",
                Adreca = "Plaça del Mercat",
                Tipus = TipusLloc.LAVABO,
                Ubicacio = Geo.Punt(41.5475, 2.1050),
                EsGratuit = false,
                Preu = 0.50m,
                Accessible = true,
                TeCanviador = true,
                Unisex = false,
                Horari = "08:00 - 20:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 10, 9, 0, 0, DateTimeKind.Utc),
                ZonaId = 5,
                IdCreador = 4
            },
            new LlocPublic
            {
                LlocID = 5,
                Nom = "Plaça de la Creu Alta",
                Adreca = "Plaça de la Creu Alta",
                Tipus = TipusLloc.PUBLIC,
                Ubicacio = Geo.Punt(41.5560, 2.1040),
                EsGratuit = true,
                Preu = 0m,
                Accessible = true,
                TeCanviador = false,
                Unisex = true,
                Horari = "24 hores",
                Estat = Estat.PENDENT_REVISIO,
                DataAlta = new DateTime(2026, 10, 10, 9, 0, 0, DateTimeKind.Utc),
                ZonaId = 7,
                IdCreador = 5
            },
            new LlocPublic
            {
                LlocID = 6,
                Nom = "Parc de Vallparadís",
                Adreca = "Parc de Vallparadís",
                Tipus = TipusLloc.PUBLIC,
                Ubicacio = Geo.Punt(41.5630, 2.0190),
                EsGratuit = true,
                Preu = 0m,
                Accessible = true,
                TeCanviador = false,
                Unisex = true,
                Horari = "24 hores",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 10, 9, 0, 0, DateTimeKind.Utc),
                ZonaId = 10,
                IdCreador = 1
            },
            new LlocPublic
            {
                LlocID = 7,
                Nom = "Mercat de la Independència",
                Adreca = "Raval de Montserrat",
                Tipus = TipusLloc.LAVABO,
                Ubicacio = Geo.Punt(41.5634, 2.0090),
                EsGratuit = false,
                Preu = 1.00m,
                Accessible = true,
                TeCanviador = true,
                Unisex = false,
                Horari = "08:00 - 20:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 10, 9, 0, 0, DateTimeKind.Utc),
                ZonaId = 8,
                IdCreador = 2
            },
            new LlocPublic
            {
                LlocID = 8,
                Nom = "Parc de Sant Jordi",
                Adreca = "Ca n'Aurell",
                Tipus = TipusLloc.PUBLIC,
                Ubicacio = Geo.Punt(41.5620, 2.0035),
                EsGratuit = true,
                Preu = 0m,
                Accessible = false,
                TeCanviador = false,
                Unisex = true,
                Horari = "08:00 - 21:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 10, 9, 0, 0, DateTimeKind.Utc),
                ZonaId = 9,
                IdCreador = 3
            },
            new LlocPublic
            {
                LlocID = 9,
                Nom = "Estació Terrassa Nord",
                Adreca = "Plaça de l'Estació del Nord",
                Tipus = TipusLloc.ESTACIO,
                Ubicacio = Geo.Punt(41.5700, 2.0130),
                EsGratuit = true,
                Preu = 0m,
                Accessible = true,
                TeCanviador = false,
                Unisex = true,
                Horari = "06:00 - 23:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 10, 9, 0, 0, DateTimeKind.Utc),
                ZonaId = 10,
                IdCreador = 4
            },
            new LlocPublic
            {
                LlocID = 10,
                Nom = "Plaça Vella",
                Adreca = "Plaça Vella",
                Tipus = TipusLloc.PUBLIC,
                Ubicacio = Geo.Punt(41.5613, 2.0120),
                EsGratuit = true,
                Preu = 0m,
                Accessible = true,
                TeCanviador = false,
                Unisex = true,
                Horari = "24 hores",
                Estat = Estat.TANCAT,
                DataAlta = new DateTime(2026, 10, 10, 9, 0, 0, DateTimeKind.Utc),
                ZonaId = 8,
                IdCreador = 5
            }
        );
        
        //ressenya
        mb.Entity<Ressenya>().HasData(
            new Ressenya
            {
                IdRessenya = 1,
                LlocId = 1,
                UsuariID = 2,
                Neteja = 4,
                Olor = 5,
                Privacitat = 3,
                Comentari = "Molt net i tranquil",
                Data = new DateTime(2026, 10, 15, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 2, LlocId = 1, UsuariID = 3,
                Neteja = 5, Olor = 4, Privacitat = 4,
                Comentari = "Molt agradable",
                Data = new DateTime(2026, 10, 15, 11, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 3, LlocId = 1, UsuariID = 4,
                Neteja = 4, Olor = 4, Privacitat = 3,
                Comentari = "Bon lloc",
                Data = new DateTime(2026, 10, 15, 12, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 4, LlocId = 1, UsuariID = 5,
                Neteja = 5, Olor = 5, Privacitat = 4,
                Comentari = "Molt recomanable",
                Data = new DateTime(2026, 10, 15, 13, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 5, LlocId = 2, UsuariID = 1,
                Neteja = 3, Olor = 3, Privacitat = 2,
                Comentari = "Correcte",
                Data = new DateTime(2026, 10, 16, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 6, LlocId = 2, UsuariID = 3,
                Neteja = 4, Olor = 3, Privacitat = 3,
                Comentari = "Bastant net",
                Data = new DateTime(2026, 10, 16, 11, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 7, LlocId = 3, UsuariID = 1,
                Neteja = 3, Olor = 4, Privacitat = 4,
                Comentari = "Lloc tranquil",
                Data = new DateTime(2026, 10, 16, 12, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 8, LlocId = 3, UsuariID = 2,
                Neteja = 2, Olor = 3, Privacitat = 4,
                Comentari = "Es pot millorar",
                Data = new DateTime(2026, 10, 16, 13, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 9, LlocId = 4, UsuariID = 5,
                Neteja = 5, Olor = 4, Privacitat = 5,
                Comentari = "Bones instal·lacions",
                Data = new DateTime(2026, 10, 17, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 10, LlocId = 4, UsuariID = 3,
                Neteja = 4, Olor = 4, Privacitat = 4,
                Comentari = "Molt correcte",
                Data = new DateTime(2026, 10, 17, 11, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 11, LlocId = 6, UsuariID = 4,
                Neteja = 5, Olor = 5, Privacitat = 4,
                Comentari = "Molt agradable",
                Data = new DateTime(2026, 10, 17, 12, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 12, LlocId = 6, UsuariID = 2,
                Neteja = 4, Olor = 5, Privacitat = 3,
                Comentari = "Bon ambient",
                Data = new DateTime(2026, 10, 17, 13, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 13, LlocId = 7, UsuariID = 1,
                Neteja = 4, Olor = 4, Privacitat = 5,
                Comentari = "Ben cuidat",
                Data = new DateTime(2026, 10, 18, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 14, LlocId = 8, UsuariID = 4,
                Neteja = 3, Olor = 4, Privacitat = 3,
                Comentari = "Acceptable",
                Data = new DateTime(2026, 10, 18, 11, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 15, LlocId = 9, UsuariID = 5,
                Neteja = 4, Olor = 3, Privacitat = 3,
                Comentari = "Bona experiència",
                Data = new DateTime(2026, 10, 18, 12, 0, 0, DateTimeKind.Utc)
            }
        );
          
    }
}