// Registrar notas y asistencia.

internal partial class Program
{
    private static void RegistrarNotas()
    {
        MostrarTitulo("REGISTRAR NOTAS Y ASISTENCIA");

        if (cantidadEstudiantes == 0)
        {
            MostrarAlerta("No hay estudiantes registrados. Registre primero al estudiante con la opción 1.");
            return;
        }

        string carnet = LeerTextoNoVacio("Ingrese el carnet del estudiante: ");
        int indice = BuscarPorCarnet(carnet);
        if (indice == -1)
        {
            MostrarAlerta($"No existe ningún estudiante con el carnet \"{carnet}\". No se pueden registrar notas.");
            return;
        }

        if (notasRegistradas[indice])
        {
            MostrarAlerta($"El estudiante {nombresCompletos[indice]} ya tiene notas registradas. Para cambiarlas utilice la opción \"Modificar estudiante\".");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Registrando notas de: {nombresCompletos[indice]} ({carnets[indice]})");
        Console.WriteLine();

        notas1[indice] = LeerNotaValida("Nota 1 (0.0 a 10.0): ");
        notas2[indice] = LeerNotaValida("Nota 2 (0.0 a 10.0): ");
        notas3[indice] = LeerNotaValida("Nota 3 (0.0 a 10.0): ");
        asistencias[indice] = LeerAsistenciaValida("Porcentaje de asistencia (0 a 100): ");

        notasRegistradas[indice] = true;
        RecalcularDatosEstudiante(indice);

        Console.WriteLine();
        MostrarExito("Notas y asistencia registradas. El estudiante ya participa en reportes y rankings.");
        MostrarEstudiante(indice);
    }
}
