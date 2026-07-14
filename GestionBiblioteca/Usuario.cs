using System;
using System.Collections.Generic;
using System.IO;

namespace GestionBiblioteca
{
    public class Usuario
    {   
        //archivo donde se guardan los usuarios
        private static string RutaUsuarios = "Usuarios.txt";

        //lista Ususarios
        private static List<Usuario> ListaUsuarios = new List<Usuario>();

        // Atributos
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public long Cedula { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }

        // Constructor lleno
        public Usuario(int id, string nombre, string apellido, long cedula,
                       string direccion, string telefono, string correo)
        {
            IdUsuario = id;
            Nombre = nombre;
            Apellido = apellido;
            Cedula = cedula;
            Direccion = direccion;
            Telefono = telefono;
            Correo = correo;
        }

        // Constructor vacío
        public Usuario() { }

        // Representación en texto
        public override string ToString()
        {
            return $"{IdUsuario} | {Nombre} | {Apellido} | {Cedula} | {Direccion} | {Telefono} | {Correo}";
        }

        // ==========================================================
        // ============= GESTIÓN DE USUARIOS ========================
        // ==========================================================

        public void GestionarUsuarios()
        {
            CargarDesdeArchivo();

            int opcion;
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("============== GESTIÓN DE USUARIOS ==============");
                Console.WriteLine("1 - Registrar usuario");
                Console.WriteLine("2 - Mostrar lista de usuarios");
                Console.WriteLine("3 - Editar usuario");
                Console.WriteLine("4 - Eliminar usuario");
                Console.WriteLine("0 - Volver al menú principal");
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
                        InsertarUsuario();
                        break;

                    case 2:
                        MostrarLista();
                        break;

                    case 3:
                        Console.Write("ID del usuario a editar: ");
                        if (int.TryParse(Console.ReadLine(), out int idEditar))
                            ActualizarUsuario(idEditar);
                        break;

                    case 4:
                        Console.Write("ID del usuario a eliminar: ");
                        if (int.TryParse(Console.ReadLine(), out int idEliminar))
                            EliminarUsuario(idEliminar);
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

        public void InsertarUsuario()
        {
            Console.Clear();
            Console.WriteLine("======== REGISTRAR USUARIO ========");

            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();

            Console.Write("Cédula: ");
            long cedula = long.Parse(Console.ReadLine());

            Console.Write("Dirección: ");
            string direccion = Console.ReadLine();

            Console.Write("Teléfono: ");
            string telefono = Console.ReadLine();

            Console.Write("Correo: ");
            string correo = Console.ReadLine();

            Usuario nuevo = new Usuario(id, nombre, apellido, cedula, direccion, telefono, correo);
            ListaUsuarios.Add(nuevo);

            GuardarArchivo();
            Console.WriteLine("\nUsuario registrado exitosamente!");
            Console.ReadKey();
        }

        public void MostrarLista()
        {
            Console.Clear();
            Console.WriteLine("============== LISTA DE USUARIOS ==============");

            foreach (var usuario in ListaUsuarios)
                Console.WriteLine(usuario);

            Console.ReadKey();
        }

        public void ActualizarUsuario(int id)
        {
            CargarDesdeArchivo();

            Usuario usuario = ListaUsuarios.Find(u => u.IdUsuario == id);

            if (usuario == null)
            {
                Console.WriteLine("Usuario no encontrado.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Editando usuario...");

            Console.Write("Nuevo nombre: ");
            usuario.Nombre = Console.ReadLine();

            Console.Write("Nuevo apellido: ");
            usuario.Apellido = Console.ReadLine();

            Console.Write("Nueva cédula: ");
            usuario.Cedula = long.Parse(Console.ReadLine());

            Console.Write("Nueva dirección: ");
            usuario.Direccion = Console.ReadLine();

            Console.Write("Nuevo teléfono: ");
            usuario.Telefono = Console.ReadLine();

            Console.Write("Nuevo correo: ");
            usuario.Correo = Console.ReadLine();

            GuardarArchivo();
            Console.WriteLine("Usuario actualizado correctamente!");
            Console.ReadKey();
        }

        public void EliminarUsuario(int id)
        {
            Usuario usuario = ListaUsuarios.Find(u => u.IdUsuario == id);

            if (usuario == null)
            {
                Console.WriteLine("Usuario no encontrado.");
                Console.ReadKey();
                return;
            }

            ListaUsuarios.Remove(usuario);
            GuardarArchivo();

            Console.WriteLine("Usuario eliminado correctamente!");
            Console.ReadKey();
        }

        // ==========================================================
        // =============== MÉTODOS DE ARCHIVO =======================
        // ==========================================================

        public void GuardarArchivo()
        {
            using (StreamWriter sw = new StreamWriter(RutaUsuarios, false))
            {
                foreach (var u in ListaUsuarios)
                    sw.WriteLine($"{u.IdUsuario}|{u.Nombre}|{u.Apellido}|{u.Cedula}|{u.Direccion}|{u.Telefono}|{u.Correo}");
            }
        }

        public void CargarDesdeArchivo()
        {
            ListaUsuarios.Clear();

            if (!File.Exists(RutaUsuarios))
                return;

            string[] lineas = File.ReadAllLines(RutaUsuarios);

            foreach (string linea in lineas)
            {
                string[] p = linea.Split('|');
                Usuario usuario = new Usuario(
                    int.Parse(p[0]),
                    p[1],
                    p[2],
                    long.Parse(p[3]),
                    p[4],
                    p[5],
                    p[6]
                );

                ListaUsuarios.Add(usuario);
            }
        }
    }
}
