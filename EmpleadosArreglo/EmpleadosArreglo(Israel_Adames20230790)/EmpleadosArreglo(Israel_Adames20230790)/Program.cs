using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Israel Adames 2023-0790
//Ejercicio Empleados por arreglo

namespace EmpleadosArreglo_Israel_Adames20230790_
{
    public class Program
    {
        static void Main(string[] args)
        {
            Empleado[] empleados = new Empleado[5];

            for (int i = 0; i < 5; i++) 
            {
                Console.WriteLine($"ingrese los datos del empleado:{i+1}");
                
                Console.WriteLine("Codigo");
                int codigo = int.Parse(Console.ReadLine());

                Console.WriteLine("Nombre ");
                string nombre = Console.ReadLine();

                Console.WriteLine("Apellido: ");
                string apellido = Console.ReadLine();   

                Console.WriteLine("Fecha Nacimiento: ");
                DateTime fechanac= DateTime.Parse(Console.ReadLine());

                Console.WriteLine("Cargo: ");
                string cargo = Console.ReadLine();

                Console.WriteLine("Salario ");
                decimal salario= decimal.Parse(Console.ReadLine());

                //pasaremos los datos capturados al arreglo
                empleados[i] = new Empleado(codigo, nombre, apellido, fechanac, cargo, salario);

                //limpiar pantalla y mostrar los datos de los empleados
                Console.Clear();
                Console.WriteLine("/n---------- Empleados ----------");

               
            }
            //recorrrer el arreglo
            foreach (Empleado empleado in empleados)
            {
                Console.WriteLine(empleado.ToString());
                Console.WriteLine("------------------------------------------------------");
            }

            Console.ReadKey();

        }
    }
}
