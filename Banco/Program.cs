using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Banco
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Banco - Gestión de Cuenta ===");
            // Crear cuenta pidiendo datos al usuario
            string titular;
            do
            {
                Console.Write("Nombre del titular: ");
                titular = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(titular));

            double saldoInicial;
            while (true)
            {
                Console.Write("Saldo inicial: ");
                var input = Console.ReadLine();
                if (double.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out saldoInicial) && saldoInicial >= 0)
                    break;
                Console.WriteLine("Saldo no válido. Introduce un número mayor o igual a 0 (usa coma o punto según tu configuración).");
            }

            var cuenta = new CuentaBancaria(titular, saldoInicial);

            bool salir = false;
            while (!salir)
            {
                Console.WriteLine();
                Console.WriteLine("Menú:");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar");
                Console.WriteLine("3. Retirar");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción (1-4): ");

                var opcion = Console.ReadLine();
                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        cuenta.ConsultarSaldo();
                        break;

                    case "2":
                        Console.Write("Monto a depositar: ");
                        var depInput = Console.ReadLine();
                        if (double.TryParse(depInput, NumberStyles.Number, CultureInfo.CurrentCulture, out double montoDep))
                        {
                            cuenta.Depositar(montoDep);
                        }
                        else
                        {
                            Console.WriteLine("Monto inválido.");
                        }
                        break;

                    case "3":
                        Console.Write("Monto a retirar: ");
                        var retInput = Console.ReadLine();
                        if (double.TryParse(retInput, NumberStyles.Number, CultureInfo.CurrentCulture, out double montoRet))
                        {
                            cuenta.Retirar(montoRet);
                        }
                        else
                        {
                            Console.WriteLine("Monto inválido.");
                        }
                        break;

                    case "4":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Introduce 1, 2, 3 o 4.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine();
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                    Console.WriteLine();
                }
            }

            Console.WriteLine("Fin. Presione una tecla para cerrar...");
            Console.ReadKey();
        }
    }
}
   