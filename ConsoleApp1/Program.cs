using System;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ejer3();
            Console.ReadKey(); // realizando detenimiento de consola
        }
        static void Ejer1()
        {
            string nombre, carrera;

            Console.Write("Ingrese su nombre: ");
            nombre = Console.ReadLine();

            Console.Write("Ingrese su carrera: ");
            carrera = Console.ReadLine();

            Console.WriteLine($"\n Hola {nombre}, bienvenido al curso de FA de {carrera}");
        }
        static void Ejer2()
        {
            Console.WriteLine("\"Sean\"");
        }
        static void Ejer3()
        {
            Console.Write("Ingrese x: ");
            int x = int.Parse(Console.ReadLine());

            Console.Write("Ingrese y: ");
            int y = Convert.ToInt32(Console.ReadLine());

            double divi = (double)x / (double)y;

            Console.WriteLine($"\n La suma es: {x +  y}");
            Console.WriteLine($"La resta es: {x - y}");
            Console.WriteLine($"La multiplicacion: {x * y}");
            Console.WriteLine($"La division  {x / y}");

        }
    }
}
