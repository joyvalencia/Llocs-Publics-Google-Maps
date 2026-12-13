using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CMaps.Data;

public class UtcConverter : ValueConverter<DateTime, DateTime>
{
    public UtcConverter() : base(
        d => d.ToUniversalTime(),
        d => DateTime.SpecifyKind(d, DateTimeKind.Utc))
    {
    }
}