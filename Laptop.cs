public class Laptop : IDispositivoElectronico
{
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public bool EstaEncendido { get; set; }
    public int NivelBateria { get; set; }

    public void Encender()
    {
        EstaEncendido = true;
        Console.WriteLine("La laptop se ha encendido.");
    }

    public void Apagar()
    {
        EstaEncendido = false;
        Console.WriteLine("La laptop se ha apagado.");
    }

    public void MostrarEstado()
    {
        string estado = EstaEncendido ? "Encendida" : "Apagada";
        Console.WriteLine($"Marca: {Marca}");
        Console.WriteLine($"Modelo: {Modelo}");
        Console.WriteLine($"Estado: {estado}");
        Console.WriteLine($"Nivel de batería: {NivelBateria}%");
    }
}
