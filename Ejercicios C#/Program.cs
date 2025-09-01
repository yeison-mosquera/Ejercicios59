using System;

public class Motor
{
    public void Arrancar()
    {
        Console.WriteLine("Motor arrancado.");
    }
    public void Apagar()
    {
        Console.WriteLine("Motor apagado.");
    }
}

public class Rueda
{
    public void Inflar()
    {
        Console.WriteLine("Rueda inflada.");
    }
    public void Desinflar()
    {
        Console.WriteLine("Rueda desinflada.");
    }
}

public class Ventana
{
    public void Abrir()
    {
        Console.WriteLine("Ventana abierta.");
    }
    public void Cerrar()
    {
        Console.WriteLine("Ventana cerrada.");
    }
}

public class Puerta
{
    public Ventana ventana = new Ventana();
    public void Abrir()
    {
        Console.WriteLine("Puerta abierta.");
    }
    public void Cerrar()
    {
        Console.WriteLine("Puerta cerrada.");
    }
}

public class Coche
{
    private Motor motor = new Motor();
    private Rueda[] ruedas = new Rueda[4];
    private Puerta[] puertas = new Puerta[2];

    public Coche()
    {
        for (int i = 0; i < ruedas.Length; i++)
            ruedas[i] = new Rueda();
        for (int i = 0; i < puertas.Length; i++)
            puertas[i] = new Puerta();
    }

    public void Arrancar() => motor.Arrancar();
    public void Apagar() => motor.Apagar();
    public void InflarRuedas()
    {
        foreach (var rueda in ruedas)
            rueda.Inflar();
    }
    public void DesinflarRuedas()
    {
        foreach (var rueda in ruedas)
            rueda.Desinflar();
    }
    public void AbrirPuertas()
    {
        foreach (var puerta in puertas)
            puerta.Abrir();
    }
    public void CerrarPuertas()
    {
        foreach (var puerta in puertas)
            puerta.Cerrar();
    }
    public void AbrirVentanas()
    {
        foreach (var puerta in puertas)
            puerta.ventana.Abrir();
    }
    public void CerrarVentanas()
    {
        foreach (var puerta in puertas)
            puerta.ventana.Cerrar();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Coche miCoche = new Coche();
        bool salir = false;

        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("=== MENÚ DEL COCHE ===");
            Console.WriteLine("1. Arrancar motor");
            Console.WriteLine("2. Apagar motor");
            Console.WriteLine("3. Inflar ruedas");
            Console.WriteLine("4. Desinflar ruedas");
            Console.WriteLine("5. Abrir puertas");
            Console.WriteLine("6. Cerrar puertas");
            Console.WriteLine("7. Abrir ventanas");
            Console.WriteLine("8. Cerrar ventanas");
            Console.WriteLine("9. Salir");
            Console.Write("\nSeleccione una opción: ");

            string opcion = Console.ReadLine();

            Console.WriteLine();
            switch (opcion)
            {
                case "1": miCoche.Arrancar(); break;
                case "2": miCoche.Apagar(); break;
                case "3": miCoche.InflarRuedas(); break;
                case "4": miCoche.DesinflarRuedas(); break;
                case "5": miCoche.AbrirPuertas(); break;
                case "6": miCoche.CerrarPuertas(); break;
                case "7": miCoche.AbrirVentanas(); break;
                case "8": miCoche.CerrarVentanas(); break;
                case "9": salir = true; break;
                default: Console.WriteLine("Opción no válida."); break;
            }

            if (!salir)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }

        Console.WriteLine("\nGracias por usar el coche. ¡Hasta luego!");
    }
}

