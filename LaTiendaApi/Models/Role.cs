using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;  // ← agregar este using
using LaTiendaApi.Models;

namespace LaTiendaApi.ModelsTemp;

public partial class Role
{
    [Key]  // ← agregar esto
    public int RolId { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<UsuarioRole> UsuarioRoles { get; set; } = new List<UsuarioRole>();
}
