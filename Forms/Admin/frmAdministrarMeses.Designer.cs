namespace SistemaDeCajaChica.Forms.Admin
{
    partial class frmAdministrarMeses
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.groupBoxAcciones = new System.Windows.Forms.GroupBox();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnAbrirNuevoMes = new System.Windows.Forms.Button();
            this.btnCerrarMes = new System.Windows.Forms.Button();
            this.groupBoxMesActual = new System.Windows.Forms.GroupBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblSaldoDisponible = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblTotalGastado = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSaldoAjustado = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblSaldoInicial = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblMesActual = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBoxAgregarSaldo = new System.Windows.Forms.GroupBox();
            this.btnAgregarSaldo = new System.Windows.Forms.Button();
            this.numNuevoSaldo = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelContenido.SuspendLayout();
            this.groupBoxAcciones.SuspendLayout();
            this.groupBoxMesActual.SuspendLayout();
            this.groupBoxAgregarSaldo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNuevoSaldo)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(900, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 25);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(237, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Administración de Meses";
            // 
            // panelContenido
            // 
            this.panelContenido.BackColor = System.Drawing.Color.White;
            this.panelContenido.Controls.Add(this.groupBoxAcciones);
            this.panelContenido.Controls.Add(this.groupBoxMesActual);
            this.panelContenido.Controls.Add(this.groupBoxAgregarSaldo);
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(0, 80);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Padding = new System.Windows.Forms.Padding(20);
            this.panelContenido.Size = new System.Drawing.Size(900, 620);
            this.panelContenido.TabIndex = 1;
            // 
            // groupBoxAcciones
            // 
            this.groupBoxAcciones.Controls.Add(this.btnCerrar);
            this.groupBoxAcciones.Controls.Add(this.btnActualizar);
            this.groupBoxAcciones.Controls.Add(this.btnAbrirNuevoMes);
            this.groupBoxAcciones.Controls.Add(this.btnCerrarMes);
            this.groupBoxAcciones.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxAcciones.Location = new System.Drawing.Point(23, 20);
            this.groupBoxAcciones.Name = "groupBoxAcciones";
            this.groupBoxAcciones.Size = new System.Drawing.Size(854, 80);
            this.groupBoxAcciones.TabIndex = 2;
            this.groupBoxAcciones.TabStop = false;
            this.groupBoxAcciones.Text = "Acciones";
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(360, 30);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 35);
            this.btnCerrar.TabIndex = 3;
            this.btnCerrar.Text = "CERRAR";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnActualizar.FlatAppearance.BorderSize = 0;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Location = new System.Drawing.Point(240, 30);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(100, 35);
            this.btnActualizar.TabIndex = 2;
            this.btnActualizar.Text = "ACTUALIZAR";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnAbrirNuevoMes
            // 
            this.btnAbrirNuevoMes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAbrirNuevoMes.FlatAppearance.BorderSize = 0;
            this.btnAbrirNuevoMes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirNuevoMes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbrirNuevoMes.ForeColor = System.Drawing.Color.White;
            this.btnAbrirNuevoMes.Location = new System.Drawing.Point(120, 30);
            this.btnAbrirNuevoMes.Name = "btnAbrirNuevoMes";
            this.btnAbrirNuevoMes.Size = new System.Drawing.Size(100, 35);
            this.btnAbrirNuevoMes.TabIndex = 1;
            this.btnAbrirNuevoMes.Text = "NUEVO MES";
            this.btnAbrirNuevoMes.UseVisualStyleBackColor = false;
            this.btnAbrirNuevoMes.Click += new System.EventHandler(this.btnAbrirNuevoMes_Click);
            // 
            // btnCerrarMes
            // 
            this.btnCerrarMes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnCerrarMes.FlatAppearance.BorderSize = 0;
            this.btnCerrarMes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarMes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrarMes.ForeColor = System.Drawing.Color.White;
            this.btnCerrarMes.Location = new System.Drawing.Point(20, 30);
            this.btnCerrarMes.Name = "btnCerrarMes";
            this.btnCerrarMes.Size = new System.Drawing.Size(100, 35);
            this.btnCerrarMes.TabIndex = 0;
            this.btnCerrarMes.Text = "CERRAR MES";
            this.btnCerrarMes.UseVisualStyleBackColor = false;
            this.btnCerrarMes.Click += new System.EventHandler(this.btnCerrarMes_Click);
            // 
            // groupBoxMesActual
            // 
            this.groupBoxMesActual.Controls.Add(this.lblEstado);
            this.groupBoxMesActual.Controls.Add(this.label7);
            this.groupBoxMesActual.Controls.Add(this.lblSaldoDisponible);
            this.groupBoxMesActual.Controls.Add(this.label5);
            this.groupBoxMesActual.Controls.Add(this.lblTotalGastado);
            this.groupBoxMesActual.Controls.Add(this.label3);
            this.groupBoxMesActual.Controls.Add(this.lblSaldoAjustado);
            this.groupBoxMesActual.Controls.Add(this.label8);
            this.groupBoxMesActual.Controls.Add(this.lblSaldoInicial);
            this.groupBoxMesActual.Controls.Add(this.label6);
            this.groupBoxMesActual.Controls.Add(this.lblMesActual);
            this.groupBoxMesActual.Controls.Add(this.label4);
            this.groupBoxMesActual.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxMesActual.Location = new System.Drawing.Point(23, 120);
            this.groupBoxMesActual.Name = "groupBoxMesActual";
            this.groupBoxMesActual.Size = new System.Drawing.Size(854, 200);
            this.groupBoxMesActual.TabIndex = 1;
            this.groupBoxMesActual.TabStop = false;
            this.groupBoxMesActual.Text = "Mes Actual";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.Location = new System.Drawing.Point(200, 160);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(69, 21);
            this.lblEstado.TabIndex = 11;
            this.lblEstado.Text = "ABIERTO";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(50, 160);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(54, 19);
            this.label7.TabIndex = 10;
            this.label7.Text = "Estado:";
            // 
            // lblSaldoDisponible
            // 
            this.lblSaldoDisponible.AutoSize = true;
            this.lblSaldoDisponible.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoDisponible.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblSaldoDisponible.Location = new System.Drawing.Point(600, 120);
            this.lblSaldoDisponible.Name = "lblSaldoDisponible";
            this.lblSaldoDisponible.Size = new System.Drawing.Size(75, 21);
            this.lblSaldoDisponible.TabIndex = 9;
            this.lblSaldoDisponible.Text = "$ 0,000.00";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(450, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(120, 19);
            this.label5.TabIndex = 8;
            this.label5.Text = "Saldo Disponible:";
            // 
            // lblTotalGastado
            // 
            this.lblTotalGastado.AutoSize = true;
            this.lblTotalGastado.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalGastado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.lblTotalGastado.Location = new System.Drawing.Point(600, 80);
            this.lblTotalGastado.Name = "lblTotalGastado";
            this.lblTotalGastado.Size = new System.Drawing.Size(75, 21);
            this.lblTotalGastado.TabIndex = 7;
            this.lblTotalGastado.Text = "$ 0,000.00";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(450, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 19);
            this.label3.TabIndex = 6;
            this.label3.Text = "Total Gastado:";
            // 
            // lblSaldoAjustado
            // 
            this.lblSaldoAjustado.AutoSize = true;
            this.lblSaldoAjustado.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoAjustado.Location = new System.Drawing.Point(200, 120);
            this.lblSaldoAjustado.Name = "lblSaldoAjustado";
            this.lblSaldoAjustado.Size = new System.Drawing.Size(75, 21);
            this.lblSaldoAjustado.TabIndex = 5;
            this.lblSaldoAjustado.Text = "$ 0,000.00";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(50, 120);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(106, 19);
            this.label8.TabIndex = 4;
            this.label8.Text = "Saldo Ajustado:";
            // 
            // lblSaldoInicial
            // 
            this.lblSaldoInicial.AutoSize = true;
            this.lblSaldoInicial.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoInicial.Location = new System.Drawing.Point(200, 80);
            this.lblSaldoInicial.Name = "lblSaldoInicial";
            this.lblSaldoInicial.Size = new System.Drawing.Size(75, 21);
            this.lblSaldoInicial.TabIndex = 3;
            this.lblSaldoInicial.Text = "$ 0,000.00";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(50, 80);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(86, 19);
            this.label6.TabIndex = 2;
            this.label6.Text = "Saldo Inicial:";
            // 
            // lblMesActual
            // 
            this.lblMesActual.AutoSize = true;
            this.lblMesActual.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMesActual.Location = new System.Drawing.Point(200, 40);
            this.lblMesActual.Name = "lblMesActual";
            this.lblMesActual.Size = new System.Drawing.Size(104, 21);
            this.lblMesActual.TabIndex = 1;
            this.lblMesActual.Text = "Mes y Año...";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(50, 40);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 19);
            this.label4.TabIndex = 0;
            this.label4.Text = "Mes Actual:";
            // 
            // groupBoxAgregarSaldo
            // 
            this.groupBoxAgregarSaldo.Controls.Add(this.btnAgregarSaldo);
            this.groupBoxAgregarSaldo.Controls.Add(this.numNuevoSaldo);
            this.groupBoxAgregarSaldo.Controls.Add(this.label2);
            this.groupBoxAgregarSaldo.Controls.Add(this.label1);
            this.groupBoxAgregarSaldo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxAgregarSaldo.Location = new System.Drawing.Point(23, 340);
            this.groupBoxAgregarSaldo.Name = "groupBoxAgregarSaldo";
            this.groupBoxAgregarSaldo.Size = new System.Drawing.Size(854, 100);
            this.groupBoxAgregarSaldo.TabIndex = 0;
            this.groupBoxAgregarSaldo.TabStop = false;
            this.groupBoxAgregarSaldo.Text = "Agregar Saldo al Mes Actual";
            // 
            // btnAgregarSaldo
            // 
            this.btnAgregarSaldo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnAgregarSaldo.FlatAppearance.BorderSize = 0;
            this.btnAgregarSaldo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarSaldo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarSaldo.ForeColor = System.Drawing.Color.White;
            this.btnAgregarSaldo.Location = new System.Drawing.Point(350, 50);
            this.btnAgregarSaldo.Name = "btnAgregarSaldo";
            this.btnAgregarSaldo.Size = new System.Drawing.Size(150, 35);
            this.btnAgregarSaldo.TabIndex = 3;
            this.btnAgregarSaldo.Text = "AGREGAR SALDO";
            this.btnAgregarSaldo.UseVisualStyleBackColor = false;
            this.btnAgregarSaldo.Click += new System.EventHandler(this.btnAgregarSaldo_Click);
            // 
            // numNuevoSaldo
            // 
            this.numNuevoSaldo.DecimalPlaces = 2;
            this.numNuevoSaldo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numNuevoSaldo.Location = new System.Drawing.Point(200, 50);
            this.numNuevoSaldo.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numNuevoSaldo.Name = "numNuevoSaldo";
            this.numNuevoSaldo.Size = new System.Drawing.Size(120, 29);
            this.numNuevoSaldo.TabIndex = 2;
            this.numNuevoSaldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(50, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Monto a Agregar ($):";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label1.Location = new System.Drawing.Point(50, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(400, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Use esta opción para agregar más saldo al mes actual si se ha agotado el presupuesto.";
            // 
            // frmAdministrarMeses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 700);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAdministrarMeses";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administración de Meses - Caja Chica";
            this.Load += new System.EventHandler(this.frmAdministrarMeses_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContenido.ResumeLayout(false);
            this.groupBoxAcciones.ResumeLayout(false);
            this.groupBoxMesActual.ResumeLayout(false);
            this.groupBoxMesActual.PerformLayout();
            this.groupBoxAgregarSaldo.ResumeLayout(false);
            this.groupBoxAgregarSaldo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNuevoSaldo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelContenido;
        private System.Windows.Forms.GroupBox groupBoxAgregarSaldo;
        private System.Windows.Forms.Button btnAgregarSaldo;
        private System.Windows.Forms.NumericUpDown numNuevoSaldo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxMesActual;
        private System.Windows.Forms.Label lblMesActual;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblSaldoInicial;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblSaldoAjustado;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblTotalGastado;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSaldoDisponible;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBoxAcciones;
        private System.Windows.Forms.Button btnCerrarMes;
        private System.Windows.Forms.Button btnAbrirNuevoMes;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnCerrar;
    }
}