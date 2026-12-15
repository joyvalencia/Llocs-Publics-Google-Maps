using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

public record Mitjanes(double? Neteja, double? Olor,
    double? Privacitat, double? Global);

public class LlocService
{
    private readonly CMapsContext ctx;

    public LlocService(CMapsContext ctx)
    {
        this.ctx = ctx;
    }
    
    //llistat
    public (List<LlocPublic> Elements, int Total) Llistat(
        int? idZona, string? cerca, TipusLloc? tipus,
        int pagina, int mida)
    {
        var q = ctx.Llocs.AsQueryable();

        if (idZona.HasValue)
            q = q.Where(l => l.ZonaId == idZona.Value);

        if (!string.IsNullOrWhiteSpace(cerca))
            q = q.Where(l => EF.Functions.Like(l.Nom, $"%{cerca}%"));

        if (tipus.HasValue)
            q = q.Where(l => l.Tipus == tipus.Value);

        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;

        int total = q.Count();

        var elements = q.Include(l => l.Ressenyes)
            .OrderBy(l => l.Nom)
            .Skip((pagina - 1) * mida)
            .Take(mida)
            .ToList();

        return (elements, total);
    }
    
    //detall
    public LlocPublic Detall(int idLloc)
    {
        var lloc = ctx.Llocs
            .Include(l => l.Zona)
            .Include(l => l.Creador)
            .Include(l => l.Ressenyes)
            .FirstOrDefault(l => l.LlocID == idLloc);

        if (lloc == null)
            throw new NoTrobatException("El lloc no existeix");

        return lloc;
    }
    
    //mitjanes
    public Mitjanes PuntuacioMitjana(int idLloc)
    {
        var q = ctx.Ressenyes.Where(r => r.LlocId == idLloc);

        double? neteja = q.Average(r => (double?)r.Neteja);
        double? olor = q.Average(r => (double?)r.Olor);
        double? privacitat = q.Average(r => (double?)r.Privacitat);

        double? global = (neteja + olor + privacitat) / 3;

        return new Mitjanes(neteja, olor, privacitat, global);
    }
}