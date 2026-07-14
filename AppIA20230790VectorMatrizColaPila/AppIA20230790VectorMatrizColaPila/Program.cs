using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppIA20230790VectorMatrizColaPila
{
    internal class Program
    {   //Israel Adames 2023-0790
        //Estructura de datos prof: Eduard Torrez
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                //Menu de opciones
                Console.Clear();
                Console.WriteLine("\n---MENU PRINCIPAL");
                Console.WriteLine("A- Manejo de vector");
                Console.WriteLine("B- Manejo de Matriz");
                Console.WriteLine("C- Manejo de Cola(Queue)");
                Console.WriteLine("D- Manejo de pila(Stack)");
                Console.WriteLine("S- Salir del sistema");
                Console.WriteLine("Seleccione una opcion");

                opcion = Convert.ToChar(Console.ReadLine());

                switch (opcion)
                {

                    case 'A':
                        ManejarVector();
                        Console.ReadKey();
                        break;
                    case 'B':
                        ManejarMatriz();
                        Console.ReadKey();
                        break;

                    case 'C':
                        ManejarCola();
                        Console.ReadKey();
                        break;

                    case 'D':
                        ManejarPila();
                        Console.ReadKey();
                        break;

                    case 'S':
                        Console.WriteLine("Saliendo del sistema");
                        Console.ReadKey(true);
                        break;

                    default:
                        Console.WriteLine("Seleccione una opcion valida");
                        Console.ReadKey();


                        break;


                }

            }


            while (opcion != 'S' || opcion != 's');
        }
        //------------------------------------------------------------------------
        //                          VECTORES
        //------------------------------------------------------------------------
        static void ManejarVector()
        {
            Console.WriteLine("\nIngrese el tamaño del vector");
            int n = Convert.ToInt32(Console.ReadLine());

            //Vector 
            int[] vector = new int[n];
            //para introducir los datos usaremos un bucle
            Console.WriteLine("introduzca los valores del vector");

            for (int x = 0; x < n; x++)
            {
                Console.WriteLine($"Elemento[{x}]:");
                vector[x] = Convert.ToInt32(Console.ReadLine());
            }
            //Motrar el vector almacenado
            Console.WriteLine("\nVector Almacenado");
            for (int f = 0; f < n; f++)
            {
                Console.WriteLine(vector[f]+" ");
            }
            
        }
        //------------------------------------------------------------------------
        //                          MATRIZ
        //------------------------------------------------------------------------
        static void ManejarMatriz()
        {
            Console.WriteLine("\nDigite el numero de filas para la matriz");
            int filas = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\nDigite el numero de columnas para la matriz");
            int columnas = Convert.ToInt32(Console.ReadLine());

            // Crear matriz
            string[,] matriz = new string[filas, columnas];

            // Llenar matriz
            Console.WriteLine("\nIntroduzca los valores de la matriz");
            for (int p = 0; p < filas; p++)
            {
                for (int z = 0; z < columnas; z++)
                {
                    Console.WriteLine($"Digite el nombre del elemento [{p}, {z}]");
                    matriz[p, z] = Console.ReadLine();  // ← FALTABA ESTO
                }
            }

            // Mostrar matriz con bucle while
            int d = 0;

            while (d < filas)
            {
                int h = 0;  //Reiniciar contador aquí

                while (h < columnas)
                {
                    Console.Write(matriz[d, h] + "\t");
                    h++;
                }

                d++;
                Console.WriteLine();
            }
        }

        //------------------------------------------------------------------------
        //                          COLA (Queue)
        //------------------------------------------------------------------------
        static void ManejarCola()
        {
            //Objeto que permitira trabajar con la clase Queue
            Queue<int> cola = new Queue<int>();
            int opcion;
            do
            {   Console.Clear();

                Console.WriteLine("/nManejo de cola");
                Console.WriteLine("1- Encolar");
                Console.WriteLine("2- Desencolar");
                Console.WriteLine("3- Mostrar cola");
                Console.WriteLine("4- Volver al menu principal");
                Console.WriteLine("Opcion");

                opcion = Convert.ToInt32(Console.ReadLine());

                //switch para seleccionar que queremos hacer con la cola
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Digite un numero para encolar");
                        //FIFO (First in First out)
                        cola.Enqueue(int.Parse(Console.ReadLine()));
                        break;

                    case 2:
                        //verificar que la existan elementos en cola

                        if (cola.Count > 0) { Console.WriteLine($"Elemento desencolado{cola.Dequeue()}"); } else { Console.WriteLine("La cola esta vacia"); }
                        break;

                    case 3:
                        Console.WriteLine("Mostrar cola");
                        foreach (var elemento in cola) { Console.Write(elemento + " "); }
                        Console.WriteLine();
                        Console.ReadKey();
                        break;


                    default:
                        break;
                }


            } while (opcion != 4);



        }
        //------------------------------------------------------------------------
        //                          Pila (Stack)
        //------------------------------------------------------------------------

        static void ManejarPila()
        {
            //Objeto que permitira trabajar con la clase Stack
            Stack<int> pila = new Stack<int>();
            int opcion;
            do
            {
                Console.Clear();

                Console.WriteLine("\nManejo de pila");
                Console.WriteLine("1- Apilar");
                Console.WriteLine("2- Desenpilar");
                Console.WriteLine("3- Mostrar pila");
                Console.WriteLine("4- Volver al menu principal");
                Console.WriteLine("Opcion");

                opcion = Convert.ToInt32(Console.ReadLine());

                //switch para seleccionar que queremos hacer con la pila
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Digite un numero para apilar");
                        //FIFO (First in First out)
                        pila.Push(int.Parse(Console.ReadLine()));
                        break;

                    case 2:
                        //verificar que la existan elementos en pila

                        if (pila.Count > 0) { Console.WriteLine($"Elemento desapilado{pila.Pop()}"); } else { Console.WriteLine("La pila esta vacia"); }
                        break;

                    case 3:
                        Console.WriteLine("Mostrar pila");
                        foreach (var elemento in pila) { Console.WriteLine(elemento + " "); }
                        Console.WriteLine();
                        Console.ReadKey();
                        break;


                    default:
                        break;
                }


            } while (opcion != 4);
        }
    }
}
