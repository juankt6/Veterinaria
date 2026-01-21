using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Paciente
{
    [Key]
    public int IdPaciente { get; set; }

    public int IdCliente { get; set; }

    public string Nombre { get; set; } = null!;

    public int IdEspecie { get; set; }

    public int? IdRaza { get; set; }

    public string Sexo { get; set; } = null!;

    public DateOnly? FechaNacimiento { get; set; }

    public string? Color { get; set; }

    public decimal? PesoKg { get; set; }

    public bool Esterilizado { get; set; }

    public string? Microchip { get; set; }

    public string? Observaciones { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Atencion> Atencions { get; set; } = new List<Atencion>();

    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Especie IdEspecieNavigation { get; set; } = null!;

    public virtual Raza? IdRazaNavigation { get; set; }

    public virtual ICollection<Vacunacion> Vacunacions { get; set; } = new List<Vacunacion>();
}
