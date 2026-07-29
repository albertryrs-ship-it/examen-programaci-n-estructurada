// Mostrar estudiantes.

internal partial class Program
{
    private static void MostrarTodosLosEstudiantes()
    {
        MostrarTitulo("TODOS LOS ESTUDIANTES");

        if (cantidadEstudiantes == 0)
        {
            MostrarAlerta("No hay estudiantes registrados.");
            return;
        }

        Console.WriteLine($"Total de estudiantes registrados: {cantidadEstudiantes}");
        for (int i = 0; i < cantidadEstudiantes; i++)
        {
            MostrarEstudiante(i);
        }
    }

    private static void MostrarEstudiante(int indice)
    {
        MostrarSeparador();
        Console.WriteLine($"Carnet:                {carnets[indice]}");
        Console.WriteLine($"Nombre completo:       {nombresCompletos[indice]}");
        Console.WriteLine($"Año de ingreso:        {añosIngreso[indice]}");
        Console.WriteLine($"Edad:                  {edades[indice]} años");
        Console.WriteLine($"Género:                {generos[indice]}");
        Console.WriteLine($"Facultad:              {facultades[indice]}");
        Console.WriteLine($"Carrera:               {carreras[indice]}");

        if (notasRegistradas[indice])
        {
            Console.WriteLine($"Nota 1:                {FormatearDecimal(notas1[indice])}");
            Console.WriteLine($"Nota 2:                {FormatearDecimal(notas2[indice])}");
            Console.WriteLine($"Nota 3:                {FormatearDecimal(notas3[indice])}");
            Console.WriteLine($"Promedio:              {FormatearDecimal(promedios[indice])}");
            Console.WriteLine($"Asistencia:            {FormatearDecimal(asistencias[indice])} %");
        }
        else
        {
            Console.WriteLine("Nota 1:                Sin registrar");
            Console.WriteLine("Nota 2:                Sin registrar");
            Console.WriteLine("Nota 3:                Sin registrar");
            Console.WriteLine("Promedio:              Sin registrar");
            Console.WriteLine("Asistencia:            Sin registrar");
        }

        Console.WriteLine($"Estado por notas:      {estadosNotas[indice]}");
        Console.WriteLine($"Estado por asistencia: {estadosAsistencia[indice]}");
        Console.WriteLine($"Estado general:        {estadosGenerales[indice]}");
    }
}
