using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Services.Interface;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentaController : ControllerBase
    {
        private readonly IVentaService _ventaService;

        public VentaController(IVentaService ventaService)
        {
            _ventaService = ventaService;
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarVenta([FromBody] RegistrarVentaRequest venta)
        {
            if (venta == null)
                return BadRequest(new { error = "El cuerpo de la solicitud está vacío o mal formado." });

            var errores = new List<string>();

            if (string.IsNullOrWhiteSpace(venta.Nomb_Cliente))
                errores.Add("El campo 'nomb_cliente' es obligatorio.");

            if (venta.IdEmpleado <= 0)
                errores.Add("El campo 'idEmpleado' debe ser un entero positivo.");

            if (string.IsNullOrWhiteSpace(venta.Observaciones))
                errores.Add("El campo 'observaciones' es obligatorio.");

            if (venta.DetallesVenta == null || venta.DetallesVenta.Count == 0)
                errores.Add("Debe incluir al menos un detalle de venta.");

            else
            {
                for (int i = 0; i < venta.DetallesVenta.Count; i++)
                {
                    var d = venta.DetallesVenta[i];
                    if (d.IdInventario <= 0)
                        errores.Add($"El campo 'idInventario' en el detalle {i} debe ser un entero positivo.");

                    if (d.Cantidad <= 0)
                        errores.Add($"El campo 'cantidad' en el detalle {i} debe ser mayor que cero.");

                    if (d.PrecioVenta < 0)
                        errores.Add($"El campo 'precioVenta' en el detalle {i} no puede ser negativo.");
                }
            }

            if (errores.Count > 0)
                return BadRequest(new { errores });

            try
            {
                int idVenta = await _ventaService.RegistrarVentaAsync(venta);
                return Ok(new { IdVenta = idVenta, Mensaje = "Venta registrada correctamente." });
            }
            catch (System.Exception ex)
            {
                // Log aquí el error para diagnóstico real
                return StatusCode(500, new { error = "Error interno al registrar la venta.", detalles = ex.Message });
            }
        }

        [HttpGet("Detalle/{idVenta}")]
        public async Task<IActionResult> ObtenerDetalle(int idVenta)
        {
            var detalles = await _ventaService.ObtenerDetalleVentaAsync(idVenta);
            return Ok(detalles);
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerVentas([FromQuery] int? idVenta = null)
        {
            var ventas = await _ventaService.ObtenerVentasAsync(idVenta);
            return Ok(ventas);
        }

        [HttpDelete("{idVenta}")]
        public async Task<IActionResult> AnularVenta(int idVenta)
        {
            try
            {
                await _ventaService.AnularVentaAsync(idVenta);
                return Ok(new { Mensaje = "Venta anulada correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = ex.Message });
            }
        }


        [HttpPut]
        public async Task<IActionResult> ActualizarVenta([FromBody] VentaModel venta)
        {
            await _ventaService.ActualizarVentaAsync(venta);
            return Ok(new { Mensaje = "Venta actualizada correctamente." });
        }

        [HttpPut("activar/{idVenta}")]
        public async Task<IActionResult> ReactivarVenta(int idVenta)
        {
            try
            {
                await _ventaService.ReactivarVentaAsync(idVenta);
                return Ok(new { Mensaje = "Venta reactivada correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Mensaje = ex.Message });
            }
        }

        [HttpGet("inactivas")]
        public async Task<IActionResult> ObtenerVentasInactivas()
        {
            var ventasInactivas = await _ventaService.ObtenerVentasInactivasAsync();
            return Ok(ventasInactivas);
        }

        [HttpGet("productos-populares")]
        public async Task<IActionResult> ObtenerProductosPopulares()
        {
            var productos = await _ventaService.ObtenerProductosPopularesAsync();
            return Ok(productos);
        }
        [HttpGet("resumen")]
        public async Task<IActionResult> ObtenerResumenVentas()
        {
            var resumen = await _ventaService.ObtenerResumenVentasAsync();
            return Ok(resumen);
        }


    }
}
