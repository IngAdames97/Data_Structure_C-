using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpleadosArreglo_Israel_Adames20230790_
{
    public class Empleado
    {
        public int codigo { get; set; }
        public string nombre { get; set; }
        public string apellido { get; set; }
        public DateTime fechaNac { get; set; }
        private int edad {get; set; }
        public string cargo { get; set; }
        public decimal salario { get; set; }

        //crearemos un constructor que reciba parametros
        public Empleado(int Codigo, string Nombre, string Apellido, DateTime Fechanac, string Cargo, decimal Salario)
        {
            codigo = Codigo;
            nombre = Nombre;
            apellido = Apellido;
            fechaNac = Fechanac;
            cargo = Cargo;
            salario = Salario;
        }
        void cEdad()
        {
            edad = DateTime.Now.Year - fechaNac.Year;
            
        }
        //crearemos una funcion Override de tipo cadena de texto que devuelva los datos del empleado
        public override string ToString()
        {
            return $"Codigo:{codigo}, Nombre:{nombre}{apellido}," +
                $"Fecha Nacimiento:{fechaNac}, Edad:{edad}, Cargo:{cargo}, Salario:{salario}";
        }
    }
}
