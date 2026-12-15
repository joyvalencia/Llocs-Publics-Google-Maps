using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

public record UsuariResum(Usuari Usuari, int NumRessenyes,
    int NumLlocsCreats);

public class UsuariService
{
    private readonly CMapsContext ctx;

    public UsuariService(CMapsContext ctx)
    {
        this.ctx = ctx;
    }

    public List<UsuariResum> Llistat()
    {
        return ctx.Usuaris
            .Select(u => new UsuariResum(
                u,
                u.Ressenyes.Count(),
                u.Llocs.Count()))
            .ToList();
    }

    public bool Existeix(int idUsuari)
    {
        return ctx.Usuaris.Any(u => u.UsuariID == idUsuari);
    }
}