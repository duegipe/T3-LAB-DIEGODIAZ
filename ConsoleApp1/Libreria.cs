using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Libreria
    {
        string[] libros;
        double[] precios;

        public Libreria()
        {
            libros = new string[0];
            precios = new double[0];
        }

        public void Registrar()
        {
            Console.Write("Ingrese el nombre del libro: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese el precio: ");
            double precio = double.Parse(Console.ReadLine());

            Array.Resize(ref libros, libros.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);

            libros[libros.Length - 1] = nombre;
            precios[precios.Length - 1] = precio;

            Console.WriteLine("Libro registrado correctamente.\n");
        }

        public void Mostrar()
        {
            if (libros.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.\n");
            }
            else
            {
                Console.WriteLine("=== LISTA DE LIBROS ===");
                for (int i = 0; i < libros.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {libros[i]} - S/. {precios[i]}");
                }
                Console.WriteLine();
            }
        }

        public void Modificar()
        {
            Console.Write("Ingrese el nombre del libro a modificar: ");
            string buscar = Console.ReadLine();
            int pos = -1;

            for (int i = 0; i < libros.Length; i++)
            {
                if (libros[i] == buscar)
                {
                    pos = i;
                    break;
                }
            }

            if (pos != -1)
            {
                Console.Write("Nuevo nombre: ");
                libros[pos] = Console.ReadLine();

                Console.Write("Nuevo precio: ");
                precios[pos] = double.Parse(Console.ReadLine());

                Console.WriteLine("Libro modificado correctamente.\n");
            }
            else
            {
                Console.WriteLine("Libro no encontrado.\n");
            }
        }

        public void Eliminar()
        {
            Console.Write("Ingrese el nombre del libro a eliminar: ");
            string eliminar = Console.ReadLine();
            int pos = -1;

            for (int i = 0; i < libros.Length; i++)
            {
                if (libros[i] == eliminar)
                {
                    pos = i;
                    break;
                }
            }

            if (pos != -1)
            {
                string[] nuevosLibros = new string[libros.Length - 1];
                double[] nuevosPrecios = new double[precios.Length - 1];
                int j = 0;

                for (int i = 0; i < libros.Length; i++)
                {
                    if (i != pos)
                    {
                        nuevosLibros[j] = libros[i];
                        nuevosPrecios[j] = precios[i];
                        j++;
                    }
                }

                libros = nuevosLibros;
                precios = nuevosPrecios;

                Console.WriteLine("Libro eliminado correctamente.\n");
            }
            else
            {
                Console.WriteLine("Libro no encontrado.\n");
            }
        }
    }
}
