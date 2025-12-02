using SistemaDeCajaChica.Forms.Admin;
using SistemaDeCajaChica.Forms.Transactions;
using SistemaDeCajaChica.Services;
using SistemaDeCajaChica.Utilities;
using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace SistemaDeCajaChica.Forms
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Mostrar información del usuario logueado
            if (SesionActual.Usuario != null)
            {
                lblUsuario.Text = $"Usuario: {SesionActual.Usuario.NombreCompleto} ({SesionActual.Usuario.RolNombre})";
            }

            // Asegurarse de que exista un mes activo
            DashboardService.CrearMesActual();

            // Cargar datos del dashboard
            CargarDatosDashboard();
        }

        private void CargarDatosDashboard()
        {
            try
            {
                // Obtener datos reales de la base de datos
                var resumen = DashboardService.ObtenerResumenMesActual();

                // Actualizar los labels con los datos reales
                lblSaldoInicial.Text = resumen.SaldoInicial.ToString("C2");
                lblTotalGastado.Text = resumen.TotalGastado.ToString("C2");
                lblSaldoDisponible.Text = resumen.SaldoDisponible.ToString("C2");

                // Actualizar el título con el mes actual
                lblTitulo.Text = $"Dashboard - Caja Chica - {DateTime.Now:MMMM yyyy}";

                // Opcional: Mostrar cantidad de movimientos en el tooltip o label adicional
                //toolTip1.SetToolTip(lblTotalGastado, $"{resumen.TotalMovimientos} movimientos registrados");

                // Cambiar colores según el estado
                if (resumen.SaldoDisponible < 500)
                {
                    lblSaldoDisponible.ForeColor = System.Drawing.Color.Red;
                }
                else if (resumen.SaldoDisponible < 1000)
                {
                    lblSaldoDisponible.ForeColor = System.Drawing.Color.Orange;
                }
                else
                {
                    lblSaldoDisponible.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del dashboard: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Valores por defecto en caso de error
                lblSaldoInicial.Text = "$2,000.00";
                lblTotalGastado.Text = "$0.00";
                lblSaldoDisponible.Text = "$2,000.00";
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea salir del sistema?",
                              "Confirmar Salida",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnNuevoMovimiento_Click(object sender, EventArgs e)
        {
            using (var frmNuevoMovimiento = new Forms.Transactions.frmNuevoMovimiento())
            {
                if (frmNuevoMovimiento.ShowDialog() == DialogResult.OK)
                {
                    // Actualizar dashboard después de guardar
                    ActualizarDashboard();
                    MessageBox.Show("Movimiento agregado exitosamente",
                                  "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void nuevoMovimientoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnNuevoMovimiento_Click(sender, e);
        }

        // Métodos para los reportes (por implementar)
        private void reporteGeneralToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // TODO: Implementar reporte general
            MessageBox.Show("Aquí se abrirá el reporte general",
                          "Reporte General",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);
        }

        private void reportePorÁreasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // TODO: Implementar reporte por áreas
            MessageBox.Show("Aquí se abrirá el reporte por áreas",
                          "Reporte por Áreas",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Verificar permisos
            if (!SesionActual.TienePermiso(3)) // Solo administradores
            {
                MessageBox.Show("No tiene permisos para acceder a esta función",
                              "Permiso Denegado",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Abrir el formulario de administración de usuarios
                var frmUsuarios = new frmUsuarios();
                frmUsuarios.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir administración de usuarios: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void proveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Verificar permisos
            if (!SesionActual.TienePermiso(2)) // Cajeros y administradores
            {
                MessageBox.Show("No tiene permisos para acceder a esta función",
                              "Permiso Denegado",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                return;
            }

            using (var frmProveedores = new Forms.Admin.frmProveedores())
            {
                frmProveedores.ShowDialog();
            }
        }

        private void verMovimientosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var frmListadoMovimientos = new frmListadoMovimientos();
                frmListadoMovimientos.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir listado de movimientos: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void administrarMesesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var frm = new frmAdministrarMeses();
                frm.ShowDialog();

                // Actualizar el dashboard después de cerrar el formulario
                CargarDatosDashboard(); // ← Cambia por este método
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir administración de meses: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Eventos para los botones de acciones rápidas
        private void btnReporteGeneral_Click(object sender, EventArgs e)
        {
            reporteGeneralToolStripMenuItem_Click(sender, e);
        }

        private void btnReporteAreas_Click(object sender, EventArgs e)
        {
            reportePorÁreasToolStripMenuItem_Click(sender, e);
        }

        // Manejar el cierre del formulario
        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                if (MessageBox.Show("¿Está seguro que desea salir del sistema?",
                                  "Confirmar Salida",
                                  MessageBoxButtons.YesNo,
                                  MessageBoxIcon.Question) == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        // Método para actualizar el dashboard (se llamará cuando se agreguen movimientos)
        public void ActualizarDashboard()
        {
            CargarDatosDashboard();
        }

        // Evento para actualizar cuando el formulario se muestra
        private void frmMain_Activated(object sender, EventArgs e)
        {
            // Actualizar datos cada vez que se activa el formulario
            CargarDatosDashboard();
        }

        private void menuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void panelDashboard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelDashboard_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
