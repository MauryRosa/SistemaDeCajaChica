using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCajaChica.Models
{
    public class Usuario
    {
        public int UusarioId { get; set; }
        public int RolId { get; set; }
        public string NombreUsuario { get; set; }
        public string PasswordHash { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? UltimoLogin { get; set; }

        // Propiedades adicionales para facilitar el trabajo
        public string RolNombre { get; set; }
        public int NivelAcceso { get; set; }

        public Usuario()
        {
            Activo = true;
            FechaCreacion = DateTime.Now;
        }
    }
}