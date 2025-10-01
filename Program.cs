using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
           // Un programa que genere un número aleatorio menor a 10(que no lo muestre) hasta que el usuario
           //intente adivinarlo(indicando si el numero ingresado es mayor o menor al generado), enviar un mensaje,
           //cuando acierte en texto color verde, el fondo cambie de color y se emitia un sonido

            Console.WriteLine("Ingrese el N° de intentos");
            int intentos = int.Parse(Console.ReadLine());
            int contador = 0;
            Random R = new Random();
            int aleatorio = R.Next(1,10);

            do
            {//i++
                Console.WriteLine("Ingrese el N°: ");
                int adivinado = int.Parse(Console.ReadLine());
                if (adivinado == aleatorio)
                {
                    for (int i = 0; i < 5; i++)
                    {

                    
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    Console.WriteLine("Adivinaste!");
                    Console.ResetColor();
                    Console.Beep(1000, 600);
                    Console.Clear();
                    Thread.Sleep(600);
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.WriteLine("Adivinaste!");
                    Console.ResetColor();
                    Console.Beep(1350, 500);
                    Console.Clear();
                    Thread.Sleep(600);
                }
                    break;
                }
                else
                {
                    Console.WriteLine("Vuelve a intentarlo!");
                    if (adivinado < aleatorio)
                    {
                        Console.WriteLine("El N° es mayor");
                    }
                    else
                    {
                        Console.WriteLine("El N° es menor");
                    }
                }
                contador++;
            } while (contador<intentos);
            Console.WriteLine("el numero aleatorio generado es: " + aleatorio);
            Console.WriteLine("el N° de intentos fue: " + contador);
            Console.ReadKey();
        }
    }
}
