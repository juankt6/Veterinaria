using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Especie
{
    [Key]
    public int IdEspecie { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Paciente> Pacientes { get; set; } = new List<Paciente>();

    public virtual ICollection<Raza> Razas { get; set; } = new List<Raza>();
}
