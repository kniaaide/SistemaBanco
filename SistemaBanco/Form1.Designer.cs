using System.Drawing;
using System.Windows.Forms;

namespace SistemaBanco
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabCrear = new System.Windows.Forms.TabPage();
            this.tabOperaciones = new System.Windows.Forms.TabPage();
            this.tabClase = new System.Windows.Forms.TabPage();

            this.lblTituloCrear = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblSaldoInicial = new System.Windows.Forms.Label();
            this.txtSaldoInicial = new System.Windows.Forms.TextBox();
            this.btnCrear = new System.Windows.Forms.Button();
            this.lblInfoCuenta = new System.Windows.Forms.Label();

            this.lblTituloOp = new System.Windows.Forms.Label();
            this.lblMonto = new System.Windows.Forms.Label();
            this.txtMonto = new System.Windows.Forms.TextBox();
            this.btnDepositar = new System.Windows.Forms.Button();
            this.lblConcepto = new System.Windows.Forms.Label();
            this.txtConcepto = new System.Windows.Forms.TextBox();
            this.btnDepositarConcepto = new System.Windows.Forms.Button();
            this.btnRetirar = new System.Windows.Forms.Button();
            this.lblAnios = new System.Windows.Forms.Label();
            this.txtAnios = new System.Windows.Forms.TextBox();
            this.btnInteres = new System.Windows.Forms.Button();
            this.lblHistorial = new System.Windows.Forms.Label();
            this.rtbHistorial = new System.Windows.Forms.RichTextBox();

            this.lblTituloClase = new System.Windows.Forms.Label();
            this.btnTotalCuentas = new System.Windows.Forms.Button();
            this.btnTotalConTasa = new System.Windows.Forms.Button();
            this.lblEstatica = new System.Windows.Forms.Label();
            this.rtbResumen = new System.Windows.Forms.RichTextBox();

            this.tabControl1.SuspendLayout();
            this.tabCrear.SuspendLayout();
            this.tabOperaciones.SuspendLayout();
            this.tabClase.SuspendLayout();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabCrear);
            this.tabControl1.Controls.Add(this.tabOperaciones);
            this.tabControl1.Controls.Add(this.tabClase);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(700, 520);
            this.tabControl1.TabIndex = 0;

            // ── tabCrear ─────────────────────────────────────────

            this.tabCrear.Controls.Add(this.lblInfoCuenta);
            this.tabCrear.Controls.Add(this.btnCrear);
            this.tabCrear.Controls.Add(this.txtSaldoInicial);
            this.tabCrear.Controls.Add(this.lblSaldoInicial);
            this.tabCrear.Controls.Add(this.txtNombre);
            this.tabCrear.Controls.Add(this.lblNombre);
            this.tabCrear.Controls.Add(this.lblTituloCrear);
            this.tabCrear.Location = new System.Drawing.Point(4, 26);
            this.tabCrear.Name = "tabCrear";
            this.tabCrear.Size = new System.Drawing.Size(692, 490);
            this.tabCrear.TabIndex = 0;
            this.tabCrear.Text = "1 · Crear Cuenta";
            this.tabCrear.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);

            this.lblTituloCrear.AutoSize = true;
            this.lblTituloCrear.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            this.lblTituloCrear.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.lblTituloCrear.Location = new System.Drawing.Point(18, 20);
            this.lblTituloCrear.Name = "lblTituloCrear";
            this.lblTituloCrear.Text = "Crear una Cuenta Bancaria";

            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.lblNombre.Location = new System.Drawing.Point(18, 80);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Text = "Titular:";

            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.txtNombre.Location = new System.Drawing.Point(130, 77);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(220, 26);
            this.txtNombre.TabIndex = 0;

            this.lblSaldoInicial.AutoSize = true;
            this.lblSaldoInicial.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.lblSaldoInicial.Location = new System.Drawing.Point(18, 120);
            this.lblSaldoInicial.Name = "lblSaldoInicial";
            this.lblSaldoInicial.Text = "Saldo inicial ($):";

            this.txtSaldoInicial.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.txtSaldoInicial.Location = new System.Drawing.Point(130, 117);
            this.txtSaldoInicial.Name = "txtSaldoInicial";
            this.txtSaldoInicial.Size = new System.Drawing.Size(120, 26);
            this.txtSaldoInicial.TabIndex = 1;
            this.txtSaldoInicial.Text = "1000";

            this.btnCrear.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnCrear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCrear.FlatAppearance.BorderSize = 0;
            this.btnCrear.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.btnCrear.ForeColor = System.Drawing.Color.White;
            this.btnCrear.Location = new System.Drawing.Point(18, 160);
            this.btnCrear.Name = "btnCrear";
            this.btnCrear.Size = new System.Drawing.Size(150, 36);
            this.btnCrear.TabIndex = 2;
            this.btnCrear.Text = "Crear Cuenta";
            this.btnCrear.UseVisualStyleBackColor = false;
            this.btnCrear.Click += new System.EventHandler(this.btnCrear_Click);

            this.lblInfoCuenta.BackColor = System.Drawing.Color.FromArgb(220, 230, 255);
            this.lblInfoCuenta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblInfoCuenta.Font = new System.Drawing.Font("Consolas", 10f);
            this.lblInfoCuenta.Location = new System.Drawing.Point(18, 215);
            this.lblInfoCuenta.Name = "lblInfoCuenta";
            this.lblInfoCuenta.Padding = new System.Windows.Forms.Padding(8);
            this.lblInfoCuenta.Size = new System.Drawing.Size(640, 120);
            this.lblInfoCuenta.TabIndex = 3;
            this.lblInfoCuenta.Text = "(Aun no se ha creado ninguna cuenta)";

            // ── tabOperaciones ───────────────────────────────────

            this.tabOperaciones.Controls.Add(this.rtbHistorial);
            this.tabOperaciones.Controls.Add(this.lblHistorial);
            this.tabOperaciones.Controls.Add(this.btnInteres);
            this.tabOperaciones.Controls.Add(this.txtAnios);
            this.tabOperaciones.Controls.Add(this.lblAnios);
            this.tabOperaciones.Controls.Add(this.btnRetirar);
            this.tabOperaciones.Controls.Add(this.btnDepositarConcepto);
            this.tabOperaciones.Controls.Add(this.txtConcepto);
            this.tabOperaciones.Controls.Add(this.lblConcepto);
            this.tabOperaciones.Controls.Add(this.btnDepositar);
            this.tabOperaciones.Controls.Add(this.txtMonto);
            this.tabOperaciones.Controls.Add(this.lblMonto);
            this.tabOperaciones.Controls.Add(this.lblTituloOp);
            this.tabOperaciones.Location = new System.Drawing.Point(4, 26);
            this.tabOperaciones.Name = "tabOperaciones";
            this.tabOperaciones.Size = new System.Drawing.Size(692, 490);
            this.tabOperaciones.TabIndex = 1;
            this.tabOperaciones.Text = "2 · Operaciones";
            this.tabOperaciones.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);

            this.lblTituloOp.AutoSize = true;
            this.lblTituloOp.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            this.lblTituloOp.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.lblTituloOp.Location = new System.Drawing.Point(18, 20);
            this.lblTituloOp.Name = "lblTituloOp";
            this.lblTituloOp.Text = "Depositos · Retiros · Interes";

            this.lblMonto.AutoSize = true;
            this.lblMonto.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.lblMonto.Location = new System.Drawing.Point(18, 75);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Text = "Monto ($):";

            this.txtMonto.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.txtMonto.Location = new System.Drawing.Point(120, 72);
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.Size = new System.Drawing.Size(100, 26);
            this.txtMonto.TabIndex = 0;
            this.txtMonto.Text = "200";

            this.btnDepositar.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnDepositar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDepositar.FlatAppearance.BorderSize = 0;
            this.btnDepositar.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnDepositar.ForeColor = System.Drawing.Color.White;
            this.btnDepositar.Location = new System.Drawing.Point(18, 110);
            this.btnDepositar.Name = "btnDepositar";
            this.btnDepositar.Size = new System.Drawing.Size(160, 34);
            this.btnDepositar.TabIndex = 1;
            this.btnDepositar.Text = "Depositar (valor)";
            this.btnDepositar.UseVisualStyleBackColor = false;
            this.btnDepositar.Click += new System.EventHandler(this.btnDepositar_Click);

            this.lblConcepto.AutoSize = true;
            this.lblConcepto.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.lblConcepto.Location = new System.Drawing.Point(18, 160);
            this.lblConcepto.Name = "lblConcepto";
            this.lblConcepto.Text = "Concepto:";

            this.txtConcepto.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.txtConcepto.Location = new System.Drawing.Point(120, 157);
            this.txtConcepto.Name = "txtConcepto";
            this.txtConcepto.Size = new System.Drawing.Size(160, 26);
            this.txtConcepto.TabIndex = 2;
            this.txtConcepto.Text = "Nomina";

            this.btnDepositarConcepto.BackColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.btnDepositarConcepto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDepositarConcepto.FlatAppearance.BorderSize = 0;
            this.btnDepositarConcepto.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnDepositarConcepto.ForeColor = System.Drawing.Color.White;
            this.btnDepositarConcepto.Location = new System.Drawing.Point(18, 195);
            this.btnDepositarConcepto.Name = "btnDepositarConcepto";
            this.btnDepositarConcepto.Size = new System.Drawing.Size(270, 34);
            this.btnDepositarConcepto.TabIndex = 3;
            this.btnDepositarConcepto.Text = "Depositar + Concepto (sobrecarga)";
            this.btnDepositarConcepto.UseVisualStyleBackColor = false;
            this.btnDepositarConcepto.Click += new System.EventHandler(this.btnDepositarConcepto_Click);

            this.btnRetirar.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnRetirar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetirar.FlatAppearance.BorderSize = 0;
            this.btnRetirar.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnRetirar.ForeColor = System.Drawing.Color.White;
            this.btnRetirar.Location = new System.Drawing.Point(18, 241);
            this.btnRetirar.Name = "btnRetirar";
            this.btnRetirar.Size = new System.Drawing.Size(160, 34);
            this.btnRetirar.TabIndex = 4;
            this.btnRetirar.Text = "Retirar (ref)";
            this.btnRetirar.UseVisualStyleBackColor = false;
            this.btnRetirar.Click += new System.EventHandler(this.btnRetirar_Click);

            this.lblAnios.AutoSize = true;
            this.lblAnios.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.lblAnios.Location = new System.Drawing.Point(18, 292);
            this.lblAnios.Name = "lblAnios";
            this.lblAnios.Text = "Anos:";

            this.txtAnios.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.txtAnios.Location = new System.Drawing.Point(80, 289);
            this.txtAnios.Name = "txtAnios";
            this.txtAnios.Size = new System.Drawing.Size(50, 26);
            this.txtAnios.TabIndex = 5;
            this.txtAnios.Text = "3";

            this.btnInteres.BackColor = System.Drawing.Color.FromArgb(109, 40, 217);
            this.btnInteres.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInteres.FlatAppearance.BorderSize = 0;
            this.btnInteres.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnInteres.ForeColor = System.Drawing.Color.White;
            this.btnInteres.Location = new System.Drawing.Point(145, 287);
            this.btnInteres.Name = "btnInteres";
            this.btnInteres.Size = new System.Drawing.Size(200, 34);
            this.btnInteres.TabIndex = 6;
            this.btnInteres.Text = "Calcular Interes (out)";
            this.btnInteres.UseVisualStyleBackColor = false;
            this.btnInteres.Click += new System.EventHandler(this.btnInteres_Click);

            this.lblHistorial.AutoSize = true;
            this.lblHistorial.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.lblHistorial.Location = new System.Drawing.Point(18, 335);
            this.lblHistorial.Name = "lblHistorial";
            this.lblHistorial.Text = "Historial de movimientos:";

            this.rtbHistorial.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.rtbHistorial.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbHistorial.Font = new System.Drawing.Font("Consolas", 9f);
            this.rtbHistorial.ForeColor = System.Drawing.Color.FromArgb(134, 239, 172);
            this.rtbHistorial.Location = new System.Drawing.Point(18, 358);
            this.rtbHistorial.Name = "rtbHistorial";
            this.rtbHistorial.ReadOnly = true;
            this.rtbHistorial.Size = new System.Drawing.Size(640, 105);
            this.rtbHistorial.TabIndex = 7;
            this.rtbHistorial.Text = "";

            // ── tabClase ─────────────────────────────────────────

            this.tabClase.Controls.Add(this.rtbResumen);
            this.tabClase.Controls.Add(this.lblEstatica);
            this.tabClase.Controls.Add(this.btnTotalConTasa);
            this.tabClase.Controls.Add(this.btnTotalCuentas);
            this.tabClase.Controls.Add(this.lblTituloClase);
            this.tabClase.Location = new System.Drawing.Point(4, 26);
            this.tabClase.Name = "tabClase";
            this.tabClase.Size = new System.Drawing.Size(692, 490);
            this.tabClase.TabIndex = 2;
            this.tabClase.Text = "3 · Metodos de Clase";
            this.tabClase.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);

            this.lblTituloClase.AutoSize = true;
            this.lblTituloClase.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            this.lblTituloClase.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.lblTituloClase.Location = new System.Drawing.Point(18, 20);
            this.lblTituloClase.Name = "lblTituloClase";
            this.lblTituloClase.Text = "Metodos Estaticos (de Clase)";

            this.btnTotalCuentas.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTotalCuentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTotalCuentas.FlatAppearance.BorderSize = 0;
            this.btnTotalCuentas.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnTotalCuentas.ForeColor = System.Drawing.Color.White;
            this.btnTotalCuentas.Location = new System.Drawing.Point(18, 80);
            this.btnTotalCuentas.Name = "btnTotalCuentas";
            this.btnTotalCuentas.Size = new System.Drawing.Size(230, 36);
            this.btnTotalCuentas.TabIndex = 0;
            this.btnTotalCuentas.Text = "ObtenerTotalCuentas()";
            this.btnTotalCuentas.UseVisualStyleBackColor = false;
            this.btnTotalCuentas.Click += new System.EventHandler(this.btnTotalCuentas_Click);

            this.btnTotalConTasa.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnTotalConTasa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTotalConTasa.FlatAppearance.BorderSize = 0;
            this.btnTotalConTasa.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnTotalConTasa.ForeColor = System.Drawing.Color.White;
            this.btnTotalConTasa.Location = new System.Drawing.Point(18, 128);
            this.btnTotalConTasa.Name = "btnTotalConTasa";
            this.btnTotalConTasa.Size = new System.Drawing.Size(340, 36);
            this.btnTotalConTasa.TabIndex = 1;
            this.btnTotalConTasa.Text = "ObtenerTotalCuentas(mostrarTasa) - Sobrecarga";
            this.btnTotalConTasa.UseVisualStyleBackColor = false;
            this.btnTotalConTasa.Click += new System.EventHandler(this.btnTotalConTasa_Click);

            this.lblEstatica.Font = new System.Drawing.Font("Consolas", 11f, System.Drawing.FontStyle.Bold);
            this.lblEstatica.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.lblEstatica.Location = new System.Drawing.Point(18, 182);
            this.lblEstatica.Name = "lblEstatica";
            this.lblEstatica.Size = new System.Drawing.Size(640, 40);
            this.lblEstatica.TabIndex = 2;
            this.lblEstatica.Text = "(Presiona un boton)";

            this.rtbResumen.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.rtbResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbResumen.Font = new System.Drawing.Font("Consolas", 9f);
            this.rtbResumen.Location = new System.Drawing.Point(18, 235);
            this.rtbResumen.Name = "rtbResumen";
            this.rtbResumen.ReadOnly = true;
            this.rtbResumen.Size = new System.Drawing.Size(640, 200);
            this.rtbResumen.TabIndex = 3;
            this.rtbResumen.Text =
                "RESUMEN DE CONCEPTOS CUBIERTOS EN ESTE PROYECTO\r\n" +
                "-------------------------------------------------\r\n" +
                "3.1  Definicion de metodo      -> Depositar(), Retirar(), etc.\r\n" +
                "3.2  Estructura de metodo      -> modificador retorno nombre(params){}\r\n" +
                "3.3  Valor de retorno          -> bool, double, string, void\r\n" +
                "3.4.1 Metodo de clase (static) -> ObtenerTotalCuentas()\r\n" +
                "3.4.2 Metodo de instancia      -> Depositar(), Retirar(), etc.\r\n" +
                "3.5  Ambito y tiempo de vida   -> locales, instancia, estaticas\r\n" +
                "3.6  Paso de parametros        -> valor, ref (Retirar), out (Interes)\r\n" +
                "3.7  Puntero this              -> this.titular, this.saldo\r\n" +
                "3.8  Sobrecarga                -> Depositar() x2, ObtenerTotal() x2\r\n" +
                "3.9  Constructores/Destructor  -> CuentaBancaria(), CuentaBancaria(n,s), ~()";

            // ── Form1 ─────────────────────────────────────────────

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 520);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.MinimumSize = new System.Drawing.Size(716, 558);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Bancario - Metodos en C#";

            this.tabControl1.ResumeLayout(false);
            this.tabCrear.ResumeLayout(false);
            this.tabCrear.PerformLayout();
            this.tabOperaciones.ResumeLayout(false);
            this.tabOperaciones.PerformLayout();
            this.tabClase.ResumeLayout(false);
            this.tabClase.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabCrear;
        private System.Windows.Forms.TabPage tabOperaciones;
        private System.Windows.Forms.TabPage tabClase;

        private System.Windows.Forms.Label lblTituloCrear;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblSaldoInicial;
        private System.Windows.Forms.TextBox txtSaldoInicial;
        private System.Windows.Forms.Button btnCrear;
        private System.Windows.Forms.Label lblInfoCuenta;

        private System.Windows.Forms.Label lblTituloOp;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.TextBox txtMonto;
        private System.Windows.Forms.Button btnDepositar;
        private System.Windows.Forms.Label lblConcepto;
        private System.Windows.Forms.TextBox txtConcepto;
        private System.Windows.Forms.Button btnDepositarConcepto;
        private System.Windows.Forms.Button btnRetirar;
        private System.Windows.Forms.Label lblAnios;
        private System.Windows.Forms.TextBox txtAnios;
        private System.Windows.Forms.Button btnInteres;
        private System.Windows.Forms.Label lblHistorial;
        private System.Windows.Forms.RichTextBox rtbHistorial;

        private System.Windows.Forms.Label lblTituloClase;
        private System.Windows.Forms.Button btnTotalCuentas;
        private System.Windows.Forms.Button btnTotalConTasa;
        private System.Windows.Forms.Label lblEstatica;
        private System.Windows.Forms.RichTextBox rtbResumen;
    }
}