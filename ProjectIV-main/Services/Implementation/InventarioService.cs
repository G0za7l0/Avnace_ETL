using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Interface;
using Microsoft.Extensions.Configuration;
using WebApi.Model;


namespace Implementation
{
    public class InventarioService : IInventarioService
    {
        private readonly string _connectionString;

        public InventarioService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Inventario> GetInventario()
        {
            var lista = new List<Inventario>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_GetInventarioConDetalle", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Inventario
                    {
                        IdInventario = Convert.ToInt32(reader["IdInventario"]),
                        IdDetalleProducto = Convert.ToInt32(reader["Id_DetalleProducto"]),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        Marca = reader["Marca"].ToString(),
                        Modelo = reader["Modelo"].ToString(),
                        Categoria = reader["Categoria"].ToString(),
                        PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                        Cantidad = Convert.ToInt32(reader["Cantidad"]),
                        Estado = Convert.ToBoolean(reader["Estado"]),
                        FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"])
                    });
                }
            }

            return lista;
        }

        public List<Inventario> BuscarInventario(string filtro)
        {
            var lista = new List<Inventario>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_BuscarInventario", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Filtro", filtro);
                conn.Open();

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Inventario
                    {
                        IdInventario = Convert.ToInt32(reader["IdInventario"]),
                        IdDetalleProducto = Convert.ToInt32(reader["Id_DetalleProducto"]),
                        NombreProducto = reader["NombreProducto"].ToString(),
                        Marca = reader["Marca"].ToString(),
                        Modelo = reader["Modelo"].ToString(),
                        Categoria = reader["Categoria"].ToString(),
                        PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                        Cantidad = Convert.ToInt32(reader["Cantidad"]),
                        Estado = Convert.ToBoolean(reader["Estado"]),
                        FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"])
                    });
                }
            }

            return lista;
        }

        public async Task<ResumenInventario> ObtenerResumenInventarioAsync()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
    SELECT
         (SELECT COUNT(*) FROM Inventario WHERE Cantidad <= 5 AND Estado = 1) AS StockBajo,
         (SELECT COUNT(*) FROM PRODUCTO WHERE Estado = 1) AS TotalProductos
";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new ResumenInventario
                        {
                            StockBajo = Convert.ToInt32(reader["StockBajo"]),
                            TotalProductos = Convert.ToInt32(reader["TotalProductos"])
                        };
                    }
                }
            }
            return null;
        }

        public async Task<List<ProductoStockBajoModel>> ObtenerProductosStockBajoAsync()
        {
            var productos = new List<ProductoStockBajoModel>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"
        SELECT 
            P.Nombre AS NombreProducto,
            I.Cantidad
        FROM Inventario I
        INNER JOIN DetalleProducto DP ON I.Id_DetalleProducto = DP.Id_DetalleProducto
        INNER JOIN PRODUCTO P ON DP.Id_Producto = P.IdProducto
        WHERE I.Cantidad <= 5 AND I.Estado = 1 AND P.Estado = 1;";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        productos.Add(new ProductoStockBajoModel
                        {
                            NombreProducto = reader["NombreProducto"].ToString(),
                            Cantidad = Convert.ToInt32(reader["Cantidad"])
                        });
                    }
                }
            }

            return productos;
        }

    }
}