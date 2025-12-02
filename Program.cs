using System;
using System.Windows.Forms;
using SistemaDeCajaChica.Data;

namespace SistemaDeCajaChica
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Probar la conexión a la base de datos primero
            if (ConexionBD.ProbarConexion())
            {
                // ✅ CORREGIDO: Ahora usa frmLogin en lugar de Form1
                Application.Run(new Forms.Security.frmLogin());
            }
            else
            {
                MessageBox.Show("Error de conexión a la base de datos.\n\nVerifica que:\n• SQL Server esté ejecutándose\n• La base de datos 'CajaChicaDB' exista",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
    }
}
