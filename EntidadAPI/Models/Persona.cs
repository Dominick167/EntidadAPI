using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EntidadAPI.Models;

[Table("Persona")]
public partial class Persona
{
    [Key]
    public int IdPersona { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string TipoPersona { get; set; } = null!;

    [InverseProperty("IdPersonaNavigation")]
    public virtual ICollection<PersonaJuridica> PersonaJuridicas { get; set; } = new List<PersonaJuridica>();

    [InverseProperty("IdPersonaNavigation")]
    public virtual ICollection<PersonaNatural> PersonaNaturals { get; set; } = new List<PersonaNatural>();

    [InverseProperty("IdPersonaNavigation")]
    public virtual ICollection<Telefono> Telefonos { get; set; } = new List<Telefono>();
}
