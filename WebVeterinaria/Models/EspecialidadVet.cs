using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class EspecialidadVet
{
    [Key]
    public int IdEspecialidad { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Veterinario> Veterinarios { get; set; } = new List<Veterinario>();
}
