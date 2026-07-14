using System;
using System.Collections.Generic;
using System.IO;

namespace GestionBiblioteca
{
    public class Libro
    {
        private static string RutaLibros = "Libros.txt";
        private static List<Libro> ListaLibros = new List<Libro>();

        // Atributos
        public int IdLibro { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Editorial { get; set; }
        public int AñoPublicacion { get; set; }
        public string Genero { get; set; }
        public long ISBN { get; set; }

        // Constructor
        public Libro(int id, string titulo, string autor, string editorial,
                     int año, string genero, long isbn)
        {
            IdLibro = id;
            Titulo = titulo;
            Autor = autor;
            Editorial = editorial;
            AñoPublicacion = año;
            Genero = genero;
            ISBN = isbn;
        }

        // Constructor vacío
        public Libro() {}

        public override string ToString()
        {
            return $"{IdLibro} | {Titulo} | {Autor} | {Editorial} | {AñoPublicacion} | {Genero} | {ISBN}";
        }

        // ==========================================================
        // =============== METODOS PRINCIPALES ======================
        // ==========================================================

        public void GestionarLibros()
        {
            CargarDesdeArchivo();

            int opcion;
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("============== GESTIÓN DE LIBROS ==============");
                Console.WriteLine("1 - Registrar libro");
                Console.WriteLine("2 - Mostrar lista de libros");
                Console.WriteLine("3 - Editar libro");
                Console.WriteLine("4 - Eliminar libro");
                Console.WriteLine("0 - Salir");
                Console.WriteLine("===============================================");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción inválida."); 
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        InsertarLibro();
                        break;

                    case 2:
                        MostrarLista();
                        break;

                    case 3:
                        Console.Write("ID del libro a editar: ");
                        if (int.TryParse(Console.ReadLine(), out int idEditar))
                            ActualizarLibro(idEditar);
                        break;

                    case 4:
                        Console.Write("ID del libro a eliminar: ");
                        if (int.TryParse(Console.ReadLine(), out int idEliminar))
                            EliminarLibro(idEliminar);
                        break;

                    case 0:
                        continuar = false;
                        break;

                    default:
                        Console.WriteLine("Opción no válida");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // ==========================================================
        // =============== FUNCIONES CRUD ===========================
        // ==========================================================
        
        //estos tienen que ir aparte 

        public void InsertarLibro()
        {
            Console.Clear();
            Console.WriteLine("======== REGISTRAR LIBRO ========");

            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Título: ");
            string titulo = Console.ReadLine();

            Console.Write("Autor: ");
            string autor = Console.ReadLine();

            Console.Write("Editorial: ");
            string editorial = Console.ReadLine();

            Console.Write("Año de publicación: ");
            int año = int.Parse(Console.ReadLine());

            Console.Write("Género: ");
            string genero = Console.ReadLine();

            Console.Write("ISBN: ");
            long isbn = long.Parse(Console.ReadLine());

            Libro nuevo = new Libro(id, titulo, autor, editorial, año, genero, isbn);
            ListaLibros.Add(nuevo);

            GuardarArchivo();
            Console.WriteLine("\nLibro registrado exitosamente!");
            Console.ReadKey();
        }

        public void MostrarLista()
        {
            Console.Clear();
            Console.WriteLine("============== LISTA DE LIBROS ==============");

            foreach (var libro in ListaLibros)
                Console.WriteLine(libro);

            Console.ReadKey();
        }

        public void ActualizarLibro(int id)
        {
            CargarDesdeArchivo();

            Libro libro = ListaLibros.Find(l => l.IdLibro == id);

            if (libro == null)
            {
                Console.WriteLine("Libro no encontrado.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Editando libro existente...");
            Console.Write("Nuevo título: ");
            libro.Titulo = Console.ReadLine();

            Console.Write("Nuevo autor: ");
            libro.Autor = Console.ReadLine();

            Console.Write("Nueva editorial: ");
            libro.Editorial = Console.ReadLine();

            Console.Write("Nuevo año: ");
            libro.AñoPublicacion = int.Parse(Console.ReadLine());

            Console.Write("Nuevo género: ");
            libro.Genero = Console.ReadLine();

            Console.Write("Nuevo ISBN: ");
            libro.ISBN = long.Parse(Console.ReadLine());

            GuardarArchivo();
            Console.WriteLine("Libro actualizado correctamente!");
            Console.ReadKey();
        }

        public void EliminarLibro(int id)
        {
            Libro libro = ListaLibros.Find(l => l.IdLibro == id);

            if (libro == null)
            {
                Console.WriteLine("Libro no encontrado.");
                Console.ReadKey();
                return;
            }

            ListaLibros.Remove(libro);
            GuardarArchivo();

            Console.WriteLine("Libro eliminado correctamente!");
            Console.ReadKey();
        }

        // ==========================================================
        // =============== MÉTODOS DE ARCHIVO =======================
        // ==========================================================

        public void GuardarArchivo()
        {
            using (StreamWriter sw = new StreamWriter(RutaLibros, false))
            {
                foreach (var libro in ListaLibros)
                    sw.WriteLine($"{libro.IdLibro}|{libro.Titulo}|{libro.Autor}|{libro.Editorial}|{libro.AñoPublicacion}|{libro.Genero}|{libro.ISBN}");
            }
        }

        public void CargarDesdeArchivo()
        {
            ListaLibros.Clear();

            if (!File.Exists(RutaLibros))
                return;

            string[] lineas = File.ReadAllLines(RutaLibros);

            foreach (string linea in lineas)
            {
                string[] p = linea.Split('|');
                Libro libro = new Libro(
                    int.Parse(p[0]),
                    p[1],
                    p[2],
                    p[3],
                    int.Parse(p[4]),
                    p[5],
                    long.Parse(p[6])
                );
                ListaLibros.Add(libro);
            }
        }
    }
}
