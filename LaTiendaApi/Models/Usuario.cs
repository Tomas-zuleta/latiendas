using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;  // ← agregar este using

namespace LaTiendaApi.Models;

public partial class Usuario
{
    [Key]  // ← agregar esto
    public int UsuarioId { get; set; }

    public string TipoDoc { get; set; } = null!;
    public string NroDoc { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string Email { get; set; } = null!;
    public byte[] PasswordHash { get; set; } = null!;
    public byte[] PasswordSalt { get; set; } = null!;

    public virtual ICollection<UsuarioRole> UsuarioRoles { get; set; } = new List<UsuarioRole>();
}