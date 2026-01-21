using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Veterinario
{
    [Key]

    public int IdVeterinario { get; set; }

    public string? Cedula { get; set; }

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public int? IdEspecialidad { get; set; }

    public DateOnly? FechaIngreso { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Atencion> Atencions { get; set; } = new List<Atencion>();

    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();

    public virtual EspecialidadVet? IdEspecialidadNavigation { get; set; }
}
