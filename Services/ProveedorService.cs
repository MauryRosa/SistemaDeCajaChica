using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SistemaDeCajaChica.Data;
using System.Configuration;

namespace SistemaDeCajaChica.Services
{
    public static class ProveedorService
    {
        public class Proveedor
        {
            public int ProveedorId { get; set; }
            public string Nombre { get; set; }
            public bool Activo { get; set; }
        }

        public static List<Proveedor> ObtenerTodos()
        {
            var proveedores = new List<Proveedor>();

            string query = "SELECT ProveedorId, Nombre, Activo FROM Proveedores ORDER BY Nombre";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                proveedores.Add(new Proveedor
                                {
                                    ProveedorId = (int)reader["ProveedorId"],
                                    Nombre = reader["Nombre"].ToString(),
                                    Activo = (bool)reader["Activo"]
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener proveedores: {ex.Message}");
            }

            return proveedores;
        }

        public static bool Insertar(string nombre, bool activo)
        {
            string query = "INSERT INTO Proveedores (Nombre, Activo) VALUES (@Nombre, @Activo)";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Nombre", nombre);
                        command.Parameters.AddWithValue("@Activo", activo);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al insertar proveedor: {ex.Message}");
                return false;
            }
        }

        public static bool Actualizar(int proveedorId, string nombre, bool activo)
        {
            string query = "UPDATE Proveedores SET Nombre = @Nombre, Activo = @Activo WHERE ProveedorId = @ProveedorId";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProveedorId", proveedorId);
                        command.Parameters.AddWithValue("@Nombre", nombre);
                        command.Parameters.AddWithValue("@Activo", activo);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al actualizar proveedor: {ex.Message}");
                return false;
            }
        }

        public static bool Eliminar(int proveedorId)
        {
            // Verificar si el proveedor tiene movimientos asociados
            string verificarQuery = "SELECT COUNT(*) FROM MovimientosCaja WHERE ProveedorId = @ProveedorId";
            string eliminarQuery = "DELETE FROM Proveedores WHERE ProveedorId = @ProveedorId";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();

                    // Verificar si tiene movimientos
                    using (var verificarCommand = new SqlCommand(verificarQuery, connection))
                    {
                        verificarCommand.Parameters.AddWithValue("@ProveedorId", proveedorId);
                        int count = Convert.ToInt32(verificarCommand.ExecuteScalar());

                        if (count > 0)
                        {
                            // Si tiene movimientos, desactivar en lugar de eliminar
                            string desactivarQuery = "UPDATE Proveedores SET Activo = 0 WHERE ProveedorId = @ProveedorId";
                            using (var desactivarCommand = new SqlCommand(desactivarQuery, connection))
                            {
                                desactivarCommand.Parameters.AddWithValue("@ProveedorId", proveedorId);
                                return desactivarCommand.ExecuteNonQuery() > 0;
                            }
                        }
                        else
                        {
                            // Si no tiene movimientos, eliminar
                            using (var eliminarCommand = new SqlCommand(eliminarQuery, connection))
                            {
                                eliminarCommand.Parameters.AddWithValue("@ProveedorId", proveedorId);
                                return eliminarCommand.ExecuteNonQuery() > 0;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al eliminar proveedor: {ex.Message}");
                return false;
            }
        }

        public static Proveedor ObtenerPorId(int proveedorId)
        {
            string query = "SELECT ProveedorId, Nombre, Activo FROM Proveedores WHERE ProveedorId = @ProveedorId";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProveedorId", proveedorId);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Proveedor
                                {
                                    ProveedorId = (int)reader["ProveedorId"],
                                    Nombre = reader["Nombre"].ToString(),
                                    Activo = (bool)reader["Activo"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener proveedor por ID: {ex.Message}");
            }

            return null;
        }
    }
}