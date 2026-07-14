using System;

/* esta es la clase Calificaciones que tendra
 por parametros a las calificaciones que van 
 a ser promediadas por el metodo que se creara 
en la clase principal*/
public class Calificaciones
{
	// atributos de la clase calificaciones
	public float Cal1 {  get; set; }
	public float Cal2 { get; set; }
	public float Cal3 { get; set; }

	//contructor
	public Calificaciones(float cal1, float cal2, float cal3)
	{
		Cal1 = cal1;
		Cal2 = cal2;
		Cal3 = cal3;
	}

	public void Promediar()
	{
		Console.WriteLine("ingrese la primera calificacion");
		Cal1 = float.Parse(Console.ReadLine());

        Console.WriteLine("ingrese la segunda calificacion");
        Cal2 = float.Parse(Console.ReadLine());
		
		Console.WriteLine("ingrese la tercera calificacion");
		Cal3 = float.Parse(Console.ReadLine());
        
		float promedio = (Cal1 + Cal2 + Cal3) / 3;
		

		Console.WriteLine($"el promedio es:{Math.Round(promedio, 2)}");
    }
}
