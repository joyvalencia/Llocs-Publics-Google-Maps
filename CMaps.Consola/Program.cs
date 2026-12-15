using CMaps.Data;
using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using CMaps.Data.Serveis;
using Microsoft.EntityFrameworkCore;

using var ctx = new CMapsContext();

ctx.Database.EnsureDeleted();
ctx.Database.Migrate();

var llocs = new LlocService(ctx);
var ressenyes = new RessenyaService(ctx);
var zones = new ZonaService(ctx);
var usuaris = new UsuariService(ctx);

//mostrar arbol completo de zonas Recursiva
void MostrarZona(Zona zona, int nivell)
{
    Console.WriteLine(new string(' ', nivell * 4) + zona.Nom);

    foreach (var subzona in zona.Subzones)
    {
        MostrarZona(subzona, nivell + 1);
    }
}

Console.WriteLine("=== ARBRE DE ZONES ===");

foreach (var zona in zones.Arrels())
{
    MostrarZona(zona, 0);
}

Console.WriteLine("\n=== LLISTAT DE LLOCS ===");

var llistat = llocs.Llistat(null, "Parc", null, 1, 20);

Console.WriteLine($"Total: {llistat.Total}");

foreach (var lloc in llistat.Elements)
{
    Console.WriteLine($"{lloc.Nom} - Ressenyes: {lloc.Ressenyes.Count}");
}


// Mostrar detall i mitjanes
Console.WriteLine("\n=== DETALL I MITJANES ===");

void MostrarDetall(int idLloc)
{
    var lloc = llocs.Detall(idLloc);
    var mitjanes = llocs.PuntuacioMitjana(idLloc);

    Console.WriteLine($"Nom: {lloc.Nom}");
    Console.WriteLine($"Zona: {lloc.Zona.Nom}");
    Console.WriteLine($"Creador: {lloc.Creador.NomUsuari}");
    Console.WriteLine($"Neteja: {mitjanes.Neteja?.ToString() ?? "null"}");
    Console.WriteLine($"Olor: {mitjanes.Olor?.ToString() ?? "null"}");
    Console.WriteLine($"Privacitat: {mitjanes.Privacitat?.ToString() ?? "null"}");
    Console.WriteLine($"Global: {mitjanes.Global?.ToString() ?? "null"}");
}

MostrarDetall(1);
MostrarDetall(5);

// Afegir una ressenya correcta
Console.WriteLine("\n=== NOVA RESSENYA ===");

var autor = ctx.Usuaris.Find(3)!;

Console.WriteLine($"Karma abans: {autor.Karma}");

var nova = ressenyes.Afegir(7, 3, new Ressenya
{
    Neteja = 4,
    Olor = 5,
    Privacitat = 4,
    Comentari = "Molt bon lloc"
});

Console.WriteLine($"Ressenya creada per: {nova.Usuari.NomUsuari}");
Console.WriteLine($"Karma després: {autor.Karma}");


// Comprovar les excepcions
Console.WriteLine("\n=== PROVES D'ERRORS ===");

void Prova(string que, Action accio)
{
    try
    {
        accio();
        Console.WriteLine($"{que}: no ha fallat!");
    }
    catch (CMapsException e)
    {
        Console.WriteLine($"{que}: {e.GetType().Name} - {e.Message}");
    }
}

//PRUEBAS
Prova("Duplicada", () => ressenyes.Afegir(1, 2, new Ressenya
{
    Neteja = 4, Olor = 4, Privacitat = 4
}));

Prova("Lloc propi", () => ressenyes.Afegir(1, 1, new Ressenya
{
    Neteja = 4, Olor = 4, Privacitat = 4
}));

Prova("Criteri fora de rang", () => ressenyes.Afegir(5, 3, new Ressenya
{
    Neteja = 8, Olor = 4, Privacitat = 4
}));

Prova("Lloc inexistent", () => ressenyes.Afegir(999, 3, new Ressenya
{
    Neteja = 4, Olor = 4, Privacitat = 4
}));

Prova("Lloc tancat", () => ressenyes.Afegir(10, 3, new Ressenya
{
    Neteja = 4, Olor = 4, Privacitat = 4
}));


// Mostrar les millors ressenyes
Console.WriteLine("\n=== MILLORS RESSENYES ===");

var resultat = ressenyes.DeLloc(1, "millors", 1, 20);

foreach (var r in resultat.Elements)
{
    Console.WriteLine($"{r.Usuari.NomUsuari} - Nota: " +
                      $"{(r.Neteja + r.Olor + r.Privacitat) / 3.0:F2}");
}


// Mostrar llistat d'usuaris
Console.WriteLine("\n=== LLISTAT D'USUARIS ===");

foreach (var u in usuaris.Llistat())
{
    Console.WriteLine($"{u.Usuari.NomUsuari} - " +
                      $"Ressenyes: {u.NumRessenyes} - " +
                      $"Llocs creats: {u.NumLlocsCreats}");
}