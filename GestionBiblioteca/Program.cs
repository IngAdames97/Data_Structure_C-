using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Israel Adames (2023-0790) | Estructura de datos Prof: Eduard torres
//Practica Final(Gestion de biblioteca) 24/11/2025
namespace GestionBiblioteca
{
    public class Program
    {
       
       public static void Main(string[] args)
        {
            //cargardesdearchivo();
            
            //variables de control
            int opcion; 
            bool validar = true;

            do
            {
                try
                {
                    //Menu
                    Console.Clear();

                    Console.WriteLine("--------------------------------------------------------------------------------");
                    Console.WriteLine("---------------------------------- GESTION DE BIBLIOTECA -----------------------");
                    Console.WriteLine("--------------------------------------------------------------------------------");

                    Console.WriteLine();

                    Console.WriteLine("1- Gestion de libros");
                    Console.WriteLine("2- Gestion de usuarios");
                    Console.WriteLine("3- Gestion de prestamos");
                    Console.WriteLine("0- Salir del sistema");
                    Console.WriteLine();

                    //Entrada de opcion
                    Console.WriteLine("Inserte una opcion");
                    opcion = int.Parse(Console.ReadLine());

                    //switch que se encarga de las opciones
                    switch (opcion)
                    {
                        case 1:
                            Libro libro = new Libro();
                            libro.GestionarLibros();

                            break;
                           
                        case 2:
                            Usuario user = new Usuario();
                            user.GestionarUsuarios();
                            break;

                        case 3:
                            Prestamo.Gestionar();
                            break;

                        case 0:
                            validar = false;
                            break;

                        default:
                            Console.WriteLine("Opcion no valida");
                            Console.ReadKey();
                            break;
                    }
                }
                catch { Console.WriteLine("opcion invalida"); }

            } while (validar == true);


        }
    }
}
