
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCRUD20230790IA
{
    internal class Program
    {   
        //lista Persona
        private static List<Persona> personas = new List<Persona>();
        
        //variable que contiene o crea la ruta del archivo de texto
        private static string RutaAtrchivo = "Persona.txt";
        static void Main(string[] args)
        {
            cargardesdearchivo();

            //variables de control
            int opcion;
            bool validar =true;

            do{
                Console.Clear();

                Console.WriteLine("---------------------------------------------------------------------------------------");
                Console.WriteLine("---------------------------------------Menu Principal----------------------------------");
                Console.WriteLine("---------------------------------------------------------------------------------------");
                Console.WriteLine();
                Console.WriteLine("1- Registrar Persona");
                Console.WriteLine("2- Mostrar lista");
                Console.WriteLine("3- Editar o modificar Persona");
                Console.WriteLine("4- Eliminar Persona");
                Console.WriteLine("0- Salir del Sistema");

                Console.WriteLine("Inserte una opcion");
                opcion =int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        //insertar datos
                        insertar();
                        guardararchivo();

                        break;
                    case 2:
                        //mostrar datos
                        cargarlista();

                        break;
                    case 3:
                        //modificar datos
                        Console.WriteLine("digite el Id de la persona a actualizar");
                        int n=int.Parse(Console.ReadLine());
                        actualizarpersona(n); 
                        break;
                    case 4:
                        //eliminar datos
                        Console.WriteLine("digite el Id de la persona a eliminar");
                        int h = int.Parse(Console.ReadLine());
                        eliminarpersona(h);

                        break;
                    case 0:
                        //finalizar programa
                        validar = false;
                    break;
                    
                    default:
                        //enviar mensaje de error si la opcion no es valida
                        Console.WriteLine("\nopcion no valida!");
                        Console.ReadKey();
                        break;
                }

            }
            while (validar==true);
        }
        //metodo para registrar a la persona
        public static void insertar()
        {
            cargardesdearchivo();

            Console.WriteLine("Id de la persona");
            int id=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nombre de la persona");
            string nombre = Console.ReadLine();
            Console.WriteLine("Apellido de la persona");
            string apellido = Console.ReadLine();
            Console.WriteLine("Edad de la persona");
            int edad = Convert.ToInt32(Console.ReadLine());

           

            //enviar los datos al constructor y sus parametros
            Persona nueva_persona = new Persona(id,nombre,apellido,edad);

            personas.Add(nueva_persona);
            guardararchivo();
            Console.WriteLine("\npersona agregada de forma exitosa!"); Console.ReadKey();

        }
        //metodo para guardar en el archivo
        public static void guardararchivo()
        {
            using(StreamWriter escribir=new StreamWriter(RutaAtrchivo, false))
            {
                foreach(Persona persona in personas)
                {
                    escribir.WriteLine($"{persona.Id}|{persona.Nombre}|{persona.Apellido}|{persona.Edad}");

                }
            }
        }
        //dos metodos para cargar desde el archivo y otro para cargar una lista
        public static void cargardesdearchivo()
        {
            personas.Clear();

            if (File.Exists(RutaAtrchivo)) 
            {
                string[] lineas = File.ReadAllLines(RutaAtrchivo);
                
                personas.Clear();

                foreach(string linea in lineas)
                {
                    string[] partes = linea.Split('|');
                    Persona persona = new Persona(int.Parse(partes[0]), partes[1], partes[2], int.Parse(partes[3]));
                    personas.Add(persona);
                }
            
            }

        }
        public static void cargarlista()
        {
            Console.Clear();
           
            Console.WriteLine("------------------------Lista de personas------------------------");
            Console.WriteLine();

            foreach (Persona persona in personas)
            {
                Console.WriteLine(persona);
            }
            Console.ReadKey();  

        }
        //metodo para actualizar los datos
        public static void actualizarpersona(int id) 
        {
            cargardesdearchivo();

            string nombre, apellido;
            int edad;
            Persona PersonaActualizar=personas.Find(p=>p.Id==id);
           
            if (PersonaActualizar != null)
            {
                Console.WriteLine("Nombre de la persona");
                nombre = Console.ReadLine();
                Console.WriteLine("Apellido de la persona");
                apellido = Console.ReadLine();
                Console.WriteLine("Edad de la persona");
                edad = int.Parse (Console.ReadLine());
                guardararchivo();
                Console.WriteLine($"La persona de ID: {id} se actualizo correctamente");
                Console.ReadKey ();

                //Actualizar los datos en el objeto encontrado
                PersonaActualizar.Nombre = nombre;
                PersonaActualizar.Apellido = apellido;
                PersonaActualizar.Edad = edad;

                guardararchivo(); // Guardar la lista actualizada en el archivo

            }
            else
            {
                Console.WriteLine($"La persona de ID: {id} no fue encontrada");
                Console.ReadKey();
            }
        }
        //metodo eliminar
        public static void eliminarpersona(int id)
        {
            Persona PersonaEliminar=personas.Find(p=>p.Id==id);
            if (PersonaEliminar != null) 
            {
                personas.Remove(PersonaEliminar);
                guardararchivo ();
                Console.WriteLine($"La persona de ID: {id} se elimino correctaente");
                Console.ReadKey();

            }
            else
            {
                Console.WriteLine($"La persona de ID: {id} no fue encontrada");
                Console.ReadKey();

            }

        }
    }
}
