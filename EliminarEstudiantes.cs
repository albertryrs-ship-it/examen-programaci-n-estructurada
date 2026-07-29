// Eliminar estudiante.

internal partial class Program
{
    private static void EliminarEstudiante()
    {
        MostrarTitulo("ELIMINAR ESTUDIANTE");

        if (cantidadEstudiantes == 0)
        {
            MostrarAlerta("No hay estudiantes registrados para eliminar.");
            return;
        }

        string carnet = LeerTextoNoVacio("Ingrese el carnet del estudiante a eliminar: ");
        int indice = BuscarPorCarnet(carnet);
        if (indice == -1)
        {
            MostrarAlerta($"No existe ningún estudiante con el carnet \"{carnet}\". No se puede eliminar.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Datos del estudiante a eliminar:");
        MostrarEstudiante(indice);
        Console.WriteLine();

        if (!LeerConfirmacion("¿Confirma la eliminación de este estudiante? (S/N): "))
        {
            MostrarAlerta("Eliminación cancelada. No se realizaron cambios en los registros.");
            return;
        }

        DesplazarArreglos(indice);
        cantidadEstudiantes--;
        MostrarExito($"El estudiante con carnet {carnet} fue eliminado. Estudiantes restantes: {cantidadEstudiantes}.");
    }

    private static void DesplazarArreglos(int indiceEliminado)
    {
        for (int i = indiceEliminado; i < cantidadEstudiantes - 1; i++)
        {
            nombres[i] = nombres[i + 1];
            primerosApellidos[i] = primerosApellidos[i + 1];
            segundosApellidos[i] = segundosApellidos[i + 1];
            nombresCompletos[i] = nombresCompletos[i + 1];
            añosIngreso[i] = añosIngreso[i + 1];
            edades[i] = edades[i + 1];
            inicialesApellidos[i] = inicialesApellidos[i + 1];
            carnets[i] = carnets[i + 1];
            generos[i] = generos[i + 1];
            notas1[i] = notas1[i + 1];
            notas2[i] = notas2[i + 1];
            notas3[i] = notas3[i + 1];
            promedios[i] = promedios[i + 1];
            asistencias[i] = asistencias[i + 1];
            carreras[i] = carreras[i + 1];
            facultades[i] = facultades[i + 1];
            estadosNotas[i] = estadosNotas[i + 1];
            estadosAsistencia[i] = estadosAsistencia[i + 1];
            estadosGenerales[i] = estadosGenerales[i + 1];
            notasRegistradas[i] = notasRegistradas[i + 1];
        }
    }
}
