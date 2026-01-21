using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;    

namespace WebVeterinaria.Models;

public partial class Atencion
{
    [Key]
    public int IdAtencion { get; set; }

    public int? IdCita { get; set; }

    public int IdPaciente { get; set; }

    public int IdVeterinario { get; set; }

    public DateTime FechaHora { get; set; }

    public decimal? TemperaturaC { get; set; }

    public decimal? PesoKg { get; set; }

    public int? FrecCardiaca { get; set; }

    public int? FrecResp { get; set; }

    public string? Observacion { get; set; }

    public virtual ICollection<Diagnostico> Diagnosticos { get; set; } = new List<Diagnostico>();

    public virtual ICollection<FacturaDetalle> FacturaDetalles { get; set; } = new List<FacturaDetalle>();

    public virtual Citum? IdCitaNavigation { get; set; }

    public virtual Paciente IdPacienteNavigation { get; set; } = null!;

    public virtual Veterinario IdVeterinarioNavigation { get; set; } = null!;

    public virtual ICollection<MovInventario> MovInventarios { get; set; } = new List<MovInventario>();

    public virtual ICollection<Recetum> Receta { get; set; } = new List<Recetum>();

    public virtual ICollection<Tratamiento> Tratamientos { get; set; } = new List<Tratamiento>();

    public virtual ICollection<Vacunacion> Vacunacions { get; set; } = new List<Vacunacion>();
}
