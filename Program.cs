Telefono telefono = new Telefono
{
    Marca = "Samsung",
    Modelo = "Galaxy S23",
    EstaEncendido = false
};

Laptop laptop = new Laptop
{
    Marca = "Dell",
    Modelo = "XPS 15",
    EstaEncendido = false,
    NivelBateria = 85
};

Console.WriteLine("=== TELÉFONO: ESTADO INICIAL ===");
telefono.MostrarEstado();

Console.WriteLine("\n=== ENCENDER TELÉFONO ===");
telefono.Encender();
telefono.MostrarEstado();

Console.WriteLine("\n=== APAGAR TELÉFONO ===");
telefono.Apagar();
telefono.MostrarEstado();

Console.WriteLine("\n=== LAPTOP: ESTADO INICIAL ===");
laptop.MostrarEstado();

Console.WriteLine("\n=== ENCENDER LAPTOP ===");
laptop.Encender();
laptop.MostrarEstado();

Console.WriteLine("\n=== APAGAR LAPTOP ===");
laptop.Apagar();
laptop.MostrarEstado();
