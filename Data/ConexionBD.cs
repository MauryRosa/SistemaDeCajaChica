using System.Data.SqlClient;

namespace SistemaDeCajaChica.Data
{
    public static class ConexionBD
    {
        // metodo de conexion a la base de datos
        private static string connectionString = "Server=DESKTOP-1GJBG71\\SQLEXPRESS;Database=SistemaDeCajaChica;Integrated Security=true;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool ProbarConexion()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error de conexión: {ex.Message}");
                return false;
            }
        }
    }
}