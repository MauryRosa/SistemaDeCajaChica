using System;
using System.Linq;
using System.Windows.Forms;
using SistemaDeCajaChica.Services;

namespace SistemaDeCajaChica.Forms.Admin
{
    public partial class frmUsuarios : Form
    {
        private enum ModoFormulario
        {
            Nuevo,
            Editar,
            Ver,
            CambiarPassword
        }

        private ModoFormulario modoActual = ModoFormulario.Ver;
        private int usuarioIdActual = 0;
        private UsuarioService usuarioService;

        public frmUsuarios()
        {
            InitializeComponent();
            usuarioService = new UsuarioService();
        }

        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
            CargarRoles();
            ConfigurarModoVer();
        }

        private void CargarUsuarios()
        {
            try
            {
                var usuarios = usuarioService.ObtenerTodos();

                // Limpiar DataGridView
                dgvUsuarios.Rows.Clear();

                // Configurar columnas si no existen
                if (dgvUsuarios.Columns.Count == 0)
                {
                    ConfigurarColumnasDataGridView();
                }

                // Llenar con datos
                foreach (var usuario in usuarios)
                {
                    dgvUsuarios.Rows.Add(
                        usuario.UusarioId,  // Usar la propiedad correcta
                        usuario.NombreUsuario,
                        usuario.NombreCompleto,
                        usuario.Email ?? "",
                        usuario.RolNombre,
                        usuario.Activo ? "Activo" : "Inactivo",
                        usuario.FechaCreacion.ToString("dd/MM/yyyy"),
                        usuario.UltimoLogin?.ToString("dd/MM/yyyy HH:mm") ?? "Nunca"
                    );
                }

                dgvUsuarios.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuarios: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasDataGridView()
        {
            // Configurar columnas manualmente sin usar array
            dgvUsuarios.Columns.Add("UusarioId", "ID");
            dgvUsuarios.Columns.Add("NombreUsuario", "Usuario");
            dgvUsuarios.Columns.Add("NombreCompleto", "Nombre Completo");
            dgvUsuarios.Columns.Add("Email", "Email");
            dgvUsuarios.Columns.Add("Rol", "Rol");
            dgvUsuarios.Columns.Add("Estado", "Estado");
            dgvUsuarios.Columns.Add("FechaCreacion", "Creado");
            dgvUsuarios.Columns.Add("UltimoAcceso", "Último Acceso");

            // Configurar anchos
            dgvUsuarios.Columns["UusarioId"].Width = 50;
            dgvUsuarios.Columns["NombreUsuario"].Width = 120;
            dgvUsuarios.Columns["NombreCompleto"].Width = 200;
            dgvUsuarios.Columns["Email"].Width = 180;
            dgvUsuarios.Columns["Rol"].Width = 120;
            dgvUsuarios.Columns["Estado"].Width = 80;
            dgvUsuarios.Columns["FechaCreacion"].Width = 100;
            dgvUsuarios.Columns["UltimoAcceso"].Width = 130;

            // Ocultar columna ID
            dgvUsuarios.Columns["UusarioId"].Visible = false;
        }

        private void CargarRoles()
        {
            try
            {
                var roles = usuarioService.ObtenerRoles();

                cmbRol.Items.Clear();
                foreach (var rol in roles)
                {
                    cmbRol.Items.Add(new
                    {
                        Id = rol.RolId,
                        Display = $"{rol.Nombre} - {rol.Descripcion}"
                    });
                }

                cmbRol.DisplayMember = "Display";
                cmbRol.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar roles: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarModoVer()
        {
            modoActual = ModoFormulario.Ver;
            usuarioIdActual = 0;

            // Limpiar formulario
            txtNombreUsuario.Text = "";
            txtNombreCompleto.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtConfirmarPassword.Text = "";
            chkActivo.Checked = true;

            // Habilitar/Deshabilitar controles
            HabilitarControlesFormulario(false);
            HabilitarControlesPassword(false);
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;

            btnNuevo.Enabled = true;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCambiarPassword.Enabled = false;

            groupBoxFormulario.Text = "Datos del Usuario (Solo Lectura)";
        }

        private void ConfigurarModoNuevo()
        {
            modoActual = ModoFormulario.Nuevo;
            usuarioIdActual = 0;

            // Limpiar formulario
            txtNombreUsuario.Text = "";
            txtNombreCompleto.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtConfirmarPassword.Text = "";
            chkActivo.Checked = true;

            // Habilitar controles
            HabilitarControlesFormulario(true);
            HabilitarControlesPassword(true);
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;

            btnNuevo.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCambiarPassword.Enabled = false;

            groupBoxFormulario.Text = "Nuevo Usuario";
            txtNombreUsuario.Focus();
        }

        private void ConfigurarModoEditar()
        {
            modoActual = ModoFormulario.Editar;

            // Habilitar controles (excepto password)
            HabilitarControlesFormulario(true);
            HabilitarControlesPassword(false);
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;

            btnNuevo.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCambiarPassword.Enabled = false;

            groupBoxFormulario.Text = "Editando Usuario";
            txtNombreUsuario.Focus();
        }

        private void ConfigurarModoCambiarPassword()
        {
            modoActual = ModoFormulario.CambiarPassword;

            // Solo habilitar controles de password
            HabilitarControlesFormulario(false);
            HabilitarControlesPassword(true);
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;

            btnNuevo.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCambiarPassword.Enabled = false;

            groupBoxFormulario.Text = "Cambiar Contraseña";
            txtPassword.Focus();
        }

        private void HabilitarControlesFormulario(bool habilitar)
        {
            txtNombreUsuario.Enabled = habilitar;
            txtNombreCompleto.Enabled = habilitar;
            txtEmail.Enabled = habilitar;
            cmbRol.Enabled = habilitar;
            chkActivo.Enabled = habilitar;
        }

        private void HabilitarControlesPassword(bool habilitar)
        {
            txtPassword.Enabled = habilitar;
            txtConfirmarPassword.Enabled = habilitar;
            lblPassword.Enabled = habilitar;
            lblConfirmarPassword.Enabled = habilitar;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            ConfigurarModoNuevo();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (usuarioIdActual > 0)
            {
                ConfigurarModoEditar();
            }
        }

        private void btnCambiarPassword_Click(object sender, EventArgs e)
        {
            if (usuarioIdActual > 0)
            {
                ConfigurarModoCambiarPassword();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (usuarioIdActual <= 0)
            {
                MessageBox.Show("Por favor seleccione un usuario para eliminar",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro que desea eliminar este usuario?",
                              "Confirmar Eliminación",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (usuarioService.Eliminar(usuarioIdActual))
                    {
                        MessageBox.Show("Usuario eliminado exitosamente",
                                      "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarUsuarios();
                        ConfigurarModoVer();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el usuario",
                                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar usuario: {ex.Message}",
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
                    resultado = usuarioService.Insertar(
                        txtNombreUsuario.Text.Trim(),
                        txtNombreCompleto.Text.Trim(),
                        txtEmail.Text.Trim(),
                        txtPassword.Text,
                        (cmbRol.SelectedItem as dynamic)?.Id ?? 1,
                        chkActivo.Checked
                    );
                    mensaje = "Usuario creado exitosamente";
                }
                else if (modoActual == ModoFormulario.Editar)
                {
                    resultado = usuarioService.Actualizar(
                        usuarioIdActual,
                        txtNombreUsuario.Text.Trim(),
                        txtNombreCompleto.Text.Trim(),
                        txtEmail.Text.Trim(),
                        (cmbRol.SelectedItem as dynamic)?.Id ?? 1,
                        chkActivo.Checked
                    );
                    mensaje = "Usuario actualizado exitosamente";
                }
                else if (modoActual == ModoFormulario.CambiarPassword)
                {
                    resultado = usuarioService.ActualizarPassword(usuarioIdActual, txtPassword.Text);
                    mensaje = "Contraseña actualizada exitosamente";
                }

                if (resultado)
                {
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarUsuarios();
                    ConfigurarModoVer();
                }
                else
                {
                    MessageBox.Show("Error al guardar el usuario",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar usuario: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (modoActual == ModoFormulario.Nuevo || modoActual == ModoFormulario.CambiarPassword)
            {
                ConfigurarModoVer();
            }
            else if (modoActual == ModoFormulario.Editar)
            {
                // Recargar datos del usuario actual
                if (usuarioIdActual > 0)
                {
                    CargarDatosUsuario(usuarioIdActual);
                }
                ConfigurarModoVer();
            }
        }

        private bool ValidarDatos()
        {
            // Validar nombre de usuario
            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
            {
                MessageBox.Show("Por favor ingrese el nombre de usuario",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreUsuario.Focus();
                return false;
            }

            // Validar nombre completo
            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text))
            {
                MessageBox.Show("Por favor ingrese el nombre completo",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCompleto.Focus();
                return false;
            }

            // Validar rol
            if (cmbRol.SelectedItem == null && modoActual != ModoFormulario.CambiarPassword)
            {
                MessageBox.Show("Por favor seleccione un rol",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRol.Focus();
                return false;
            }

            // Validar nombre de usuario único (solo en nuevo y edición)
            if ((modoActual == ModoFormulario.Nuevo || modoActual == ModoFormulario.Editar) &&
                usuarioService.ExisteNombreUsuario(txtNombreUsuario.Text.Trim(), usuarioIdActual))
            {
                MessageBox.Show("Ya existe un usuario con ese nombre de usuario",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreUsuario.Focus();
                return false;
            }

            // Validar contraseña (solo en nuevo y cambiar password)
            if (modoActual == ModoFormulario.Nuevo || modoActual == ModoFormulario.CambiarPassword)
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Por favor ingrese la contraseña",
                                  "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return false;
                }

                if (txtPassword.Text.Length < 4)
                {
                    MessageBox.Show("La contraseña debe tener al menos 4 caracteres",
                                  "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return false;
                }

                if (txtPassword.Text != txtConfirmarPassword.Text)
                {
                    MessageBox.Show("Las contraseñas no coinciden",
                                  "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmarPassword.Focus();
                    return false;
                }
            }

            return true;
        }

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                var selectedRow = dgvUsuarios.SelectedRows[0];
                usuarioIdActual = Convert.ToInt32(selectedRow.Cells["UusarioId"].Value);  // Usar el nombre correcto

                CargarDatosUsuario(usuarioIdActual);

                // Habilitar botones de edición
                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;
                btnCambiarPassword.Enabled = true;
            }
            else
            {
                usuarioIdActual = 0;
                btnEditar.Enabled = false;
                btnEliminar.Enabled = false;
                btnCambiarPassword.Enabled = false;
            }
        }

        private void CargarDatosUsuario(int usuarioId)
        {
            try
            {
                var usuario = usuarioService.ObtenerPorId(usuarioId);

                if (usuario != null)
                {
                    txtNombreUsuario.Text = usuario.NombreUsuario;
                    txtNombreCompleto.Text = usuario.NombreCompleto;
                    txtEmail.Text = usuario.Email ?? "";

                    // Seleccionar el rol correspondiente
                    foreach (dynamic item in cmbRol.Items)
                    {
                        if (item.Id == usuario.RolId)
                        {
                            cmbRol.SelectedItem = item;
                            break;
                        }
                    }

                    chkActivo.Checked = usuario.Activo;

                    // Limpiar campos de password
                    txtPassword.Text = "";
                    txtConfirmarPassword.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del usuario: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBoxAcciones_Enter(object sender, EventArgs e)
        {

        }
    }
}