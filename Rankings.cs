// Rankings top 3 (denso).

internal partial class Program
{
    private static void OrdenarIndicesRanking(int[] indicesRanking, int cantidadRanking)
    {
        // Burbuja: promedio ↓, luego asistencia ↓.
        for (int i = 0; i < cantidadRanking - 1; i++)
        {
            for (int j = 0; j < cantidadRanking - 1 - i; j++)
            {
                int actual = indicesRanking[j];
                int siguiente = indicesRanking[j + 1];
                bool intercambiar = promedios[siguiente] > promedios[actual] ||
                    (promedios[siguiente] == promedios[actual] && asistencias[siguiente] > asistencias[actual]);
                if (intercambiar)
                {
                    indicesRanking[j] = siguiente;
                    indicesRanking[j + 1] = actual;
                }
            }
        }
    }

    private static void MostrarTop3ConEmpates(int[] grupo, int cantidadGrupo)
    {
        if (cantidadGrupo == 0)
        {
            Console.WriteLine("Sin estudiantes registrados");
            return;
        }

        int[] indicesRanking = new int[MAXIMO_ESTUDIANTES];
        for (int i = 0; i < cantidadGrupo; i++)
        {
            indicesRanking[i] = grupo[i];
        }
        OrdenarIndicesRanking(indicesRanking, cantidadGrupo);

        Console.WriteLine("Ranking top 3 (posiciones densas, incluye empates):");

        int posicion = 0;
        double promedioAnterior = -1.0;
        double asistenciaAnterior = -1.0;

        for (int i = 0; i < cantidadGrupo; i++)
        {
            int indice = indicesRanking[i];
            bool nuevoResultado = promedios[indice] != promedioAnterior || asistencias[indice] != asistenciaAnterior;
            if (nuevoResultado)
            {
                posicion++;
                promedioAnterior = promedios[indice];
                asistenciaAnterior = asistencias[indice];
            }

            if (posicion > 3)
            {
                break;
            }

            Console.WriteLine($"  Posición {posicion}: {carnets[indice]} | {nombresCompletos[indice]} | {facultades[indice]} | {carreras[indice]} | Promedio {FormatearDecimal(promedios[indice])} | Asistencia {FormatearDecimal(asistencias[indice])} % | {estadosGenerales[indice]}");
        }

        if (posicion < 3)
        {
            Console.WriteLine($"  (Solo existen {posicion} posición(es) diferentes en este grupo.)");
        }
    }

    private static void MostrarRankingsAcademicos()
    {
        MostrarTitulo("RANKINGS ACADÉMICOS");

        if (cantidadEstudiantes == 0)
        {
            MostrarAlerta("No hay estudiantes registrados. No se pueden generar rankings.");
            return;
        }

        int[] grupo = new int[MAXIMO_ESTUDIANTES];

        Console.WriteLine();
        Console.WriteLine(">>> RANKING DE LA UNIVERSIDAD");
        int cantidadGrupo = ObtenerGrupoUniversidad(grupo);
        MostrarTop3ConEmpates(grupo, cantidadGrupo);

        for (int f = 1; f <= CANTIDAD_FACULTADES; f++)
        {
            string facultad = ObtenerNombreFacultad(f);
            Console.WriteLine();
            Console.WriteLine($">>> RANKING DE LA FACULTAD: {facultad}");
            cantidadGrupo = ObtenerGrupoPorFacultad(facultad, grupo);
            MostrarTop3ConEmpates(grupo, cantidadGrupo);

            string[] carrerasFacultad = ObtenerCarrerasSegunFacultad(f);
            for (int c = 0; c < carrerasFacultad.Length; c++)
            {
                Console.WriteLine();
                Console.WriteLine($">>> RANKING DE LA CARRERA: {carrerasFacultad[c]} ({facultad})");
                cantidadGrupo = ObtenerGrupoPorFacultadYCarrera(facultad, carrerasFacultad[c], grupo);
                MostrarTop3ConEmpates(grupo, cantidadGrupo);
            }
        }
    }
}
