using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace WebApi.Models
{
    public class VentaModel
    {
        [JsonPropertyName("idVenta")]
        public int IdVenta { get; set; }

        [JsonPropertyName("nomb_cliente")]
        public string Nomb_Cliente { get; set; }

        [JsonPropertyName("idEmpleado")]
        public int IdEmpleado { get; set; }

        [JsonPropertyName("nombreEmpleado")]
        public string NombreEmpleado { get; set; }

        [JsonPropertyName("apellidoEmpleado")]
        public string ApellidoEmpleado { get; set; }

        [JsonPropertyName("fechaVenta")]
        public DateTime FechaVenta { get; set; }

        [JsonPropertyName("observaciones")]
        public string Observaciones { get; set; }

        [JsonPropertyName("montoTotal")]
        public decimal MontoTotal { get; set; }

        [JsonPropertyName("estadoVenta")]
        public bool EstadoVenta { get; set; }
    }

    public class DetalleVentaModel
    {
        [JsonPropertyName("idDetalleVenta")]
        public int IdDetalleVenta { get; set; }

        [JsonPropertyName("idVenta")]
        public int IdVenta { get; set; }

        [JsonPropertyName("idInventarioAsociado")]
        public int IdInventarioAsociado { get; set; }

        [JsonPropertyName("id_Producto")]
        public int Id_Producto { get; set; }

        [JsonPropertyName("marca_Id")]
        public int Marca_Id { get; set; }

        [JsonPropertyName("id_Categoria")]
        public int Id_Categoria { get; set; }

        [JsonPropertyName("id_Modelo")]
        public int Id_Modelo { get; set; }

        [JsonPropertyName("precioUnitarioProducto")]
        public decimal PrecioUnitarioProducto { get; set; }

        [JsonPropertyName("cantidad")]
        public int Cantidad { get; set; }

        [JsonPropertyName("precioVenta")]
        public decimal PrecioVenta { get; set; }

        [JsonPropertyName("montoTotalDetalle")]
        public decimal MontoTotalDetalle { get; set; }

        [JsonPropertyName("estadoDetalleVenta")]
        public bool EstadoDetalleVenta { get; set; }

        // Nuevas propiedades para mostrar nombres en frontend
        [JsonPropertyName("nombreProducto")]
        public string NombreProducto { get; set; }

        [JsonPropertyName("nombreMarca")]
        public string NombreMarca { get; set; }
    }

    public class RegistrarVentaRequest
    {
        [JsonPropertyName("nomb_cliente")]
        public string Nomb_Cliente { get; set; }

        [JsonPropertyName("idEmpleado")]
        public int IdEmpleado { get; set; }

        [JsonPropertyName("observaciones")]
        public string Observaciones { get; set; }

        [JsonPropertyName("detallesVenta")]
        public List<DetalleVentaRequest> DetallesVenta { get; set; }
    }

    public class DetalleVentaRequest
    {
        [JsonPropertyName("idInventario")]
        public int IdInventario { get; set; }

        [JsonPropertyName("cantidad")]
        public int Cantidad { get; set; }

        [JsonPropertyName("precioVenta")]
        public decimal PrecioVenta { get; set; }
    }

    public class DetalleVentaConNombresModel
    {
        public int IdVenta { get; set; }
        public int Id_Producto { get; set; }
        public string NombreProducto { get; set; }
        public int Marca_Id { get; set; }
        public string NombreMarca { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal MontoTotalDetalle { get; set; }
    }
}
