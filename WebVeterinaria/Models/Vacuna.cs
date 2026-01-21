using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Vacuna
{
    [Key]

    public int IdVacuna { get; set; }

    public string Nombre { get; set; } = null!;

    public string? EspecieObjetivo { get; set; }

    public int? PeriodicidadMeses { get; set; }

    public virtual ICollection<Vacunacion> Vacunacions { get; set; } = new List<Vacunacion>();
}
