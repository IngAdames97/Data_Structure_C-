using System;

/*esta es la clase Cliente que se usara para registrar
 clientes mediante su metodo de registrar en la clase principal*/
public class Cliente
{	//atributos basicos del cliente
	public string NombreC { get; set; }
	public  string Cedula { get; set; }
	public string Direccion { get; set; }
	
	//constructor
	public Cliente(string nombrec, string cedula, string direccion)
	{
		NombreC = nombrec;
		Cedula = cedula;
		Direccion = direccion;
	}

    //metodo override que retorna los datos del cliente
    public override string ToString()
    {
        return $"NOMBRE:{NombreC} | CEDULA:{Cedula} | DIRECCION:{Direccion}";
    }

}
