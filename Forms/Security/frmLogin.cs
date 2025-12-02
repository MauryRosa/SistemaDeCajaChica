using System;
using System.Windows.Forms;
using SistemaDeCajaChica.Services;
using SistemaDeCajaChica.Utilities;

namespace SistemaDeCajaChica.Forms.Security
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text;

            // Validaciones básicas
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Por favor ingrese usuario y contraseña");
                return;
            }

            // Autenticar
            var usuarioAutenticado = AuthService.Autenticar(usuario, password);

            if (usuarioAutenticado != null)
            {
                SesionActual.Usuario = usuarioAutenticado;
                SesionActual.FechaLogin = DateTime.Now;

                this.Hide();
                new Forms.frmMain().Show();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }
    }
}