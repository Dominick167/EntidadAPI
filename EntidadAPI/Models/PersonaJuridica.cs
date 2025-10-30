using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace EntidadAPI.Models;

[Table("PersonaJuridica")]
public partial class PersonaJuridica
{
    [Key]
    public int IdJuridica { get; set; }

    public int IdPersona { get; set; }

    [StringLength(100)]
    public string RazonSocial { get; set; } = null!;

    [StringLength(100)]
    public string? Email { get; set; }

    [ForeignKey("IdPersona")]
    [InverseProperty("PersonaJuridicas")]

    [JsonIgnore]
    public virtual Persona IdPersonaNavigation { get; set; } = null!;
}
