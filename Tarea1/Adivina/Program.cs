// Adivina el número
using System;

class Program
{
    static void Main()
    {
        Random random = new Random();

        int min = 1;
        int max = 100;
        int numeroAl = random.Next(min, max + 1);

        int numero = 0;
        int intentos = 0;

        Console.WriteLine("\n Bienvenido/a al juego ¨Adivina el número¨");

        while (numero != numeroAl)
        {
            Console.WriteLine("Introduce el número que crees que eligió la computadora (Del 1 al 100)");

            if (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.WriteLine("Entrada no válida. Debes escribir un número.");
                continue;
            }

            intentos++;

            if (numero > numeroAl)
            {
                Console.WriteLine("Es menor al que elegiste");
            }
            else if (numero < numeroAl)
            {
                Console.WriteLine("Es mayor al que elegiste");
            }
            else
            {
                Console.WriteLine("Correcto! Adivinaste el número.");
                Console.WriteLine("Número de intentos: " + intentos);
            }
        }
    } 
}