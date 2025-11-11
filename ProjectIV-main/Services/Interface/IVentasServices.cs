using WebApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApi.Model;

namespace WebApi.Services.Interface
{
    public interface IVentaService
    {
        // Registra una nueva venta con sus detalles
        Task<int> RegistrarVentaAsync(RegistrarVentaRequest venta);

        // Obtiene lista de ventas; si se pasa idVenta, filtra por ese id
        Task<List<VentaModel>> ObtenerVentasAsync(int? idVenta = null);

        // Obtiene los detalles de una venta específica
        Task<List<DetalleVentaConNombresModel>> ObtenerDetalleVentaAsync(int idVenta);

        // Actualiza una venta existente
        Task<bool> ActualizarVentaAsync(VentaModel venta);

        // Anula una venta por su ID
        Task<bool> AnularVentaAsync(int idVenta);

        // Reactiva una venta por su ID
        Task<bool> ReactivarVentaAsync(int idVenta);

        Task<List<VentaModel>> ObtenerVentasInactivasAsync();

        Task<List<ProductoPopularModel>> ObtenerProductosPopularesAsync(int top = 3);

        Task<ResumenVentasModel> ObtenerResumenVentasAsync();
    }
}