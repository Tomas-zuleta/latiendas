using AutoMapper;
using LaTiendaApi.DTOs;
using LaTiendaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LaTiendaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly Latienda1Context dbContext;
        private readonly IMapper mapper;

        public ProductoController(Latienda1Context context, IMapper mapper)
        {
            dbContext = context;
            this.mapper = mapper;
        }

        [HttpGet("Lista")]
        public IActionResult Lista()
        {
            try
            {
                var lista = dbContext.Productos
                    .Include(p => p.objCategoria)
                    .ToList();

                var listaDto = mapper.Map<List<ProductoDto>>(lista);

                return Ok(new
                {
                    msj = "ok",
                    response = listaDto
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    msj = ex.Message
                });
            }
        }

        [HttpGet("Obtener/{idProducto:int}")]
        public IActionResult Obtener(int idProducto)
        {
            try
            {
                var producto = dbContext.Productos
                    .Include(p => p.objCategoria)
                    .FirstOrDefault(p => p.IdProducto == idProducto);

                if (producto == null)
                {
                    return NotFound(new
                    {
                        msj = "Producto no encontrado"
                    });
                }

                var dto = mapper.Map<ProductoDto>(producto);

                return Ok(new
                {
                    msj = "ok",
                    response = dto
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    msj = ex.Message
                });
            }
        }

        [HttpPost("Guardar")]
        public IActionResult Guardar([FromBody] ProductoCreateDto dto)
        {
            try
            {
                var producto = mapper.Map<Producto>(dto);

                dbContext.Productos.Add(producto);
                dbContext.SaveChanges();

                return Created("", new
                {
                    msj = "ok",
                    response = producto
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    msj = ex.Message
                });
            }
        }

        [HttpPut("Editar/{idProducto:int}")]
        public IActionResult Editar(int idProducto, [FromBody] ProductoCreateDto dto)
        {
            try
            {
                var producto = dbContext.Productos.FirstOrDefault(x => x.IdProducto == idProducto);

                if (producto == null)
                {
                    return NotFound(new
                    {
                        msj = "Producto no encontrado"
                    });
                }

                producto.IdCategoria = dto.IdCategoria;
                producto.Nombre = dto.Nombre;
                producto.Precio = dto.Precio;
                producto.Stock = dto.Stock;
                producto.Estado = dto.Estado;

                dbContext.SaveChanges();

                return Ok(new
                {
                    msj = "ok"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    msj = ex.Message
                });
            }
        }

        [HttpDelete("Eliminar/{idProducto:int}")]
        public IActionResult Eliminar(int idProducto)
        {
            try
            {
                var producto = dbContext.Productos.FirstOrDefault(x => x.IdProducto == idProducto);

                if (producto == null)
                {
                    return NotFound(new
                    {
                        msj = "Producto no encontrado"
                    });
                }

                dbContext.Productos.Remove(producto);
                dbContext.SaveChanges();

                return Ok(new
                {
                    msj = "ok"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    msj = ex.Message
                });
            }
        }
    }
}