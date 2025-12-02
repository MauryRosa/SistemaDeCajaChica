using System;
using System.Linq;
using System.Windows.Forms;
using SistemaDeCajaChica.Services;

namespace SistemaDeCajaChica.Forms.Transactions
{
    public partial class frmListadoMovimientos : Form
    {
        private MovimientoService movimientoService;

        public frmListadoMovimientos()
        {
            InitializeComponent();
            movimientoService = new MovimientoService();
        }

        private void frmListadoMovimientos_Load(object sender, EventArgs e)
        {
            CargarMovimientos();
            ActualizarResumen();
        }

        private void CargarMovimientos()
        {
            try
            {
                var movimientos = movimientoService.ObtenerMovimientosDelMesActual();

                // Limpiar DataGridView
                dgvMovimientos.Rows.Clear();

                // Configurar columnas si no existen
                if (dgvMovimientos.Columns.Count == 0)
                {
                    ConfigurarColumnasDataGridView();
                }

                // Llenar con datos
                foreach (var movimiento in movimientos)
                {
                    dgvMovimientos.Rows.Add(
                        movimiento.MovimientoId,
                        movimiento.NumeroCorrelativo,
                        movimiento.Fecha.ToString("dd/MM/yyyy"),
                        movimiento.NumeroFactura,
                        movimiento.ProveedorNombre,
                        movimiento.AreaNombre,
                        movimiento.Concepto,
                        movimiento.Monto.ToString("C2"),
                        movimiento.Saldo.ToString("C2"),
                        movimiento.FechaRegistro.ToString("dd/MM/yyyy HH:mm")
                    );
                }

                dgvMovimientos.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar movimientos: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasDataGridView()
        {
            // Configurar columnas manualmente sin usar array
            dgvMovimientos.Columns.Add("MovimientoId", "ID");
            dgvMovimientos.Columns.Add("NumeroCorrelativo", "N°");
            dgvMovimientos.Columns.Add("Fecha", "Fecha");
            dgvMovimientos.Columns.Add("NumeroFactura", "Factura");
            dgvMovimientos.Columns.Add("Proveedor", "Proveedor");
            dgvMovimientos.Columns.Add("AreaGasto", "Área Gasto");
            dgvMovimientos.Columns.Add("Concepto", "Concepto");
            dgvMovimientos.Columns.Add("Monto", "Monto");
            dgvMovimientos.Columns.Add("Saldo", "Saldo");
            dgvMovimientos.Columns.Add("FechaRegistro", "Registrado");

            // Configurar anchos
            dgvMovimientos.Columns["MovimientoId"].Width = 50;
            dgvMovimientos.Columns["NumeroCorrelativo"].Width = 60;
            dgvMovimientos.Columns["Fecha"].Width = 90;
            dgvMovimientos.Columns["NumeroFactura"].Width = 100;
            dgvMovimientos.Columns["Proveedor"].Width = 200;
            dgvMovimientos.Columns["AreaGasto"].Width = 150;
            dgvMovimientos.Columns["Concepto"].Width = 250;
            dgvMovimientos.Columns["Monto"].Width = 100;
            dgvMovimientos.Columns["Saldo"].Width = 100;
            dgvMovimientos.Columns["FechaRegistro"].Width = 120;

            // Ocultar columna ID
            dgvMovimientos.Columns["MovimientoId"].Visible = false;
        }

        private void ActualizarResumen()
        {
            try
            {
                decimal totalGastado = movimientoService.ObtenerTotalGastadoMesActual();
                lblTotalMovimientos.Text = dgvMovimientos.Rows.Count.ToString();
                lblTotalGastado.Text = totalGastado.ToString("C2");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar resumen: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            var frmNuevo = new frmNuevoMovimiento();
            if (frmNuevo.ShowDialog() == DialogResult.OK)
            {
                CargarMovimientos();
                ActualizarResumen();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvMovimientos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor seleccione un movimiento para eliminar",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dgvMovimientos.SelectedRows[0];
            int movimientoId = Convert.ToInt32(selectedRow.Cells["MovimientoId"].Value);
            string numeroCorrelativo = selectedRow.Cells["NumeroCorrelativo"].Value.ToString();

            if (MessageBox.Show($"¿Está seguro que desea eliminar el movimiento N° {numeroCorrelativo}?",
                              "Confirmar Eliminación",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (movimientoService.EliminarMovimiento(movimientoId))
                    {
                        MessageBox.Show("Movimiento eliminado exitosamente",
                                      "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarMovimientos();
                        ActualizarResumen();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el movimiento",
                                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar movimiento: {ex.Message}",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarMovimientos();
            ActualizarResumen();
            MessageBox.Show("Listado actualizado", "Información",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvMovimientos_SelectionChanged(object sender, EventArgs e)
        {
            btnEliminar.Enabled = dgvMovimientos.SelectedRows.Count > 0;
        }
    }
}