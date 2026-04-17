using ConsoleAppExamen1;

ListaSatelites miLista = new ListaSatelites();

for(int i = 0; i < 5; i++)
{
    Console.Write("Ingrese nombre: ");
    string nombre = Console.ReadLine();

    Console.Write("Ingrese velocidad: ");
    double velocidad = Double.Parse(Console.ReadLine());

    Satelite satelite = new Satelite(nombre, velocidad, true);
    miLista.AgregarSatelite(satelite);
}

var resultad0 = miLista.DesactivarPorNombre("EO3");
Console.WriteLine("Resultado de desactivacion -> {0}", resultad0);

var resultadoAumentar = miLista.AumentarVelocidadLentos(100, 5);
Console.WriteLine("Resultado de aumentar velocidad -> {0}", resultadoAumentar);

Console.Write("Ingrese posicion: ");
int posicion = int.Parse(Console.ReadLine());

var resultadoGetSatelite = miLista.GetSatelite(posicion);
if(resultadoGetSatelite == null)
{
    Console.WriteLine("No hay un satelite en la posicion {0}", posicion);
}
else
{
    // Forma 1: concatenacion
    Console.WriteLine("Satelite " + resultadoGetSatelite.GetNombre()
        + " con velocidad " + resultadoGetSatelite.GetVelocidad() + " en la posicion " + posicion);

    //Forma 2: templates
    Console.WriteLine("Satelite {0} con velocidad {1} en la posicion {2}", 
        resultadoGetSatelite.GetNombre(), resultadoGetSatelite.GetVelocidad(), posicion);
}