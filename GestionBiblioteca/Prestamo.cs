using System;
using System.Collections.Generic;
using System.IO;

namespace GestionBiblioteca
{
    public class Prestamo
    {
        //Atributos
        public int IdPrestamo { get; set; }
        public int IdLibro { get; set; }
        public int IdUsuario { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public string Estado { get; set; }
        public string Observaciones { get; set; }

        //Constructores
        public Prestamo() { }

        public Prestamo(int idPrestamo, int idLibro, int idUsuario,
            DateTime fechaPrestamo, DateTime fechaDevolucion,
            string estado, string observaciones)
        {
            IdPrestamo = idPrestamo;
            IdLibro = idLibro;
            IdUsuario = idUsuario;
            FechaPrestamo = fechaPrestamo;
            FechaDevolucion = fechaDevolucion;
            Estado = estado;
            Observaciones = observaciones;
        }

        //Metodo overrride que retorna los datos del prestamo
        public override string ToString()
        {
            return $"{IdPrestamo};{IdLibro};{IdUsuario};{FechaPrestamo};{FechaDevolucion};{Estado};{Observaciones}";
        }

        //archivo y lista
        private static string RUTA = "prestamos.txt";

        public static void Guardar(Prestamo p)
        {
            using (StreamWriter sw = new StreamWriter(RUTA, append: true))
            {
                sw.WriteLine(p.ToString());
            }
        }

        public static List<Prestamo> LeerTodos()
        {
            List<Prestamo> lista = new List<Prestamo>();

            if (!File.Exists(RUTA))
                return lista;

            foreach (var linea in File.ReadAllLines(RUTA))
            {
                var datos = linea.Split(';');
                lista.Add(new Prestamo
                {
                    IdPrestamo = int.Parse(datos[0]),
                    IdLibro = int.Parse(datos[1]),
                    IdUsuario = int.Parse(datos[2]),
                    FechaPrestamo = DateTime.Parse(datos[3]),
                    FechaDevolucion = DateTime.Parse(datos[4]),
                    Estado = datos[5],
                    Observaciones = datos[6]
                });
            }

            return lista;
        }

        public static void GuardarLista(List<Prestamo> lista)
        {
            using (StreamWriter sw = new StreamWriter(RUTA, append: false))
            {
                foreach (var p in lista)
                    sw.WriteLine(p.ToString());
            }
        }

        //==========================
        //METODOS CRUD
        //==========================
        public static void Crear()
        {
            Console.WriteLine("\n--- CREAR PRESTAMO ---");

            Console.Write("ID del préstamo: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("ID del libro: ");
            int idLibro = int.Parse(Console.ReadLine());

            Console.Write("ID del usuario: ");
            int idUsuario = int.Parse(Console.ReadLine());

            Console.Write("Fecha préstamo (yyyy-mm-dd): ");
            DateTime fPrestamo = DateTime.Parse(Console.ReadLine());

            Console.Write("Fecha devolución (yyyy-mm-dd): ");
            DateTime fDevolucion = DateTime.Parse(Console.ReadLine());

            Console.Write("Estado: ");
            string estado = Console.ReadLine();

            Console.Write("Observaciones: ");
            string obs = Console.ReadLine();

            Prestamo nuevo = new Prestamo(id, idLibro, idUsuario, fPrestamo, fDevolucion, estado, obs);
            Guardar(nuevo);

            Console.WriteLine("\n Préstamo guardado correctamente.");
        }

        public static void Listar()
        {
            Console.WriteLine("\n--- LISTADO DE PRESTAMOS ---");

            var lista = LeerTodos();

            if (lista.Count == 0)
            {
                Console.WriteLine("No hay registros.");
                return;
            }

            foreach (var p in lista)
            {
                Console.WriteLine($"ID {p.IdPrestamo} | Libro {p.IdLibro} | Usuario {p.IdUsuario} | " +
                                  $"Prestado: {p.FechaPrestamo.ToShortDateString()} | Dev: {p.FechaDevolucion.ToShortDateString()} | Estado: {p.Estado}");
            }
        }

        public static void Eliminar()
        {
            Console.Write("\nID del préstamo a eliminar: ");
            int id = int.Parse(Console.ReadLine());

            var lista = LeerTodos();
            var p = lista.Find(x => x.IdPrestamo == id);

            if (p == null)
            {
                Console.WriteLine("No existe ese préstamo.");
                return;
            }

            lista.Remove(p);
            GuardarLista(lista);

            Console.WriteLine("Eliminado correctamente.");
        }

        //Menu
        public static void Gestionar()
        {
            int opcion;

            do
            {
                Console.WriteLine("\n===== MODULO PRESTAMOS =====");
                Console.WriteLine("1. Crear préstamo");
                Console.WriteLine("2. Listar préstamos");
                Console.WriteLine("3. Eliminar préstamo");
                Console.WriteLine("0. Volver");
                Console.Write("Opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1: Crear();
                        break;

                    case 2: Listar();
                        break;

                    case 3: Eliminar(); 
                        break;
                }

            } while (opcion != 0);
        }
    }
}
