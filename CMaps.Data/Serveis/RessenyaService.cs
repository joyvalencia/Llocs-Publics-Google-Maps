using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

public class RessenyaService
{
    private readonly CMapsContext ctx;

    public RessenyaService(CMapsContext ctx)
    {
        this.ctx = ctx;
    }
    
    //afegir ressenya
    public Ressenya Afegir(int idLloc, int idUsuari, Ressenya r)
    {
        var lloc = ctx.Llocs.Find(idLloc);
        var usuari = ctx.Usuaris.Find(idUsuari);

        if (lloc == null || usuari == null)
            throw new NoTrobatException("El lloc o l'usuari no existeix");

        if (lloc.Estat == Estat.TANCAT)
            throw new ConflicteException("El lloc està tancat");

        if (lloc.IdCreador == idUsuari)
            throw new ProhibitException("No pots ressenyar el teu propi lloc");

        if (ctx.Ressenyes.Any(x => x.LlocId == idLloc
                                   && x.UsuariID == idUsuari))
            throw new ConflicteException("La ressenya ja existeix");

        if (r.Neteja < 1 || r.Neteja > 5 ||
            r.Olor < 1 || r.Olor > 5 ||
            r.Privacitat < 1 || r.Privacitat > 5)
            throw new DadesInvalidesException("Els criteris han de ser entre 1 i 5");

        r.LlocId = idLloc;
        r.UsuariID = idUsuari;
        r.Data = DateTime.UtcNow;
        r.Usuari = usuari;

        usuari.Karma += 2;

        ctx.Ressenyes.Add(r);
        ctx.SaveChanges();

        return r;
    }
    
    //consultar ressenyes de lloc
    public (List<Ressenya> Elements, int Total) DeLloc(
        int idLloc, string? ordre, int pagina, int mida)
    {
        if (!ctx.Llocs.Any(l => l.LlocID == idLloc))
            throw new NoTrobatException("El lloc no existeix");

        IQueryable<Ressenya> q = ctx.Ressenyes
            .Where(r => r.LlocId == idLloc)
            .Include(r => r.Usuari);

        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;

        int total = q.Count();

        if (ordre == "millors")
            q = q.OrderByDescending(r => r.Neteja + r.Olor + r.Privacitat);
        else if (ordre == "pitjors")
            q = q.OrderBy(r => r.Neteja + r.Olor + r.Privacitat);
        else
            q = q.OrderByDescending(r => r.Data);

        var elements = q
            .Skip((pagina - 1) * mida)
            .Take(mida)
            .ToList();

        return (elements, total);
    }
}