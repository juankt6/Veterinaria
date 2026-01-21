using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Tratamiento
{
    [Key]
    public int IdTratamiento { get; set; }

    public int IdAtencion { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? Indicaciones { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public virtual Atencion IdAtencionNavigation { get; set; } = null!;
}
