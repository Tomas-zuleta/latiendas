
using LaTiendaAPI.DTOs;
using LaTiendaAPI.DTOs.Auth;
using LaTiendaAPI.Helpers;
using LaTiendaApi.Models;
using LaTiendaApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace LaTiendaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly Latienda1Context _context;
        private readonly JwtService _jwtService;

        public AuthController(Latienda1Context context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        // LOGIN
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto request)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (usuario == null)
                return Unauthorized(new { msj = "Usuario no encontrado" });

            if (!PasswordHelper.VerifyPassword(
                request.Password,
                usuario.PasswordHash,
                usuario.PasswordSalt))
            {
                return Unauthorized(new { msj = "Contraseña incorrecta" });
            }

            var roles = usuario.UsuarioRoles
                .Select(ur => ur.Rol.Nombre)
                .ToList();

            var token = _jwtService.GenerateToken(usuario, roles);

            return Ok(new LoginResponseDto
            {
                Token = token,
                Nombre = usuario.Nombre,
                Roles = roles
            });
        }

        // REGISTRO
        [HttpPost("Registrar")]
        public async Task<ActionResult> Registrar(RegisterRequestDto request)
        {
            // Verificar si el correo ya existe
            var existeEmail = await _context.Usuarios
                .AnyAsync(u => u.Email == request.Email);

            if (existeEmail)
            {
                return BadRequest(new
                {
                    msj = "El email ya está registrado"
                });
            }

            // Crear hash y salt
            PasswordHelper.CreatePasswordHash(
                request.Password,
                out byte[] passwordHash,
                out byte[] passwordSalt);

            // Crear usuario
            var usuario = new Usuario
            {
                TipoDoc = request.TipoDoc,
                NroDoc = request.NroDoc,
                Nombre = request.Nombre,
                Email = request.Email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt
            };

            // Asignar roles
            foreach (var rolId in request.Roles)
            {
                usuario.UsuarioRoles.Add(new UsuarioRole
                {
                    RolId = rolId
                });
            }

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                msj = "Usuario registrado correctamente"
            });
        }
    }
}

