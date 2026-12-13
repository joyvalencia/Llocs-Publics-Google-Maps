using NetTopologySuite.Geometries;

namespace CMaps.Data;

public static class Geo
{
    public static Point Punt(double latitud, double longitud)
    {
        return new Point(longitud, latitud) { SRID = 4326 };
    }
}