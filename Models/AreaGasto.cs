using System;

namespace SistemaDeCajaChica.Models
{
    public class AreaGasto
    {
        public int Areald { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        // Para validaciones en el formulario
        public bool EsValido()
        {
            return !string.IsNullOrWhiteSpace(Codigo) &&
                   !string.IsNullOrWhiteSpace(Nombre) &&
                   Codigo.Length <= 10 &&
                   Nombre.Length <= 100;
        }
    }
}