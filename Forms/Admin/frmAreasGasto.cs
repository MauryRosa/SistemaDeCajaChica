using System;
using System.Linq;
using System.Windows.Forms;
using SistemaDeCajaChica.Services;

namespace SistemaDeCajaChica.Forms.Admin
{
    public partial class frmAreasGasto : Form
    {
        private enum ModoFormulario
        {
            Nuevo,
            Editar,
            Ver
        }

        private ModoFormulario modoActual = ModoFormulario.Ver;
        private int areaIdActual = 0;
        private AreaGastoService areaGastoService;

        public frmAreasGasto()
        {
            InitializeComponent();
            areaGastoService = new AreaGastoService();
        }

        private void frmAreasGasto_Load(object sender, EventArgs e)
        {
            CargarAreasGasto();
            ConfigurarModoVer();
        }

        private void CargarAreasGasto()
        {
            try
            {
                var areas = areaGastoService.ObtenerTodas();

                // Limpiar solo las filas
                dgvAreasGasto.Rows.Clear();

                // Configurar columnas solo si no existen
                if (dgvAreasGasto.Columns.Count == 0)
                {
                    // Crear columnas manualmente
                    DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
                    colId.Name = "Areald";
                    colId.HeaderText = "ID";
                    colId.Width = 50;
                    colId.ReadOnly = true;

                    DataGridViewTextBoxColumn colCodigo = new DataGridViewTextBoxColumn();
                    colCodigo.Name = "Codigo";
                    colCodigo.HeaderText = "Código";
                    colCodigo.Width = 80;
                    colCodigo.ReadOnly = true;

                    DataGridViewTextBoxColumn colNombre = new DataGridViewTextBoxColumn();
                    colNombre.Name = "Nombre";
                    colNombre.HeaderText = "Nombre del Área";
                    colNombre.Width = 300;
                    colNombre.ReadOnly = true;

                    DataGridViewTextBoxColumn colDescripcion = new DataGridViewTextBoxColumn();
                    colDescripcion.Name = "Descripcion";
                    colDescripcion.HeaderText = "Descripción";
                    colDescripcion.Width = 350;
                    colDescripcion.ReadOnly = true;

                    // Agregar columnas al DataGridView
                    dgvAreasGasto.Columns.AddRange(new DataGridViewColumn[] { colId, colCodigo, colNombre, colDescripcion });
                }

                // Llenar con datos
                foreach (var area in areas)
                {
                    dgvAreasGasto.Rows.Add(
                        area.Areald,
                        area.Codigo,
                        area.Nombre,
                        area.Descripcion ?? string.Empty
                    );
                }

                dgvAreasGasto.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar áreas de gasto: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarModoVer()
        {
            modoActual = ModoFormulario.Ver;
            areaIdActual = 0;

            // Limpiar formulario
            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtDescripcion.Text = "";

            // Habilitar/Deshabilitar controles
            txtCodigo.Enabled = false;
            txtNombre.Enabled = false;
            txtDescripcion.Enabled = false;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;

            btnNuevo.Enabled = true;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;

            groupBoxFormulario.Text = "Datos del Área de Gasto (Solo Lectura)";
        }

        private void ConfigurarModoNuevo()
        {
            modoActual = ModoFormulario.Nuevo;
            areaIdActual = 0;

            // Limpiar formulario
            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtDescripcion.Text = "";

            // Habilitar controles
            txtCodigo.Enabled = true;
            txtNombre.Enabled = true;
            txtDescripcion.Enabled = true;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;

            btnNuevo.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;

            groupBoxFormulario.Text = "Nueva Área de Gasto";
            txtCodigo.Focus();
        }

        private void ConfigurarModoEditar()
        {
            modoActual = ModoFormulario.Editar;

            // Habilitar controles
            txtCodigo.Enabled = true;
            txtNombre.Enabled = true;
            txtDescripcion.Enabled = true;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;

            btnNuevo.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;

            groupBoxFormulario.Text = "Editando Área de Gasto";
            txtCodigo.Focus();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            ConfigurarModoNuevo();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (areaIdActual > 0)
            {
                ConfigurarModoEditar();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (areaIdActual <= 0)
            {
                MessageBox.Show("Por favor seleccione un área de gasto para eliminar",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro que desea eliminar esta área de gasto?",
                              "Confirmar Eliminación",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (areaGastoService.Eliminar(areaIdActual))
                    {
                        MessageBox.Show("Área de gasto eliminada exitosamente",
                                      "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarAreasGasto();
                        ConfigurarModoVer();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el área de gasto",
                                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar área de gasto: {ex.Message}",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            try
            {
                bool resultado = false;
                string mensaje = "";

                if (modoActual == ModoFormulario.Nuevo)
                {
                    resultado = areaGastoService.Insertar(
                        txtCodigo.Text.Trim(),
                        txtNombre.Text.Trim(),
                        txtDescripcion.Text.Trim()
                    );
                    mensaje = "Área de gasto creada exitosamente";
                }
                else if (modoActual == ModoFormulario.Editar)
                {
                    resultado = areaGastoService.Actualizar(
                        areaIdActual,
                        txtCodigo.Text.Trim(),
                        txtNombre.Text.Trim(),
                        txtDescripcion.Text.Trim()
                    );
                    mensaje = "Área de gasto actualizada exitosamente";
                }

                if (resultado)
                {
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarAreasGasto();
                    ConfigurarModoVer();
                }
                else
                {
                    MessageBox.Show("Error al guardar el área de gasto",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar área de gasto: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (modoActual == ModoFormulario.Nuevo)
            {
                ConfigurarModoVer();
            }
            else if (modoActual == ModoFormulario.Editar)
            {
                // Recargar datos del área actual
                if (areaIdActual > 0)
                {
                    CargarDatosArea(areaIdActual);
                }
                ConfigurarModoVer();
            }
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Por favor ingrese el código del área",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor ingrese el nombre del área",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (txtCodigo.Text.Trim().Length > 10)
            {
                MessageBox.Show("El código no puede tener más de 10 caracteres",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return false;
            }

            if (txtNombre.Text.Trim().Length > 100)
            {
                MessageBox.Show("El nombre no puede tener más de 100 caracteres",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            return true;
        }

        private void dgvAreasGasto_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAreasGasto.SelectedRows.Count > 0)
            {
                var selectedRow = dgvAreasGasto.SelectedRows[0];
                areaIdActual = Convert.ToInt32(selectedRow.Cells["Areald"].Value);

                CargarDatosArea(areaIdActual);

                // Habilitar botones de edición
                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;
            }
            else
            {
                areaIdActual = 0;
                btnEditar.Enabled = false;
                btnEliminar.Enabled = false;
            }
        }

        private void CargarDatosArea(int areaId)
        {
            try
            {
                var area = areaGastoService.ObtenerPorId(areaId);

                if (area != null)
                {
                    txtCodigo.Text = area.Codigo;
                    txtNombre.Text = area.Nombre;
                    txtDescripcion.Text = area.Descripcion ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del área: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
