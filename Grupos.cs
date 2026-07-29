// Grupos y fórmulas (solo con notas).

internal partial class Program
{
    private static int ObtenerGrupoUniversidad(int[] destino)
    {
        int cantidad = 0;
        for (int i = 0; i < cantidadEstudiantes; i++)
        {
            if (notasRegistradas[i])
            {
                destino[cantidad] = i;
                cantidad++;
            }
        }
        return cantidad;
    }

    private static int ObtenerGrupoPorFacultad(string facultad, int[] destino)
    {
        int cantidad = 0;
        for (int i = 0; i < cantidadEstudiantes; i++)
        {
            if (notasRegistradas[i] && facultades[i].Equals(facultad, StringComparison.OrdinalIgnoreCase))
            {
                destino[cantidad] = i;
                cantidad++;
            }
        }
        return cantidad;
    }

    private static int ObtenerGrupoPorFacultadYCarrera(string facultad, string carrera, int[] destino)
    {
        int cantidad = 0;
        for (int i = 0; i < cantidadEstudiantes; i++)
        {
            if (notasRegistradas[i] &&
                facultades[i].Equals(facultad, StringComparison.OrdinalIgnoreCase) &&
                carreras[i].Equals(carrera, StringComparison.OrdinalIgnoreCase))
            {
                destino[cantidad] = i;
                cantidad++;
            }
        }
        return cantidad;
    }

    // Cupo por carrera (incluye pendientes).
    private static int ContarEstudiantesPorCarrera(string facultad, string carrera)
    {
        int cantidad = 0;
        for (int i = 0; i < cantidadEstudiantes; i++)
        {
            if (facultades[i].Equals(facultad, StringComparison.OrdinalIgnoreCase) &&
                carreras[i].Equals(carrera, StringComparison.OrdinalIgnoreCase))
            {
                cantidad++;
            }
        }
        return cantidad;
    }

    private static double CalcularPorcentaje(int cantidad, int total)
    {
        if (total == 0)
        {
            return 0.0;
        }
        return cantidad * 100.0 / total;
    }

    private static double CalcularPromedioGrupo(int[] grupo, int cantidadGrupo)
    {
        if (cantidadGrupo == 0)
        {
            return 0.0;
        }
        double suma = 0.0;
        for (int i = 0; i < cantidadGrupo; i++)
        {
            suma += promedios[grupo[i]];
        }
        return suma / cantidadGrupo;
    }
}
