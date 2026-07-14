using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCRUD20230790IA
{
    //clase Persona
    public class Persona
    {
        //atributos
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }    
        public int Edad { get; set; }

        //metodo constuctor
        public Persona(int id, string nombre, string apellido, int edad)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
            Edad = edad;
        }

        //constructor vacio
        public Persona() { }

        //funcion que retorna los datos de la persona
        public override string ToString()
        {
            return $"{Id}|{Nombre}|{Apellido}|{Edad}";
        }

    }
}
