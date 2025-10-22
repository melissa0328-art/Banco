using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco
{
    public class CuentaBancaria
    {    
        public string Titular { get; }
        public double Saldo { get; private set; }

        public CuentaBancaria(string titular, double saldoInicial)
        {
            if (string.IsNullOrWhiteSpace(titular))
                throw new ArgumentException("El titular no puede estar vacío.", nameof(titular));
            if (saldoInicial < 0)
                throw new ArgumentOutOfRangeException(nameof(saldoInicial), "El saldo inicial no puede ser negativo.");

            Titular = titular;
            Saldo = saldoInicial;
        }

        public void Depositar(double monto)
        {
            if (monto <= 0)
            {
                Console.WriteLine("El monto a depositar debe ser mayor que cero.");
                return;
            }

            Saldo += monto;
            Console.WriteLine("Depósito: {0:C2} | Nuevo saldo: {1:C2}", monto, Saldo);
        }

        public void Retirar(double monto)
        {
            if (monto <= 0)
            {
                Console.WriteLine("El monto a retirar debe ser mayor que cero.");
                return;
            }

            if (monto > Saldo)
            {
                Console.WriteLine("Fondos insuficientes. Saldo actual: {0:C2}", Saldo);
                return;
            }

            Saldo -= monto;
            Console.WriteLine("Retiro: {0:C2} | Nuevo saldo: {1:C2}", monto, Saldo);
        }

        public void ConsultarSaldo()
        {
            Console.WriteLine("Titular: {0} | Saldo actual: {1:C2}", Titular, Saldo);
        }
    }
}

    