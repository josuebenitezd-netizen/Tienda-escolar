using System;

class Program
{
    static void Probar(Action accion)
    {
        try { accion(); }
        catch (Exception ex) { Console.WriteLine("" + ex.Message); }
    }

    static void Main()
    {
        // 3 objetos válidos
        var Q1 = new Producto("Cartulina", 2.50m, 20);
        var Q2 = new Producto("Marcadores", 0.75m, 50);
        var Q3 = new Producto("Hojas de maquinilla", 0.50m, 5);

        Console.WriteLine("--- Productos ---");
        Q1.MostrarInformacion();
        Q2.MostrarInformacion();
        Q3.MostrarInformacion();

        // El usuario ingresa un valor: se repite hasta que sea un entero mayor que cero
        int cantidad;
        Console.Write("\n¿Cuántos cuadernos desea comprar?: ");
        while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
        {
            Console.WriteLine("Estimado/a, debe ingresar un número entero mayor que cero.");
            Console.Write("Intente de nuevo: ");
        }

        Probar(() => Q1.Vender(cantidad));
        Q1.MostrarInformacion();

        // 3 casos inválidos
        Console.WriteLine("\n--- Casos inválidos ---");
        Probar(() => new Producto("Regla", -3m, 10));
        Probar(() => new Producto("", 1m, 10));
        Probar(() => Q3.Vender(100));
    }
}