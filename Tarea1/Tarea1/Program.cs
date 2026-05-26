// Conversor de temperatura

using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Main()
    {
        int opcion;
        do
        {
            Console.WriteLine("\n Bienvenido/a al Conversor de Temperatura");
            Console.WriteLine("1. Celsius a Fahrenheit");
            Console.WriteLine("2. Fahrenheit a Celsius");
            Console.WriteLine("3. Celsius a Kelvin");
            Console.WriteLine("4. Salir");
            Console.Write("Selecciona una opcion");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Temperatura °C a convertir °F: ");
                    double celsius = double.Parse(Console.ReadLine());
                    CaF(celsius);
                    break;
                case 2:
                    Console.Write("Temperatura ºF a convertir ºC: ");
                    double farenheit = double.Parse(Console.ReadLine());
                    FaC(farenheit);
                    break;
                case 3:
                    Console.Write("Temperatura ºC a convertir ºK: ");
                    double kelvin = double.Parse(Console.ReadLine());
                    CaK(kelvin);
                    break;
                case 4:
                    Console.WriteLine("Gracias por usar el conversor");
                    break;
                default:
                    Console.WriteLine("Opcion invalida");
                    break;
            }

        } while (opcion != 4);
    } // Cierre Main
    public static void CaF(double celsius)
    {
        double fahrenheit = (celsius * 9 / 5) + 32;
        Console.WriteLine($"{celsius:F2} °C = {fahrenheit:F2} °F");
    }
    public static void FaC(double fahrenheit)
    {
        double celsius = (fahrenheit - 32) * 5 / 9; 
        Console.WriteLine($"{fahrenheit:F2} °F = {celsius:F2} °C");
    }
    public static void CaK(double celsius)
    {
        double kelvin = (celsius + 273.15);
        Console.WriteLine($"{celsius:F2} °C = {kelvin:F2} °K");
    }
}

