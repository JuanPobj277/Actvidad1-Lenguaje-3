using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad1_Consola
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Bienvenidos a UMI/Universidad Coppel");
            Console.WriteLine("----------------------------------");

            
            Console.Write("Ingresa tu Nombre completo: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingresa tu Edad: ");
            string edad = Console.ReadLine();

            Console.Write("Ingresa tu Fecha de Nacimiento (dd/mm/aaaa): ");
            string fechaNacimiento = Console.ReadLine();

            Console.Write("Ingresa la Carrera a la que desea ingresar: ");
            string carrera = Console.ReadLine();

            Console.WriteLine("\n----------------------------------");

            
            Console.WriteLine("Gracias " + nombre + " por formar parte de UMI/Universidad Coppel, Bienvenido a la carrera " + carrera);

          
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}