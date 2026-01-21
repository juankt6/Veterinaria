using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Diagnostico
{
    [Key]
    public int IdDiagnostico { get; set; }

    public int IdAtencion { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? Severidad { get; set; }

    public virtual Atencion IdAtencionNavigation { get; set; } = null!;
}
