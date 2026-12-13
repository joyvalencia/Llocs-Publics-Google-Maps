using System.ComponentModel.DataAnnotations;

namespace CMaps.Data.Entitats;

public class Zona
{
    [Key]
    public int IdZona { get; set; }

    [Required]
    [MaxLength(80)]
    public string Nom { get; set; }

    public TipusZona Tipus { get; set; }

    public int? IdZonaPare { get; set; }
    public virtual Zona? ZonaPare { get; set; }

    public virtual ICollection<Zona> Subzones { get; set; }

    public virtual ICollection<LlocPublic> Llocs { get; set; }

    public Zona()
    {
        Subzones = new HashSet<Zona>();
        Llocs = new HashSet<LlocPublic>();
    }
}