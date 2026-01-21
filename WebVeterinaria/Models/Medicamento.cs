using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Medicamento
{
    [Key]
    public int IdMedicamento { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Forma { get; set; }

    public string? Concentracion { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<RecetaDetalle> RecetaDetalles { get; set; } = new List<RecetaDetalle>();
}
