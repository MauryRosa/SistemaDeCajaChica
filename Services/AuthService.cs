using SistemaDeCajaChica.Data;
using SistemaDeCajaChica.Models;
using System;
using System.Data.SqlClient;

namespace SistemaDeCajaChica.Services
{
    public static class AuthService
    {
        public static Usuario Autenticar(string nombreUsuario, string password)
        {
            Usuario usuario = null;

            string query = @"
                SELECT 
                    u.UusarioId, u.RolId, u.NombreUsuario, u.PasswordHash,
                    u.NombreCompleto, u.Email, u.Activo, u.FechaCreacion, u.UltimoLogin,
                    r.Nombre as RolNombre, r.NivelAcceso
                FROM Usuarios u
                INNER JOIN Roles r ON u.RolId = r.RolId
                WHERE u.NombreUsuario = @NombreUsuario 
                AND u.PasswordHash = @Password
                AND u.Activo = 1";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                        command.Parameters.AddWithValue("@Password", password); // Contraseña en texto plano

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                usuario = new Usuario
                                {
                                    UusarioId = (int)reader["UusarioId"],
                                    RolId = (int)reader["RolId"],
                                    NombreUsuario = reader["NombreUsuario"].ToString(),
                                    PasswordHash = reader["PasswordHash"].ToString(),
                                    NombreCompleto = reader["NombreCompleto"].ToString(),
                                    Email = reader["Email"]?.ToString(),
                                    Activo = (bool)reader["Activo"],
                                    FechaCreacion = (DateTime)reader["FechaCreacion"],
                                    UltimoLogin = reader["UltimoLogin"] as DateTime?,
                                    RolNombre = reader["RolNombre"].ToString(),
                                    NivelAcceso = (int)reader["NivelAcceso"]
                                };
                            }
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en autenticación: {ex.Message}");
            }

            return usuario;
        }
    }
}