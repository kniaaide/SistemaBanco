using System;
using System.Windows.Forms;

namespace SistemaBanco
{
    public partial class Form1 : Form
    {
        private Cuentabancaria cuenta = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Escribe el nombre del titular.", "Aviso");
                return;
            }

            double saldoInicial;
            if (!double.TryParse(txtSaldoInicial.Text, out saldoInicial))
            {
                MessageBox.Show("Saldo inicial invalido.", "Aviso");
                return;
            }

            cuenta = new Cuentabancaria(nombre, saldoInicial);

            lblInfoCuenta.Text =
                "Cuenta creada exitosamente\r\n" +
                "Titular : " + cuenta.Titular + "\r\n" +
                "Saldo   : $" + cuenta.Saldo.ToString("F2") + "\r\n" +
                "Cuentas en total: " + Cuentabancaria.ObtenerTotalCuentas();

            ActualizarHistorial();
        }

        private void btnDepositar_Click(object sender, EventArgs e)
        {
            if (!ValidarCuenta()) return;

            double monto;
            if (!double.TryParse(txtMonto.Text, out monto))
            {
                MessageBox.Show("Monto invalido.", "Aviso");
                return;
            }

            bool ok = cuenta.Depositar(monto);
            MessageBox.Show(ok
                ? "Deposito de $" + monto.ToString("F2") + " realizado. Saldo: $" + cuenta.Saldo.ToString("F2")
                : "Monto invalido.", "Resultado");
            ActualizarHistorial();
        }

        private void btnDepositarConcepto_Click(object sender, EventArgs e)
        {
            if (!ValidarCuenta()) return;

            double monto;
            if (!double.TryParse(txtMonto.Text, out monto))
            {
                MessageBox.Show("Monto invalido.", "Aviso");
                return;
            }

            bool ok = cuenta.Depositar(monto, txtConcepto.Text);
            MessageBox.Show(ok
                ? "Deposito con concepto de $" + monto.ToString("F2") + " realizado."
                : "Monto invalido.", "Resultado");
            ActualizarHistorial();
        }

        private void btnRetirar_Click(object sender, EventArgs e)
        {
            if (!ValidarCuenta()) return;

            double monto;
            if (!double.TryParse(txtMonto.Text, out monto))
            {
                MessageBox.Show("Monto invalido.", "Aviso");
                return;
            }

            string mensaje = "";
            double retirado = cuenta.Retirar(monto, ref mensaje);
            MessageBox.Show(retirado > 0
                ? mensaje + " Retirado: $" + retirado.ToString("F2") + ". Saldo: $" + cuenta.Saldo.ToString("F2")
                : mensaje, "Resultado");
            ActualizarHistorial();
        }

        private void btnInteres_Click(object sender, EventArgs e)
        {
            if (!ValidarCuenta()) return;

            int anios;
            if (!int.TryParse(txtAnios.Text, out anios) || anios <= 0)
            {
                MessageBox.Show("Años invalido.", "Aviso");
                return;
            }

            double interes;
            double saldoFinal;
            cuenta.CalcularInteres(anios, out interes, out saldoFinal);
            MessageBox.Show("En " + anios + " anio(s): Interes = $" + interes.ToString("F2") + " -> Saldo final = $" + saldoFinal.ToString("F2"), "Resultado");
        }

        private void btnTotalCuentas_Click(object sender, EventArgs e)
        {
            lblEstatica.Text = "Cuentas activas: " + Cuentabancaria.ObtenerTotalCuentas();
        }

        private void btnTotalConTasa_Click(object sender, EventArgs e)
        {
            lblEstatica.Text = Cuentabancaria.ObtenerTotalCuentas(true);
        }

        private bool ValidarCuenta()
        {
            if (cuenta == null)
            {
                MessageBox.Show("Primero crea una cuenta en la pestana 1.", "Aviso");
                tabControl1.SelectedIndex = 0;
                return false;
            }
            return true;
        }

        private void ActualizarHistorial()
        {
            if (cuenta == null) return;
            rtbHistorial.Clear();
            foreach (string linea in cuenta.Historial)
                rtbHistorial.AppendText(linea + "\n");
        }
    }
}