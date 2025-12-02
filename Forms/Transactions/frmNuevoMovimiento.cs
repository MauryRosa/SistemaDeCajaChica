using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using SistemaDeCajaChica.Data;
using SistemaDeCajaChica.Services;
using SistemaDeCajaChica.Utilities;

namespace SistemaDeCajaChica.Forms.Transactions
{
    public partial class frmNuevoMovimiento : Form
    {
        private decimal saldoActual = 0;
        private decimal montoIngresado = 0;

        public frmNuevoMovimiento()
        {
            InitializeComponent();
        }

        private void frmNuevoMovimiento_Load(object sender, EventArgs e)
        {
            CargarDatosIniciales();
            CalcularNuevoSaldo();
        }

        private void CargarDatosIniciales()
        {
            try
            {
                // Obtener número correlativo automático
                int numeroCorrelativo = ObtenerProximoNumeroCorrelativo();
                txtNumeroCorrelativo.Text = numeroCorrelativo.ToString();

                // Establecer fecha actual
                dtpFecha.Value = DateTime.Now;

                // Cargar proveedores
                CargarProveedores();

                // Cargar áreas de gasto
                CargarAreasGasto();

                // Cargar saldos actuales
                CargarSaldosActuales();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos iniciales: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ObtenerProximoNumeroCorrelativo()
        {
            string query = @"
                SELECT ISNULL(MAX(NumeroCorrelativo), 0) + 1 
                FROM MovimientosCaja mc
                INNER JOIN Meses m ON mc.MesId = m.MesId
                WHERE m.Activo = 1";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener número correlativo: {ex.Message}");
                return 1; // Valor por defecto
            }
        }

