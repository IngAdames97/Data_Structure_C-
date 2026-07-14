using System;

/*esta es la clase Empleado que se usara para registrar
 empleados mediante su metodo de registrar en la clase principal*/
public class Empleado
{	//atributos(en este caso tomaremos los datos mas basico posibles)
	public int Id { get; set; }
	public string NombreE { get; set; }
	public string Cargo { get; set; }
	public float Sueldo { get; set; }	

	public Empleado(int id, string nombree,string cargo, float sueldo)
	{
		Id = id;
		NombreE = nombree;
		Cargo = cargo;
		Sueldo = sueldo;
	}

    //metodo override que que devuelve los datos del empleado
    public override string ToString()
    {
        return $"ID:{Id} | NOMBRE:{NombreE} | CARGO:{Cargo} | SUELDO:{Sueldo}";
    }
}
