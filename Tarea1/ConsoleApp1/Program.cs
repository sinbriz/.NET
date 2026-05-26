// Gestión de Calificaciones
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
class Program
{
    static void Main()
    {
        string nombre;
        int opcion;
        do
        {
            Console.WriteLine("\n Bienvenido/a al Sistema de Gestión de Calificaciones");
            Console.WriteLine("1. Ingresar estudiante y sus calificaciones");
            Console.WriteLine("2. Lista de estudiantes y sus promedios");
            Console.WriteLine("3. Estudiante con el promedio más alto");
            Console.WriteLine("4. Estudiante con el promedio más bajo");
            Console.WriteLine("5. Salir");
            Console.Write("Selecciona una opcion");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Nombre del estudiante: ");
                    nombre = Console.ReadLine();

                    Console.Write("¿Cuántas calificaciones vas a ingresar?: ");
                    int cantidad = int.Parse(Console.ReadLine());

                    EyC(cantidad);
                    break;
                case 2:
                    Console.WriteLine("\n ----- Estudiantes y Promedio: ----- ");
                    break;
                case 3:
                    Console.Write("Estudiante con el promedio más alto: ");
                    double kelvin = double.Parse(Console.ReadLine());
                    CaK(kelvin);
                    break;
                case 4:
                    Console.WriteLine("Estudiante con el promedio más bajo: ");
                    break;
                case 5:
                    Console.WriteLine("Gracias por usar el sistema de gestión de calificaciones");
                    break;
                default:
                    Console.WriteLine("Opcion invalida");
                    break;
            }

        } while (opcion != 5);
    } // Cierre Main
    public static void EyC(int cantidad)
    {

        double suma = 0;

        for (int i = 1; i <= cantidad; i++)
        {
            Console.Write($"Ingresa la calificación {i}: ");
            double calificacion = double.Parse(Console.ReadLine());
            suma += calificacion;
        }

        double promedio = suma / cantidad;
        Console.WriteLine($"\nEl promedio es: {promedio:F2}");
    }
    public static void EyP(string nombre, double promedio)
    {
        Console.WriteLine($"Nombres: {nombre}");
        Console.WriteLine($"\nEl promedio es: {promedio:F2}");
    }
    public static void EA(string nombre, double promedio)
    {
        if (promedio > )
        {
            Console.WriteLine($"Nombres: {nombre}");
            Console.WriteLine($"\nEl promedio es: {promedio:F2}");
            Console.WriteLine("Número de estudiantes: " + estudiantes);
            dordenar_por_prioridad(self):
    # Ordena la lista por prioridad médica usando Bubble Sort.
    # Entre mayor es el número menor la prioridad (1=Critico, 2=Urgente, 3=Estable)
        if not self.cabeza or not self.cabeza.siguiente:
            return
# Revisa si ya hubo intercambio entre los valores
        cambiado = True
        while cambiado:
            cambiado = False
            actual = self.cabeza

            while actual.siguiente:
                p1 = actual.paciente
                p2 = actual.siguiente.paciente
        #Si no hubo intercambio y es necesario, lo hace al verficar que los estados con mayor valor(3 o 2) estén antes del 1
                if p1.estado > p2.estado:
                    actual.paciente, actual.siguiente.paciente = p2, p1
                    cambiado = True

                actual = actual.siguiente

        static void BubbleSort(int[] array)
            {
                if (array == null || array.Length <= 1)
                    return; // Nichts zu sortieren

                int n = array.Length;
                bool swapped;

                // Äußere Schleife für die Durchläufe
                for (int i = 0; i < n - 1; i++)
                {
                    swapped = false;

                    // Innere Schleife für den Vergleich benachbarter Elemente
                    for (int j = 0; j < n - i - 1; j++)
                    {
                        if (array[j] > array[j + 1])
                        {
                            // Tauschen
                            int temp = array[j];
                            array[j] = array[j + 1];
                            array[j + 1] = temp;
                            swapped = true;
                        }
                    }

                    // Falls kein Tausch stattgefunden hat, ist das Array sortiert
                    if (!swapped)
                        break;
                }
            }

        }
    }

    public static void EB(string nombre, double promedio)
    {
        Console.WriteLine($"Nombres: {nombre}");
        Console.WriteLine($"\nEl promedio es: {promedio:F2}");
    }
// 6. Valida que las notas estén entre 0 y 10.
