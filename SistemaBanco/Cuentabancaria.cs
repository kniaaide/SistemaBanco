using System;
using System.Collections.Generic;

namespace SistemaBanco
{
    public class Cuentabancaria
    {
        private string titular;
        private double saldo;
        private List<string> historial;
        private static int totalCuentas = 0;
        private static double tasaInteres = 0.05;

        public Cuentabancaria()
        {
            this.titular = "Sin nombre";
            this.saldo = 0.0;
            this.historial = new List<string>();
            totalCuentas++;
            RegistrarMovimiento("Cuenta creada sin parametros.");
        }

        public Cuentabancaria(string titular, double saldoInicial)
        {
            this.titular = titular;
            this.saldo = saldoInicial;
            this.historial = new List<string>();
            totalCuentas++;
            RegistrarMovimiento("Cuenta creada para " + titular + " con saldo inicial $" + saldoInicial.ToString("F2"));
        }

        ~Cuentabancaria()
        {
            totalCuentas--;
        }

        public bool Depositar(double monto)
        {
            bool resultado;
            if (monto <= 0)
            {
                resultado = false;
            }
            else
            {
                this.saldo += monto;
                RegistrarMovimiento("Deposito: +$" + monto.ToString("F2") + " | Saldo: $" + saldo.ToString("F2"));
                resultado = true;
            }
            return resultado;
        }

        public bool Depositar(double monto, string descripcion)
        {
            bool ok = Depositar(monto);
            if (ok)
                RegistrarMovimiento("  Concepto: " + descripcion);
            return ok;
        }

        public double Retirar(double monto, ref string mensaje)
        {
            if (monto <= 0)
            {
                mensaje = "El monto debe ser positivo.";
                return -1;
            }
            if (monto > this.saldo)
            {
                mensaje = "Saldo insuficiente.";
                return -1;
            }
            this.saldo -= monto;
            mensaje = "Retiro exitoso.";
            RegistrarMovimiento("Retiro: -$" + monto.ToString("F2") + " | Saldo: $" + saldo.ToString("F2"));
            return monto;
        }

        public void CalcularInteres(int anios, out double interes, out double saldoFinal)
        {
            interes = this.saldo * tasaInteres * anios;
            saldoFinal = this.saldo + interes;
        }

        private void RegistrarMovimiento(string texto)
        {
            historial.Add("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + texto);
        }

        public static int ObtenerTotalCuentas()
        {
            return totalCuentas;
        }

        public static string ObtenerTotalCuentas(bool mostrarTasa)
        {
            string info = "Cuentas activas: " + totalCuentas;
            if (mostrarTasa)
                info += "  |  Tasa de interes: " + (tasaInteres * 100) + "%";
            return info;
        }

        public string Titular
        {
            get { return this.titular; }
        }

        public double Saldo
        {
            get { return this.saldo; }
        }

        public List<string> Historial
        {
            get { return historial; }
        }
    }
}