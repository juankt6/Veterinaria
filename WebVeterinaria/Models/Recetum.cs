using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Recetum
{
    [Key]
    public int IdReceta { get; set; }

    public int IdAtencion { get; set; }

    public DateTime FechaEmision { get; set; }

    public string? Observaciones { get; set; }

    public virtual Atencion IdAtencionNavigation { get; set; } = null!;

    public virtual ICollection<RecetaDetalle> RecetaDetalles { get; set; } = new List<RecetaDetalle>();
}
