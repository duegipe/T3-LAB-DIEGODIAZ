using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Libreria libreria = new Libreria();
            int opcion = 0;

            do
            {
                Console.WriteLine("=========================");
                Console.WriteLine("===   MENÚ LIBRERÍA   ===");
                Console.WriteLine("===1. Registrar libro ===");
                Console.WriteLine("===2. Mostrar libros  ===");
                Console.WriteLine("===3. Modificar libro ===");
                Console.WriteLine("===4. Eliminar libro  ===");
                Console.WriteLine("===5. Salir           ===");
                Console.WriteLine("=========================");
                Console.Write("Elige una opción: ");
                opcion = int.Parse(Console.ReadLine());
                Console.WriteLine();

                if (opcion == 1)
                {
                    libreria.Registrar();
                }
                else if (opcion == 2)
                {
                    libreria.Mostrar();
                }
                else if (opcion == 3)
                {
                    libreria.Modificar();
                }
                else if (opcion == 4)
                {
                    libreria.Eliminar();
                }

            } while (opcion != 5);

            Console.WriteLine("Programa finalizado,gracias estimado usuario:)");
        }
    }
}
