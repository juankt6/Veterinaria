using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class RecetaDetalle
{
    [Key]
    public int IdRecetaDetalle { get; set; }

    public int IdReceta { get; set; }

    public int IdMedicamento { get; set; }

    public string Dosis { get; set; } = null!;

    public string Frecuencia { get; set; } = null!;

    public string Duracion { get; set; } = null!;

    public string? Via { get; set; }

    public virtual Medicamento IdMedicamentoNavigation { get; set; } = null!;

    public virtual Recetum IdRecetaNavigation { get; set; } = null!;
}
