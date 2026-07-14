using System;
/*esta clase llamara a un metodo que presentara 
 la tabla de multiplicar*/
public class TablaMultiplicacion
{	
	/*el unico atributo y parametro que
	necesitaremos aqui sera el "Factor"
	o numero de la tabla */ 
	public int Factor { get; set; }
	public TablaMultiplicacion(int factor)
	{
		Factor = factor;
	}

    public void PresentrarTabla()
	{
		Console.WriteLine("ingrese el numero del cual desea ver la tabla");
		Factor = int.Parse (Console.ReadLine());

		Console.WriteLine($"\nesta es la tabla del {Factor}\n");
		for (int i = 1;i <= 12;i++) 
		{ Console.WriteLine($"{i} x {Factor} = {i*Factor}"); }
	}
}
