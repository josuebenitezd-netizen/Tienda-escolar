using System;

class Producto
{
    private static int contador = 0;
    private readonly string codigo;
    private string nombre;
    private decimal precio;
    private int existencia;

    public Producto(string nombre, decimal precio, int existencia)
    {
        Nombre = nombre;
        Precio = precio;
        Existencia = existencia;
        codigo = "Q" + (++contador).ToString("000");
    }

    public string Codigo { get { return codigo; } }

    public string Nombre
    {
        get { return nombre; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("El nombre no puede quedar vacío.");
            nombre = value;
        }
    }

    public decimal Precio
    {
        get { return precio; }
        set
        {
            if (value <= 0) throw new ArgumentException(" Estimado/a, el precio debe ser mayor que cero.");
            precio = value;
        }
    }

    public int Existencia
    {
        get { return existencia; }
        set
        {
            if (value < 0) throw new ArgumentException(" existencia no puede ser negativa.");
            existencia = value;
        }
    }

    public void Vender(int cantidad)
    {
        if (cantidad <= 0) throw new ArgumentException("Estimado/a, la cantidad debe ser mayor que cero.");
        if (cantidad > Existencia) throw new InvalidOperationException($"Venta rechazada: solo hay {Existencia} en existencia.");
        Existencia -= cantidad;
        Console.WriteLine($"Venta realizada: {cantidad} x {Nombre}. Total: {cantidad * Precio:C}");
    }

    public void Reabastecer(int cantidad)
    {
        if (cantidad <= 0) throw new ArgumentException("Estimado/a, la cantidad debe ser mayor que cero.");
        Existencia += cantidad;
        Console.WriteLine($"Reabastecido: +{cantidad} de {Nombre}.");
    }

    public void MostrarInformacion() =>
        Console.WriteLine($"[{Codigo}] {Nombre} | Precio: {Precio:C} | Existencia: {Existencia}");
}