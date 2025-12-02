using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaDeCajaChica.Services
{
    public class MesService
    {
        private readonly string _connectionString;

        public MesService()
        {
            _connectionString = "Server=DESKTOP-1GJBG71\\SQLEXPRESS;Database=SistemaDeCajaChica;Integrated Security=true;";
        }

        public class MesInfo
        {
            public int MesId { get; set; }
            public int Anio { get; set; }
            public int Mes { get; set; }
            public string NombreMes { get; set; }
            public decimal SaldoInicial { get; set; }
            public decimal SaldoAjustado { get; set; }
            public decimal TotalGastado { get; set; }
            public decimal SaldoDisponible { get; set; }
            public bool Activo { get; set; }
            public bool Cerrado { get; set; }
            public DateTime FechaInicio { get; set; }
            public DateTime FechaFin { get; set; }
        }

        public MesInfo ObtenerMesActivo()
        {
            string query = @"
                SELECT 
                    m.MesId, m.Anio, m.Mes, m.SaldoInicial, m.SaldoAjustado,
                    m.Activo, m.Cerrado, m.FechaInicio, m.FechaFin,
                    ISNULL(SUM(mc.Monto), 0) as TotalGastado,
                    CASE 
                        WHEN m.SaldoAjustado IS NOT NULL THEN m.SaldoAjustado - ISNULL(SUM(mc.Monto), 0)
                        ELSE m.SaldoInicial - ISNULL(SUM(mc.Monto), 0)
                    END as SaldoDisponible
                FROM Meses m
                LEFT JOIN MovimientosCaja mc ON m.MesId = mc.MesId
                WHERE m.Activo = 1
                GROUP BY m.MesId, m.Anio, m.Mes, m.SaldoInicial, m.SaldoAjustado, 
                         m.Activo, m.Cerrado, m.FechaInicio, m.FechaFin";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new MesInfo
                            {
                                MesId = Convert.ToInt32(reader["MesId"]),
                                Anio = Convert.ToInt32(reader["Anio"]),
                                Mes = Convert.ToInt32(reader["Mes"]),
                                NombreMes = ObtenerNombreMes(Convert.ToInt32(reader["Mes"])),
                                SaldoInicial = Convert.ToDecimal(reader["SaldoInicial"]),
                                SaldoAjustado = reader["SaldoAjustado"] == DBNull.Value ?
                                              Convert.ToDecimal(reader["SaldoInicial"]) :
                                              Convert.ToDecimal(reader["SaldoAjustado"]),
                                TotalGastado = Convert.ToDecimal(reader["TotalGastado"]),
                                SaldoDisponible = Convert.ToDecimal(reader["SaldoDisponible"]),
                                Activo = Convert.ToBoolean(reader["Activo"]),
                                Cerrado = Convert.ToBoolean(reader["Cerrado"]),
                                FechaInicio = Convert.ToDateTime(reader["FechaInicio"]),
                                FechaFin = Convert.ToDateTime(reader["FechaFin"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener mes activo: {ex.Message}", ex);
            }

            return null;
        }

        public bool CerrarMesActual()
        {
            string query = @"
                UPDATE Meses 
                SET Activo = 0, Cerrado = 1 
                WHERE Activo = 1";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al cerrar mes: {ex.Message}", ex);
            }
        }

        public bool AbrirNuevoMes(decimal saldoInicial)
        {
            DateTime now = DateTime.Now;
            DateTime inicioMes = new DateTime(now.Year, now.Month, 1);
            DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);

            string query = @"
                INSERT INTO Meses (Anio, Mes, SaldoInicial, SaldoAjustado, FechaInicio, FechaFin, Activo, Cerrado)
                VALUES (@Anio, @Mes, @SaldoInicial, @SaldoAjustado, @FechaInicio, @FechaFin, 1, 0)";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Anio", now.Year);
                        command.Parameters.AddWithValue("@Mes", now.Month);
                        command.Parameters.AddWithValue("@SaldoInicial", saldoInicial);
                        command.Parameters.AddWithValue("@SaldoAjustado", saldoInicial);
                        command.Parameters.AddWithValue("@FechaInicio", inicioMes);
                        command.Parameters.AddWithValue("@FechaFin", finMes);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al abrir nuevo mes: {ex.Message}", ex);
            }
        }

        public bool AgregarSaldo(decimal montoAdicional)
        {
            string query = @"
                UPDATE Meses 
                SET SaldoAjustado = ISNULL(SaldoAjustado, SaldoInicial) + @MontoAdicional
                WHERE Activo = 1";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MontoAdicional", montoAdicional);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al agregar saldo: {ex.Message}", ex);
            }
        }

        private string ObtenerNombreMes(int mes)
        {
            switch (mes)
            {
                case 1: return "Enero";
                case 2: return "Febrero";
                case 3: return "Marzo";
                case 4: return "Abril";
                case 5: return "Mayo";
                case 6: return "Junio";
                case 7: return "Julio";
                case 8: return "Agosto";
                case 9: return "Septiembre";
                case 10: return "Octubre";
                case 11: return "Noviembre";
                case 12: return "Diciembre";
                default: return "Desconocido";
            }
        }
    }
}