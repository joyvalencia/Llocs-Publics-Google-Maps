using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

public class ZonaService
{
    private readonly CMapsContext ctx;

    public ZonaService(CMapsContext ctx)
    {
        this.ctx = ctx;
    }

    public List<Zona> Arrels()
    {
        var zones = ctx.Zones.ToList();

        return zones.Where(z => z.IdZonaPare == null)
            .ToList();
    }
}