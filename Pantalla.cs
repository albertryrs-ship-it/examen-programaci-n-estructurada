// Menú, alertas y utilidades de consola.

using System.Globalization;

internal partial class Program
{
    private static void MostrarMenuPrincipal()
    {
        Console.WriteLine("SISTEMA INTEGRADOR DE GESTIÓN ACADÉMICA UNICAES");
        Console.WriteLine();
        Console.WriteLine("1. Registrar estudiante");
        Console.WriteLine("2. Registrar notas y asistencia");
        Console.WriteLine("3. Mostrar todos los estudiantes");
        Console.WriteLine("4. Buscar estudiante");
        Console.WriteLine("5. Modificar estudiante");
        Console.WriteLine("6. Eliminar estudiante");
        Console.WriteLine("7. Reporte general de la universidad");
        Console.WriteLine("8. Reportes de todas las facultades");
        Console.WriteLine("9. Reportes de todas las carreras");
        Console.WriteLine("10. Rankings académicos");
        Console.WriteLine("11. Salir");
        Console.WriteLine();
    }

    private static void LimpiarPantalla()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            Console.WriteLine();
        }
    }

    private static void PausarPantalla()
    {
        Console.WriteLine();
        Console.Write("Presione ENTER para continuar...");
        Console.ReadLine();
    }

    private static void MostrarAlerta(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[ALERTA] {mensaje}");
        Console.ResetColor();
    }

    private static void MostrarExito(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK] {mensaje}");
        Console.ResetColor();
    }

    private static void MostrarTitulo(string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
    }

    private static void MostrarSeparador()
    {
        Console.WriteLine("--------------------------------------------------");
    }

    private static string FormatearDecimal(double valor)
    {
        return valor.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
