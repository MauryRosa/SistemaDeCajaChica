using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SistemaDeCajaChica.Models;
using System.Configuration;

namespace SistemaDeCajaChica.Services
{
    public class AreaGastoService
    {
        private readonly string _connectionString;

        public AreaGastoService()
        {
            // Usa la misma cadena de conexión que los demás servicios
            _connectionString = "Data Source=.;Initial Catalog=SistemaDeCajaChica;Integrated Security=True";

        }

        public List<AreaGasto> ObtenerTodas()
        {
            var areas = new List<AreaGasto>();

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var query = "SELECT Areald, Codigo, Nombre, Descripcion FROM AreasGasto ORDER BY Nombre";

                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            areas.Add(new AreaGasto
                            {
                                Areald = reader.GetInt32(reader.GetOrdinal("Areald")),
                                Codigo = reader.GetString(reader.GetOrdinal("Codigo")),
                                Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion")) ? null : reader.GetString(reader.GetOrdinal("Descripcion"))
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener áreas de gasto: {ex.Message}", ex);
            }

            return areas;
        }

        public AreaGasto ObtenerPorId(int areaId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var query = "SELECT Areald, Codigo, Nombre, Descripcion FROM AreasGasto WHERE Areald = @Areald";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Areald", areaId);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new AreaGasto
                                {
                                    Areald = reader.GetInt32(reader.GetOrdinal("Areald")),
                                    Codigo = reader.GetString(reader.GetOrdinal("Codigo")),
                                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion")) ? null : reader.GetString(reader.GetOrdinal("Descripcion"))
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener área de gasto por ID: {ex.Message}", ex);
            }

            return null;
        }

        public bool Insertar(string codigo, string nombre, string descripcion)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var query = "INSERT INTO AreasGasto (Codigo, Nombre, Descripcion) VALUES (@Codigo, @Nombre, @Descripcion)";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Codigo", codigo);
                        command.Parameters.AddWithValue("@Nombre", nombre);
                        command.Parameters.AddWithValue("@Descripcion", string.IsNullOrWhiteSpace(descripcion) ? (object)DBNull.Value : descripcion);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al insertar área de gasto: {ex.Message}", ex);
            }
        }

        public bool Actualizar(int areaId, string codigo, string nombre, string descripcion)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var query = @"UPDATE AreasGasto 
                                 SET Codigo = @Codigo, Nombre = @Nombre, Descripcion = @Descripcion 
                                 WHERE Areald = @Areald";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Areald", areaId);
                        command.Parameters.AddWithValue("@Codigo", codigo);
                        command.Parameters.AddWithValue("@Nombre", nombre);
                        command.Parameters.AddWithValue("@Descripcion", string.IsNullOrWhiteSpace(descripcion) ? (object)DBNull.Value : descripcion);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar área de gasto: {ex.Message}", ex);
            }
        }

        public bool Eliminar(int areaId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var query = "DELETE FROM AreasGasto WHERE Areald = @Areald";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Areald", areaId);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar área de gasto: {ex.Message}", ex);
            }
        }

        public bool ExisteCodigo(string codigo, int areaIdExcluir = 0)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var query = "SELECT COUNT(*) FROM AreasGasto WHERE Codigo = @Codigo AND Areald != @ArealdExcluir";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Codigo", codigo);
                        command.Parameters.AddWithValue("@ArealdExcluir", areaIdExcluir);

                        return (int)command.ExecuteScalar() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al verificar código: {ex.Message}", ex);
            }
        }
    }
}