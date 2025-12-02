using System;
using System.Data.SqlClient;
using SistemaDeCajaChica.Data;

namespace SistemaDeCajaChica.Services
{
    public static class DashboardService
    {
        public class ResumenMes
        {
            public decimal SaldoInicial { get; set; }
            public decimal TotalGastado { get; set; }
            public decimal SaldoDisponible { get; set; }
            public int TotalMovimientos { get; set; }
        }

        public static ResumenMes ObtenerResumenMesActual()
        {
            var resumen = new ResumenMes();

            string query = @"
                SELECT 
                    ISNULL(m.SaldoInicial, 2000.00) as SaldoInicial,
                    ISNULL(m.SaldoAjustado, m.SaldoInicial) as SaldoAjustado,
                    ISNULL(SUM(mc.Monto), 0) as TotalGastado,  -- Cambiar Haber por Monto
                    (ISNULL(m.SaldoAjustado, m.SaldoInicial) - ISNULL(SUM(mc.Monto), 0)) as SaldoDisponible,  -- Usar SaldoAjustado
                    COUNT(mc.MovimientoId) as TotalMovimientos
                FROM Meses m
                LEFT JOIN MovimientosCaja mc ON m.MesId = mc.MesId
                WHERE m.Activo = 1
                GROUP BY m.SaldoInicial, m.SaldoAjustado";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                resumen.SaldoInicial = Convert.ToDecimal(reader["SaldoInicial"]);
                                decimal saldoAjustado = reader["SaldoAjustado"] == DBNull.Value ?
                                                       Convert.ToDecimal(reader["SaldoInicial"]) :
                                                       Convert.ToDecimal(reader["SaldoAjustado"]);
                                resumen.TotalGastado = Convert.ToDecimal(reader["TotalGastado"]);
                                resumen.SaldoDisponible = Convert.ToDecimal(reader["SaldoDisponible"]);
                                resumen.TotalMovimientos = Convert.ToInt32(reader["TotalMovimientos"]);

                                // DEBUG: Mostrar en consola
                                System.Diagnostics.Debug.WriteLine($"DEBUG Dashboard - SaldoInicial: {resumen.SaldoInicial}, SaldoAjustado: {saldoAjustado}, TotalGastado: {resumen.TotalGastado}, SaldoDisponible: {resumen.SaldoDisponible}");
                            }
                            else
                            {
                                // Si no hay mes activo, usar valores por defecto
                                resumen.SaldoInicial = 2000.00m;
                                resumen.TotalGastado = 0;
                                resumen.SaldoDisponible = 2000.00m;
                                resumen.TotalMovimientos = 0;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener resumen: {ex.Message}");
                // Valores por defecto en caso de error
                resumen.SaldoInicial = 2000.00m;
                resumen.TotalGastado = 0;
                resumen.SaldoDisponible = 2000.00m;
                resumen.TotalMovimientos = 0;
            }

            return resumen;
        }

        // Los otros métodos (ExisteMesActivo y CrearMesActual) se mantienen igual
        public static bool ExisteMesActivo()
        {
            string query = "SELECT COUNT(*) FROM Meses WHERE Activo = 1";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al verificar mes activo: {ex.Message}");
                return false;
            }
        }

        public static void CrearMesActual()
        {
            // Verificar si ya existe un mes activo
            if (ExisteMesActivo())
                return;

            string query = @"
                INSERT INTO Meses (Anio, Mes, SaldoAnterior, SaldoInicial, SaldoAjustado, FechaInicio, FechaFin, Activo)
                VALUES (@Anio, @Mes, @SaldoAnterior, @SaldoInicial, @SaldoAjustado, @FechaInicio, @FechaFin, 1)";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Anio", DateTime.Now.Year);
                        command.Parameters.AddWithValue("@Mes", DateTime.Now.Month);
                        command.Parameters.AddWithValue("@SaldoAnterior", 0);
                        command.Parameters.AddWithValue("@SaldoInicial", 2000.00);
                        command.Parameters.AddWithValue("@SaldoAjustado", 2000.00);  // Agregar SaldoAjustado
                        command.Parameters.AddWithValue("@FechaInicio", new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1));
                        command.Parameters.AddWithValue("@FechaFin", new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1));

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al crear mes: {ex.Message}");
            }
        }
    }
}