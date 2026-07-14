using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Israel Adames (2023-0790) | 29/10/25
//Estrucuturas de datos | Prof: Eduard Torres
namespace Menu20230790IA
{
    public class Program
    {
        static void Main(string[] args)
        {


            //vaviable de largo alcance "opcion" y bucle while
            int opcion = 0;
            while (opcion != 5)
            { try { 
                    //intancia empleado
                    Empleado[] empleados = new Empleado[1];

                //instancia cliente 
                Cliente[] clientes = new Cliente[1];

                //presentacion del menu
                Console.WriteLine("------------------------------------Menú Principal-----------------------------------------");
                Console.WriteLine("1- Registro de Empleado");
                Console.WriteLine("2- Cálculo de Promedio de Calificaciones");
                Console.WriteLine("3- Tablas de Multiplicar");
                Console.WriteLine("4- Registro de Cliente");
                Console.WriteLine("5- Salir del sistema\r\n");
                Console.WriteLine("---------------------------------------------------------------------------------------------\r\n\r\n");





                Console.WriteLine("por favor ingrese una opcion");
                opcion = int.Parse(Console.ReadLine());






                //estructura switch-case para elegir entre las opciones
                switch (opcion)
                {
                    case 1:
                        for (int i = 0; i < 1; i++)
                        {
                            //solo registraremos un empleado para no hacer la ejecucion muy larga
                            Console.WriteLine("ingrese los datos del empleado\n");

                            Console.WriteLine("id del empleado ");
                            int id = int.Parse(Console.ReadLine());

                            Console.WriteLine("el nombre del empleado");
                            string nombre = Console.ReadLine();

                            Console.WriteLine("cargo del empleado");
                            string cargo = Console.ReadLine();

                            Console.WriteLine("sueldo del empleado");
                            float sueldo = float.Parse(Console.ReadLine());

                            empleados[i] = new Empleado(id, nombre, cargo, sueldo);
                            Console.WriteLine("---------------- empleado registrado ----------------");


                        }
                        foreach (Empleado empleado in empleados)
                        {
                            Console.WriteLine(empleado.ToString());
                        }
                        Console.WriteLine("\npresione cualquier tecla para volver al menu principal");
                        Console.ReadKey();
                        Console.Clear();

                        break;

                    case 2:
                        float cal1 = 0, cal2 = 0, cal3 = 0;
                        Calificaciones reporte = new Calificaciones(cal1, cal2, cal3);
                        reporte.Promediar();

                        Console.WriteLine("\npresione cualquier tecla para volver al menu principal");
                        Console.ReadKey();
                        Console.Clear();

                        break;

                    case 3:
                        int factor = 0;
                        TablaMultiplicacion tabla = new TablaMultiplicacion(factor);
                        tabla.PresentrarTabla();

                        Console.WriteLine("\npresione cualquier tecla para volver al menu principal");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 4:
                        for (int i = 0; i < 1; i++)
                        {
                            //solo registraremos un cliente
                            Console.WriteLine("\ningrese los datos del cliente\n");

                            Console.WriteLine("el nombre del cliente");
                            string nombre = Console.ReadLine();

                            Console.WriteLine("cedula del cliente");
                            string cedula = Console.ReadLine();

                            Console.WriteLine("direccion del cliente");
                            string direccion = Console.ReadLine();

                            clientes[i] = new Cliente(nombre, cedula, direccion);
                            Console.WriteLine("--------------------- cliente registrado ---------------------");


                        }
                        foreach (Cliente cliente in clientes)
                        {
                            Console.WriteLine(cliente.ToString());
                        }

                        Console.WriteLine("\npresione cualquier tecla para volver al menu principal");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 5:
                        //caso vacio para que simplemente se ejecute el break y salga del sistema
                        break;

                    default:
                        Console.WriteLine("\nopcion no valida");
                        Console.WriteLine("presione cualquier tecla para volver al menu principal");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                }
            }
            catch 
               {    //en caso de alguna excepcion este bloque se encarga de controlarla
                    Console.WriteLine("\nse ha generado una excepcion");
                    Console.WriteLine("presione cualquier tecla para volver al menu principal");
                    Console.ReadKey();
                    Console.Clear();                
               }
        }
            }
            
        }
            
    }

