using SistemaDeCajaChica.Models;
using System;

namespace SistemaDeCajaChica.Utilities
{
    public static class SesionActual
    {
        public static Usuario Usuario { get; set; }
        public static DateTime FechaLogin { get; set; }

        public static bool EstaAutenticado()
        {
            return Usuario != null;
        }

        public static bool TienePermiso(int nivelRequerido)
        {
            return EstaAutenticado() && Usuario.NivelAcceso >= nivelRequerido;
        }
    }
}