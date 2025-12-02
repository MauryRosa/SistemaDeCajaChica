using System;
using System.Windows.Forms;
using SistemaDeCajaChica.Services;

namespace SistemaDeCajaChica.Forms.Admin
{
    public partial class frmAdministrarMeses : Form
    {
        private MesService mesService;
        private MesService.MesInfo mesActual;

        public frmAdministrarMeses()
        {
            InitializeComponent();
            mesService = new MesService();
        }

        private void frmAdministrarMeses_Load(object sender, EventArgs e)
        {
            CargarDatosMesActual();
        }

        private void CargarDatosMesActual()
        {
            try
            {
                mesActual = mesService.ObtenerMesActivo();

                if (mesActual != null)
                {
                    lblMesActual.Text = $"{mesActual.NombreMes} {mesActual.Anio}";
                    lblSaldoInicial.Text = mesActual.SaldoInicial.ToString("C2");
                    lblSaldoAjustado.Text = mesActual.SaldoAjustado.ToString("C2");
                    lblTotalGastado.Text = mesActual.TotalGastado.ToString("C2");
                    lblSaldoDisponible.Text = mesActual.SaldoDisponible.ToString("C2");
                    lblEstado.Text = mesActual.Cerrado ? "CERRADO" : "ABIERTO";
                    lblEstado.ForeColor = mesActual.Cerrado ? System.Drawing.Color.Red : System.Drawing.Color.Green;

                    // Habilitar/deshabilitar controles según estado
                    btnCerrarMes.Enabled = !mesActual.Cerrado;
                    btnAgregarSaldo.Enabled = !mesActual.Cerrado;
                    numNuevoSaldo.Enabled = !mesActual.Cerrado;
                }
                else
                {
                    MessageBox.Show("No hay un mes activo configurado.",
                                  "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblMesActual.Text = "No hay mes activo";
                    btnCerrarMes.Enabled = false;
                    btnAgregarSaldo.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del mes: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregarSaldo_Click(object sender, EventArgs e)
        {
            if (numNuevoSaldo.Value <= 0)
            {
                MessageBox.Show("Por favor ingrese un monto mayor a cero",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numNuevoSaldo.Focus();
                return;
            }

            if (MessageBox.Show($"¿Está seguro que desea agregar {numNuevoSaldo.Value:C2} al saldo del mes actual?",
                              "Confirmar Agregar Saldo",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (mesService.AgregarSaldo(numNuevoSaldo.Value))
                    {
                        MessageBox.Show("Saldo agregado exitosamente",
                                      "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        numNuevoSaldo.Value = 0;
                        CargarDatosMesActual();

                        // No cerrar el formulario, solo actualizar los datos
                        // El dashboard se actualizará cuando cierres el formulario
                    }
                    else
                    {
                        MessageBox.Show("Error al agregar saldo",
                                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al agregar saldo: {ex.Message}",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCerrarMes_Click(object sender, EventArgs e)
        {
            if (mesActual == null) return;

            if (MessageBox.Show($"¿Está seguro que desea CERRAR el mes de {mesActual.NombreMes} {mesActual.Anio}?\n\nUna vez cerrado, no se podrán agregar más movimientos.",
                              "Confirmar Cierre de Mes",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    if (mesService.CerrarMesActual())
                    {
                        MessageBox.Show("Mes cerrado exitosamente",
                                      "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarDatosMesActual();
                    }
                    else
                    {
                        MessageBox.Show("Error al cerrar el mes",
                                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cerrar mes: {ex.Message}",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAbrirNuevoMes_Click(object sender, EventArgs e)
        {
            if (mesActual != null && !mesActual.Cerrado)
            {
                MessageBox.Show("Debe cerrar el mes actual antes de abrir uno nuevo.",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new frmNuevoMes())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    decimal nuevoSaldo = frm.SaldoInicial;

                    try
                    {
                        if (mesService.AbrirNuevoMes(nuevoSaldo))
                        {
                            MessageBox.Show("Nuevo mes abierto exitosamente",
                                          "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarDatosMesActual();
                        }
                        else
                        {
                            MessageBox.Show("Error al abrir nuevo mes",
                                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al abrir nuevo mes: {ex.Message}",
                                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarDatosMesActual();
            MessageBox.Show("Datos actualizados", "Información",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
