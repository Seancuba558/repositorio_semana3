using System;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ejer2();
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
    }
}
