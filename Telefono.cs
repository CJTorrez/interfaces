public class Telefono : IDispositivoElectronico
{
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public bool EstaEncendido { get; set; }

    public void Encender()
    {
        EstaEncendido = true;
        Console.WriteLine("El teléfono se ha encendido.");
    }

    public void Apagar()
    {
        EstaEncendido = false;
        Console.WriteLine("El teléfono se ha apagado.");
    }

    public void MostrarEstado()
    {
        string estado = EstaEncendido ? "Encendido" : "Apagado";
        Console.WriteLine($"Marca: {Marca}");
        Console.WriteLine($"Modelo: {Modelo}");
        Console.WriteLine($"Estado: {estado}");
    }
}
