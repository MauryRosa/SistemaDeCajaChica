using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SistemaDeCajaChica.Models;

namespace SistemaDeCajaChica.Services
{
    public class UsuarioService
    {
        private readonly string _connectionString;

        public UsuarioService()
        {
            _connectionString = "Server=DESKTOP-1GJBG71\\SQLEXPRESS;Database=SistemaDeCajaChica;Integrated Security=true;";
        }

        public List<Usuario> ObtenerTodos()
        {
            var usuarios = new List<Usuario>();

            string query = @"
                SELECT 
                    u.UusarioId as UsuarioId,
                    u.NombreUsuario,
                    u.NombreCompleto,
                    u.Email,
                    u.RolId,
                    CASE 
                        WHEN u.RolId = 1 THEN 'Administrador'
                        WHEN u.RolId = 2 THEN 'Cajero'
                        ELSE 'Usuario'
                    END as RolNombre,
                    u.Activo,
                    u.FechaCreacion,
                    u.UltimoLogin as FechaUltimoAcceso
                FROM Usuarios u
                ORDER BY u.NombreCompleto";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            usuarios.Add(new Usuario
                            {
                                UusarioId = Convert.ToInt32(reader["UsuarioId"]),
                                NombreUsuario = reader["NombreUsuario"].ToString(),
                                NombreCompleto = reader["NombreCompleto"].ToString(),
                                Email = reader["Email"] == DBNull.Value ? null : reader["Email"].ToString(),
                                RolId = Convert.ToInt32(reader["RolId"]),
                                RolNombre = reader["RolNombre"].ToString(),
                                Activo = Convert.ToBoolean(reader["Activo"]),
                                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                                UltimoLogin = reader["FechaUltimoAcceso"] == DBNull.Value ?
                                            (DateTime?)null : Convert.ToDateTime(reader["FechaUltimoAcceso"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuarios: {ex.Message}", ex);
            }

            return usuarios;
        }

        public Usuario ObtenerPorId(int usuarioId)
        {
            string query = @"
                SELECT 
                    UusarioId,
                    NombreUsuario,
                    NombreCompleto,
                    Email,
                    RolId,
                    Activo
                FROM Usuarios 
                WHERE UusarioId = @UusarioId";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UusarioId", usuarioId);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Usuario
                                {
                                    UusarioId = Convert.ToInt32(reader["UusarioId"]),
                                    NombreUsuario = reader["NombreUsuario"].ToString(),
                                    NombreCompleto = reader["NombreCompleto"].ToString(),
                                    Email = reader["Email"] == DBNull.Value ? null : reader["Email"].ToString(),
                                    RolId = Convert.ToInt32(reader["RolId"]),
                                    Activo = Convert.ToBoolean(reader["Activo"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuario: {ex.Message}", ex);
            }

            return null;
        }

        public bool Insertar(string nombreUsuario, string nombreCompleto, string email, string password, int rolId, bool activo)
        {
            string query = @"
                INSERT INTO Usuarios 
                (NombreUsuario, NombreCompleto, Email, PasswordHash, RolId, Activo)
                VALUES 
                (@NombreUsuario, @NombreCompleto, @Email, @PasswordHash, @RolId, @Activo)";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                        command.Parameters.AddWithValue("@NombreCompleto", nombreCompleto);
                        command.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                        command.Parameters.AddWithValue("@PasswordHash", HashPassword(password));
                        command.Parameters.AddWithValue("@RolId", rolId);
                        command.Parameters.AddWithValue("@Activo", activo);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al insertar usuario: {ex.Message}", ex);
            }
        }

        public bool Actualizar(int usuarioId, string nombreUsuario, string nombreCompleto, string email, int rolId, bool activo)
        {
            string query = @"
                UPDATE Usuarios 
                SET NombreUsuario = @NombreUsuario,
                    NombreCompleto = @NombreCompleto,
                    Email = @Email,
                    RolId = @RolId,
                    Activo = @Activo
                WHERE UusarioId = @UusarioId";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UusarioId", usuarioId);
                        command.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                        command.Parameters.AddWithValue("@NombreCompleto", nombreCompleto);
                        command.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                        command.Parameters.AddWithValue("@RolId", rolId);
                        command.Parameters.AddWithValue("@Activo", activo);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar usuario: {ex.Message}", ex);
            }
        }

        public bool ActualizarPassword(int usuarioId, string nuevaPassword)
        {
            string query = "UPDATE Usuarios SET PasswordHash = @PasswordHash WHERE UusarioId = @UusarioId";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UusarioId", usuarioId);
                        command.Parameters.AddWithValue("@PasswordHash", HashPassword(nuevaPassword));

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar contraseña: {ex.Message}", ex);
            }
        }

        public bool Eliminar(int usuarioId)
        {
            string query = "DELETE FROM Usuarios WHERE UusarioId = @UusarioId";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UusarioId", usuarioId);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar usuario: {ex.Message}", ex);
            }
        }

        public bool ExisteNombreUsuario(string nombreUsuario, int usuarioIdExcluir = 0)
        {
            string query = "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @NombreUsuario AND UusarioId != @UusarioIdExcluir";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
                        command.Parameters.AddWithValue("@UusarioIdExcluir", usuarioIdExcluir);

                        return (int)command.ExecuteScalar() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al verificar nombre de usuario: {ex.Message}", ex);
            }
        }

        // Método simple para hashear contraseñas
        private string HashPassword(string password)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public List<Rol> ObtenerRoles()
        {
            var roles = new List<Rol>
            {
                new Rol { RolId = 1, Nombre = "Administrador", Descripcion = "Acceso completo al sistema" },
                new Rol { RolId = 2, Nombre = "Cajero", Descripcion = "Puede registrar movimientos y ver reportes" },
                new Rol { RolId = 3, Nombre = "Consulta", Descripcion = "Solo puede ver reportes" }
            };

            return roles;
        }
    }

    public class Rol
    {
        public int RolId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }
}