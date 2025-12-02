using System;
using System.Linq;
using System.Windows.Forms;
using SistemaDeCajaChica.Services;

namespace SistemaDeCajaChica.Forms.Admin
{
    public partial class frmProveedores : Form
    {
        private enum ModoFormulario
        {
            Nuevo,
            Editar,
            Ver
        }

        private ModoFormulario modoActual = ModoFormulario.Ver;
        private int proveedorIdActual = 0;

        public frmProveedores()
        {
            InitializeComponent();
        }

        private void frmProveedores_Load(object sender, EventArgs e)
        {
            CargarProveedores();
            ConfigurarModoVer();
        }

        private void CargarProveedores()
        {
            try
            {
                var proveedores = ProveedorService.ObtenerTodos();

                // Verificar y crear columnas solo si no existen
                if (dgvProveedores.Columns.Count == 0)
                {
                    // Crear columnas manualmente
                    DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
                    colId.Name = "ProveedorId";
                    colId.HeaderText = "ID";
                    colId.Width = 50;
                    colId.ReadOnly = true;

                    DataGridViewTextBoxColumn colNombre = new DataGridViewTextBoxColumn();
                    colNombre.Name = "Nombre";
                    colNombre.HeaderText = "Nombre del Proveedor";
                    colNombre.Width = 400;
                    colNombre.ReadOnly = true;

                    DataGridViewTextBoxColumn colEstado = new DataGridViewTextBoxColumn();
                    colEstado.Name = "Estado";
                    colEstado.HeaderText = "Estado";
                    colEstado.Width = 80;
                    colEstado.ReadOnly = true;

                    // Agregar columnas al DataGridView
                    dgvProveedores.Columns.AddRange(new DataGridViewColumn[] { colId, colNombre, colEstado });
                }

                // Limpiar solo las filas
                dgvProveedores.Rows.Clear();

                // Llenar con datos
                foreach (var proveedor in proveedores)
                {
                    dgvProveedores.Rows.Add(
                        proveedor.ProveedorId,
                        proveedor.Nombre,
                        proveedor.Activo ? "Activo" : "Inactivo"
                    );
                }

                dgvProveedores.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar proveedores: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarModoVer()
        {
            modoActual = ModoFormulario.Ver;
            proveedorIdActual = 0;

            // Limpiar formulario
            txtNombre.Text = "";
            chkActivo.Checked = true;

            // Habilitar/Deshabilitar controles
            txtNombre.Enabled = false;
            chkActivo.Enabled = false;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;

            btnNuevo.Enabled = true;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;

            groupBoxFormulario.Text = "Datos del Proveedor";
        }

        private void ConfigurarModoNuevo()
        {
            modoActual = ModoFormulario.Nuevo;
            proveedorIdActual = 0;

            // Limpiar formulario
            txtNombre.Text = "";
            chkActivo.Checked = true;

            // Habilitar controles
            txtNombre.Enabled = true;
            chkActivo.Enabled = true;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;

            btnNuevo.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;

            groupBoxFormulario.Text = "Nuevo Proveedor";
            txtNombre.Focus();
        }

        private void ConfigurarModoEditar()
        {
            modoActual = ModoFormulario.Editar;

            // Habilitar controles
            txtNombre.Enabled = true;
            chkActivo.Enabled = true;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;

            btnNuevo.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;

            groupBoxFormulario.Text = "Editando Proveedor";
            txtNombre.Focus();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            ConfigurarModoNuevo();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (proveedorIdActual > 0)
            {
                ConfigurarModoEditar();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (proveedorIdActual <= 0)
            {
                MessageBox.Show("Por favor seleccione un proveedor para eliminar",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro que desea eliminar/desactivar este proveedor?",
                              "Confirmar Eliminación",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (ProveedorService.Eliminar(proveedorIdActual))
                    {
                        MessageBox.Show("Proveedor eliminado/desactivado exitosamente",
                                      "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarProveedores();
                        ConfigurarModoVer();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el proveedor",
                                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar proveedor: {ex.Message}",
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
                    resultado = ProveedorService.Insertar(txtNombre.Text.Trim(), chkActivo.Checked);
                    mensaje = "Proveedor creado exitosamente";
                }
                else if (modoActual == ModoFormulario.Editar)
                {
                    resultado = ProveedorService.Actualizar(proveedorIdActual, txtNombre.Text.Trim(), chkActivo.Checked);
                    mensaje = "Proveedor actualizado exitosamente";
                }

                if (resultado)
                {
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarProveedores();
                    ConfigurarModoVer();
                }
                else
                {
                    MessageBox.Show("Error al guardar el proveedor",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar proveedor: {ex.Message}",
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
                // Recargar datos del proveedor actual
                if (proveedorIdActual > 0)
                {
                    CargarDatosProveedor(proveedorIdActual);
                }
                ConfigurarModoVer();
            }
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor ingrese el nombre del proveedor",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (txtNombre.Text.Trim().Length < 3)
            {
                MessageBox.Show("El nombre del proveedor debe tener al menos 3 caracteres",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            return true;
        }

        private void dgvProveedores_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProveedores.SelectedRows.Count > 0)
            {
                var selectedRow = dgvProveedores.SelectedRows[0];
                proveedorIdActual = Convert.ToInt32(selectedRow.Cells["ProveedorId"].Value);

                CargarDatosProveedor(proveedorIdActual);

                // Habilitar botones de edición
                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;
            }
            else
            {
                proveedorIdActual = 0;
                btnEditar.Enabled = false;
                btnEliminar.Enabled = false;
            }
        }

        private void CargarDatosProveedor(int proveedorId)
        {
            try
            {
                var proveedor = ProveedorService.ObtenerPorId(proveedorId);

                if (proveedor != null)
                {
                    txtNombre.Text = proveedor.Nombre;
                    chkActivo.Checked = proveedor.Activo;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del proveedor: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
