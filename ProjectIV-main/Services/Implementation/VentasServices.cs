using WebApi.Models;
using WebApi.Services.Interface;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System.Collections.Generic;
using WebApi.Model;

namespace WebApi.Services.Implementation
{
    public class VentaService : IVentaService
    {
        private readonly string _connectionString;

        public VentaService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<int> RegistrarVentaAsync(RegistrarVentaRequest venta)
        {
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("SP_RegistrarVenta", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Nomb_Cliente", venta.Nomb_Cliente);
            cmd.Parameters.AddWithValue("@IdEmpleado", venta.IdEmpleado);
            cmd.Parameters.AddWithValue("@Observaciones", venta.Observaciones ?? (object)DBNull.Value);

            DataTable detalleTable = new();
            detalleTable.Columns.Add("IdInventario", typeof(int));
            detalleTable.Columns.Add("Cantidad", typeof(int));

            foreach (var det in venta.DetallesVenta)
            {
                detalleTable.Rows.Add(det.IdInventario, det.Cantidad);
            }

            SqlParameter detallesParam = cmd.Parameters.AddWithValue("@DetallesVenta", detalleTable);
            detallesParam.SqlDbType = SqlDbType.Structured;
            detallesParam.TypeName = "TipoDetalleVenta";

            SqlParameter idVentaOut = new("@IdVentaGenerada", SqlDbType.Int) { Direction = ParameterDirection.Output };
            SqlParameter resultadoOut = new("@Resultado", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            SqlParameter mensajeOut = new("@Mensaje", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };

            cmd.Parameters.Add(idVentaOut);
            cmd.Parameters.Add(resultadoOut);
            cmd.Parameters.Add(mensajeOut);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            if (Convert.ToBoolean(resultadoOut.Value))
                return Convert.ToInt32(idVentaOut.Value);

            throw new Exception($"Error al registrar venta: {mensajeOut.Value}");
        }

        public async Task<List<VentaModel>> ObtenerVentasAsync(int? idVenta = null)
        {
            List<VentaModel> ventas = new();

            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("SP_ObtenerVentas", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdVenta", idVenta ?? (object)DBNull.Value);

            await conn.OpenAsync();
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                ventas.Add(new VentaModel
                {
                    IdVenta = reader.GetInt32(0),
                    Nomb_Cliente = reader.GetString(1),
                    IdEmpleado = reader.GetInt32(2),
                    NombreEmpleado = reader.GetString(3),
                    ApellidoEmpleado = reader.GetString(4),
                    FechaVenta = reader.GetDateTime(5),
                    Observaciones = reader.IsDBNull(6) ? null : reader.GetString(6),
                    MontoTotal = reader.GetDecimal(7),
                    EstadoVenta = reader.GetBoolean(8)
                });
            }

            return ventas;
        }

        public async Task<List<DetalleVentaConNombresModel>> ObtenerDetalleVentaAsync(int idVenta)
        {
            List<DetalleVentaConNombresModel> detalles = new();

            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("sp_ObtenerDetalleVentaPorIdVenta", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdVenta", idVenta);

            await conn.OpenAsync();
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                detalles.Add(new DetalleVentaConNombresModel
                {
                    IdVenta = reader.GetInt32(0),
                    Id_Producto = reader.GetInt32(1),
                    NombreProducto = reader.GetString(2),
                    Marca_Id = reader.GetInt32(3),
                    NombreMarca = reader.GetString(4),
                    Cantidad = reader.GetInt32(5),
                    PrecioVenta = reader.GetDecimal(6),
                    MontoTotalDetalle = reader.GetDecimal(7),
                });
            }

            return detalles;
        }

        public async Task<bool> ActualizarVentaAsync(VentaModel venta)
        {
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("SP_ActualizarVenta", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdVenta", venta.IdVenta);
            cmd.Parameters.AddWithValue("@Nomb_Cliente", venta.Nomb_Cliente);
            cmd.Parameters.AddWithValue("@IdEmpleado", venta.IdEmpleado);
            cmd.Parameters.AddWithValue("@Observaciones", venta.Observaciones ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Estado", venta.EstadoVenta);

            SqlParameter resultadoOut = new("@Resultado", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            SqlParameter mensajeOut = new("@Mensaje", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };

            cmd.Parameters.Add(resultadoOut);
            cmd.Parameters.Add(mensajeOut);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            if (Convert.ToBoolean(resultadoOut.Value))
                return true;

            throw new Exception($"Error al actualizar venta: {mensajeOut.Value}");
        }

        public async Task<bool> AnularVentaAsync(int idVenta)
        {
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("SP_AnularVenta", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdVenta", idVenta);
            SqlParameter resultadoOut = new("@Resultado", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            SqlParameter mensajeOut = new("@Mensaje", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };

            cmd.Parameters.Add(resultadoOut);
            cmd.Parameters.Add(mensajeOut);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            if (Convert.ToBoolean(resultadoOut.Value))
                return true;

            throw new Exception($"Error al anular venta: {mensajeOut.Value}");
        }

        public async Task<bool> ReactivarVentaAsync(int idVenta)
        {
            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("SP_ReactivarVenta", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdVenta", idVenta);
            SqlParameter resultadoOut = new("@Resultado", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            SqlParameter mensajeOut = new("@Mensaje", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };

            cmd.Parameters.Add(resultadoOut);
            cmd.Parameters.Add(mensajeOut);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            if (Convert.ToBoolean(resultadoOut.Value))
                return true;

            throw new Exception($"Error al reactivar venta: {mensajeOut.Value}");
        }

        public async Task<List<VentaModel>> ObtenerVentasInactivasAsync()
        {
            List<VentaModel> ventas = new();

            using SqlConnection conn = new(_connectionString);
            using SqlCommand cmd = new("SP_ObtenerVentasInactivas", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            await conn.OpenAsync();
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                ventas.Add(new VentaModel
                {
                    IdVenta = reader.GetInt32(0),
                    Nomb_Cliente = reader.GetString(1),
                    IdEmpleado = reader.GetInt32(2),
                    FechaVenta = reader.GetDateTime(3),
                    Observaciones = reader.IsDBNull(4) ? null : reader.GetString(4),
                    MontoTotal = reader.GetDecimal(5),
                    EstadoVenta = reader.GetBoolean(6)
                });
            }

            return ventas;
        }

        public async Task<List<ProductoPopularModel>> ObtenerProductosPopularesAsync(int top = 3)
{
    using (SqlConnection connection = new SqlConnection(_connectionString))
    {
        var lista = new List<ProductoPopularModel>();

        string query = @"
    SELECT TOP (@Top)
        p.Nombre AS NombreProducto,
        SUM(dv.Cantidad) AS UnidadesVendidas
    FROM DetalleVenta dv
    INNER JOIN Inventario i ON dv.Inventario = i.IdInventario
    INNER JOIN DetalleProducto dp ON i.Id_DetalleProducto = dp.Id_DetalleProducto
    INNER JOIN Producto p ON dp.Id_Producto = p.IdProducto  -- ← aquí estaba el error
    INNER JOIN Venta v ON dv.IdVenta = v.IdVenta
    WHERE v.Estado = 1
    GROUP BY p.Nombre
    ORDER BY UnidadesVendidas DESC;
";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@Top", top);
            await connection.OpenAsync();

            using (SqlDataReader reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    lista.Add(new ProductoPopularModel
                    {
                        NombreProducto = reader["NombreProducto"].ToString(),
                        UnidadesVendidas = Convert.ToInt32(reader["UnidadesVendidas"])
                    });
                }
            }
        }

        return lista;
    }
}

        public async Task<ResumenVentasModel> ObtenerResumenVentasAsync()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
        SELECT
            ISNULL(SUM(CASE WHEN Estado = 1 THEN MontoTotal ELSE 0 END), 0) AS VentasTotales,
            ISNULL(SUM(CASE WHEN Estado = 1 AND CAST(FechaVenta AS DATE) = CAST(GETDATE() AS DATE) THEN MontoTotal ELSE 0 END), 0) AS VentasHoy,
            ISNULL(SUM(CASE WHEN Estado = 1 AND MONTH(FechaVenta) = MONTH(GETDATE()) AND YEAR(FechaVenta) = YEAR(GETDATE()) THEN MontoTotal ELSE 0 END), 0) AS VentasMes,
            ISNULL(COUNT(CASE WHEN Estado = 1 THEN 1 ELSE NULL END), 0) AS CantidadVentas
        FROM Venta;
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new ResumenVentasModel
                        {
                            VentasTotales = Convert.ToDecimal(reader["VentasTotales"]),
                            VentasHoy = Convert.ToDecimal(reader["VentasHoy"]),
                            VentasMes = Convert.ToDecimal(reader["VentasMes"]),
                            CantidadVentas = Convert.ToInt32(reader["CantidadVentas"])
                        };
                    }
                }
            }

            return new ResumenVentasModel();
        }

    }
}
