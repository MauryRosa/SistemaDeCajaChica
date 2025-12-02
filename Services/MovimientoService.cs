using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SistemaDeCajaChica.Models;
using System.Configuration;

namespace SistemaDeCajaChica.Services
{
    public class MovimientoService
    {
        private readonly string _connectionString;

        public MovimientoService()  
        {
            _connectionString = "Server=DESKTOP-1GJBG71\\SQLEXPRESS;Database=SistemaDeCajaChica;Integrated Security=true;";
        }

        public List<Movimiento> ObtenerMovimientosDelMesActual()
        {
            var movimientos = new List<Movimiento>();

            string query = @"
        SELECT 
            mc.MovimientoId,
            mc.NumeroCorrelativo,
            mc.Fecha,
            mc.NumeroFactura,
            mc.ProveedorId,
            p.Nombre AS ProveedorNombre,
            mc.AreaId,
            ag.Nombre AS AreaNombre,
            mc.Concepto,
            mc.Monto,
            mc.Saldo,
            mc.FechaRegistro
        FROM MovimientosCaja mc
        INNER JOIN Proveedores p ON mc.ProveedorId = p.ProveedorId
        INNER JOIN AreasGasto ag ON mc.AreaId = ag.AreaId
        INNER JOIN Meses m ON mc.MesId = m.MesId
        WHERE m.Activo = 1
        ORDER BY mc.NumeroCorrelativo DESC";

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
                            movimientos.Add(new Movimiento
                            {
                                MovimientoId = Convert.ToInt32(reader["MovimientoId"]),
                                NumeroCorrelativo = Convert.ToInt32(reader["NumeroCorrelativo"]),
                                Fecha = Convert.ToDateTime(reader["Fecha"]),
                                NumeroFactura = reader["NumeroFactura"]?.ToString() ?? "",
                                ProveedorId = Convert.ToInt32(reader["ProveedorId"]),
                                ProveedorNombre = reader["ProveedorNombre"]?.ToString() ?? "",
                                AreaId = Convert.ToInt32(reader["AreaId"]),
                                AreaNombre = reader["AreaNombre"]?.ToString() ?? "",
                                Concepto = reader["Concepto"]?.ToString() ?? "",
                                Monto = Convert.ToDecimal(reader["Monto"]),
                                Saldo = Convert.ToDecimal(reader["Saldo"]),
                                FechaRegistro = Convert.ToDateTime(reader["FechaRegistro"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener movimientos: {ex.Message}", ex);
            }

            return movimientos;
        }

        public bool EliminarMovimiento(int movimientoId)
        {
            string query = "DELETE FROM MovimientosCaja WHERE MovimientoId = @MovimientoId";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MovimientoId", movimientoId);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar movimiento: {ex.Message}", ex);
            }
        }

        public decimal ObtenerTotalGastadoMesActual()
        {
            string query = @"
                SELECT ISNULL(SUM(Monto), 0) 
                FROM MovimientosCaja mc
                INNER JOIN Meses m ON mc.MesId = m.MesId
                WHERE m.Activo = 1";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        return Convert.ToDecimal(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener total gastado: {ex.Message}", ex);
            }
        }
    }
}