        private void CargarProveedores()
        {
            string query = "SELECT ProveedorId, Nombre FROM Proveedores WHERE Activo = 1 ORDER BY Nombre";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            cmbProveedor.Items.Clear();
                            while (reader.Read())
                            {
                                cmbProveedor.Items.Add(new
                                {
                                    Id = reader["ProveedorId"],
                                    Nombre = reader["Nombre"].ToString()
                                });
                            }
                        }
                    }
                }

                cmbProveedor.DisplayMember = "Nombre";
                cmbProveedor.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar proveedores: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarAreasGasto()
        {
            string query = "SELECT AreaId, Codigo, Nombre FROM AreasGasto ORDER BY Codigo";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            cmbAreaGasto.Items.Clear();
                            while (reader.Read())
                            {
                                cmbAreaGasto.Items.Add(new
                                {
                                    Id = reader["AreaId"],
                                    Display = $"{reader["Codigo"]} - {reader["Nombre"]}"
                                });
                            }
                        }
                    }
                }

                cmbAreaGasto.DisplayMember = "Display";
                cmbAreaGasto.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar áreas de gasto: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarSaldosActuales()
        {
            try
            {
                var resumen = DashboardService.ObtenerResumenMesActual();

                lblSaldoAnterior.Text = "$0.00"; // Por ahora, podemos calcularlo después
                lblSaldoInicial.Text = resumen.SaldoInicial.ToString("C2");
                lblGastosMes.Text = resumen.TotalGastado.ToString("C2");

                saldoActual = resumen.SaldoDisponible;
                CalcularNuevoSaldo();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cargar saldos: {ex.Message}");
            }
        }

        private void txtMonto_TextChanged(object sender, EventArgs e)
        {
            CalcularNuevoSaldo();
        }

        private void CalcularNuevoSaldo()
        {
            try
            {
                // Obtener monto ingresado
                if (!string.IsNullOrEmpty(txtMonto.Text) && decimal.TryParse(txtMonto.Text, out decimal monto))
                {
                    montoIngresado = monto;
                    decimal nuevoSaldo = saldoActual - montoIngresado;

                    lblNuevoSaldo.Text = nuevoSaldo.ToString("C2");

                    // Cambiar color según el saldo
                    if (nuevoSaldo < 0)
                    {
                        lblNuevoSaldo.ForeColor = System.Drawing.Color.Red;
                        btnGuardar.Enabled = false;
                    }
                    else if (nuevoSaldo < 500)
                    {
                        lblNuevoSaldo.ForeColor = System.Drawing.Color.Orange;
                        btnGuardar.Enabled = true;
                    }
                    else
                    {
                        lblNuevoSaldo.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
                        btnGuardar.Enabled = true;
                    }
                }
                else
                {
                    lblNuevoSaldo.Text = saldoActual.ToString("C2");
                    lblNuevoSaldo.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
                    btnGuardar.Enabled = false;
                    montoIngresado = 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en cálculo de saldo: {ex.Message}");
            }
        }

        private void txtMonto_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números, punto decimal y tecla de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            // Permitir solo un punto decimal
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
                return;
            }

            // No permitir punto al inicio
            if (e.KeyChar == '.' && (sender as TextBox).Text.Length == 0)
            {
                e.Handled = true;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            try
            {
                GuardarMovimiento();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar movimiento: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarDatos()
        {
            // Validar monto
            if (!decimal.TryParse(txtMonto.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Por favor ingrese un monto válido mayor a cero",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMonto.Focus();
                return false;
            }

            // Validar que no exceda el saldo disponible
            if (monto > saldoActual)
            {
                MessageBox.Show("El monto ingresado excede el saldo disponible",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMonto.Focus();
                return false;
            }

            // Validar proveedor
            if (cmbProveedor.SelectedItem == null)
            {
                MessageBox.Show("Por favor seleccione un proveedor",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProveedor.Focus();
                return false;
            }

            // Validar área de gasto
            if (cmbAreaGasto.SelectedItem == null)
            {
                MessageBox.Show("Por favor seleccione un área de gasto",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbAreaGasto.Focus();
                return false;
            }

            // Validar concepto
            if (string.IsNullOrWhiteSpace(txtConcepto.Text))
            {
                MessageBox.Show("Por favor ingrese el concepto de la compra",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConcepto.Focus();
                return false;
            }

            // Validar número de factura
            if (string.IsNullOrWhiteSpace(txtNumeroFactura.Text))
            {
                MessageBox.Show("Por favor ingrese el número de factura",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumeroFactura.Focus();
                return false;
            }

            return true;
        }

        private void GuardarMovimiento()
        {
            try
            {
                // Obtener IDs necesarios
                int mesId = ObtenerMesActivo();
                int usuarioId = ObtenerUsuarioIdActual();
                decimal nuevoSaldo = saldoActual - montoIngresado;

                string query = @"
                    INSERT INTO MovimientosCaja 
                    (MesId, NumeroCorrelativo, Fecha, NumeroFactura, ProveedorId, AreaId, Concepto, Monto, Haber, Saldo, UusarioId)
                    VALUES
                    (@MesId, @NumeroCorrelativo, @Fecha, @NumeroFactura, @ProveedorId, @AreaId, 
                     @Concepto, @Monto, @Haber, @Saldo, @UsuarioId)";

                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        dynamic proveedor = cmbProveedor.SelectedItem;
                        dynamic area = cmbAreaGasto.SelectedItem;

                        command.Parameters.AddWithValue("@MesId", mesId);
                        command.Parameters.AddWithValue("@NumeroCorrelativo", Convert.ToInt32(txtNumeroCorrelativo.Text));
                        command.Parameters.AddWithValue("@Fecha", dtpFecha.Value.Date);
                        command.Parameters.AddWithValue("@NumeroFactura", txtNumeroFactura.Text.Trim());
                        command.Parameters.AddWithValue("@ProveedorId", proveedor.Id);
                        command.Parameters.AddWithValue("@AreaId", area.Id);
                        command.Parameters.AddWithValue("@Concepto", txtConcepto.Text.Trim());
                        command.Parameters.AddWithValue("@Monto", montoIngresado);
                        command.Parameters.AddWithValue("@Haber", montoIngresado);
                        command.Parameters.AddWithValue("@Saldo", nuevoSaldo);
                        command.Parameters.AddWithValue("@UsuarioId", usuarioId);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("✅ Movimiento guardado exitosamente",
                                          "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Actualizar saldo actual por si se agregan más movimientos
                            saldoActual = nuevoSaldo;

                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("❌ No se pudo guardar el movimiento",
                                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show("❌ Ya existe un movimiento con ese número correlativo",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"❌ Error de base de datos: {ex.Message}",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al guardar movimiento: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ObtenerMesActivo()
        {
            string query = "SELECT MesId FROM Meses WHERE Activo = 1";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        var result = command.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show("No hay un mes activo configurado. Se creará uno automáticamente.",
                                          "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return CrearMesActual();
                        }

                        int mesId = Convert.ToInt32(result);
                        System.Diagnostics.Debug.WriteLine($"Mes activo encontrado: {mesId}");
                        return mesId;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener mes activo: {ex.Message}");
                MessageBox.Show("Error al obtener el mes activo. Se intentará crear uno nuevo.",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return CrearMesActual();
            }
        }

        private int CrearMesActual()
        {
            string query = @"
        INSERT INTO Meses (Anio, Mes, SaldoAnterior, SaldoInicial, FechaInicio, FechaFin, Activo)
        OUTPUT INSERTED.MesId
        VALUES (@Anio, @Mes, @SaldoAnterior, @SaldoInicial, @FechaInicio, @FechaFin, 1)";

            try
            {
                using (var connection = ConexionBD.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        DateTime now = DateTime.Now;
                        DateTime inicioMes = new DateTime(now.Year, now.Month, 1);
                        DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);

                        command.Parameters.AddWithValue("@Anio", now.Year);
                        command.Parameters.AddWithValue("@Mes", now.Month);
                        command.Parameters.AddWithValue("@SaldoAnterior", 0);
                        command.Parameters.AddWithValue("@SaldoInicial", 2000.00);
                        command.Parameters.AddWithValue("@FechaInicio", inicioMes);
                        command.Parameters.AddWithValue("@FechaFin", finMes);

                        int nuevoMesId = Convert.ToInt32(command.ExecuteScalar());

                        MessageBox.Show($"✅ Se creó automáticamente el mes de {inicioMes:MMMM yyyy} (ID: {nuevoMesId})",
                                      "Mes Creado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return nuevoMesId;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al crear mes: {ex.Message}");
                MessageBox.Show($"❌ Error crítico: No se pudo crear el mes automáticamente.\n\nDetalle: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw; // Relanzar la excepción para que se maneje en el método llamador
            }
        }

        private int ObtenerUsuarioIdActual()
        {
            // Si estás usando la clase SesionActual que creamos
            if (SesionActual.Usuario != null)
            {
                return SesionActual.Usuario.UusarioId;
            }

            // Si no, usar un valor por defecto (admin)
            return 1;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea cancelar? Los datos no guardados se perderán.",
                              "Confirmar Cancelación",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void panelForm_Paint(object sender, PaintEventArgs e)
        {
            // Este método puede quedar vacío
        }

        // Métodos opcionales para mejor navegación con Enter
        private void txtNumeroFactura_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                cmbProveedor.Focus();
            }
        }

        private void cmbProveedor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                cmbAreaGasto.Focus();
            }
        }

        private void cmbAreaGasto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                txtConcepto.Focus();
            }
        }

        private void txtConcepto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                txtMonto.Focus();
            }
        }
    }
}