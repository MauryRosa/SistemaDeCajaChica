using System;

namespace SistemaDeCajaChica.Models
{
    public class Movimiento
    {
        public int MovimientoId { get; set; }
        public int NumeroCorrelativo { get; set; }
        public DateTime Fecha { get; set; }
        public string NumeroFactura { get; set; }
        public int ProveedorId { get; set; }
        public string ProveedorNombre { get; set; }
        public int AreaId { get; set; }
        public string AreaNombre { get; set; }
        public string Concepto { get; set; }
        public decimal Monto { get; set; }
        public decimal Saldo { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}