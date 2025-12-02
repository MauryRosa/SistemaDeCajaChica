using System;
using System.Windows.Forms;

namespace SistemaDeCajaChica.Forms.Admin
{
    public partial class frmNuevoMes : Form
    {
        public decimal SaldoInicial { get; private set; }

        public frmNuevoMes()
        {
            InitializeComponent();
        }

        private void frmNuevoMes_Load(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            lblNuevoMes.Text = $"Abrir {now:MMMM yyyy}";
            numSaldoInicial.Focus();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (numSaldoInicial.Value <= 0)
            {
                MessageBox.Show("Por favor ingrese un saldo inicial mayor a cero",
                              "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numSaldoInicial.Focus();
                return;
            }

            SaldoInicial = numSaldoInicial.Value;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void panelContenido_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}