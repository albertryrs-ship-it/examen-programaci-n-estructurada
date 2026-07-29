// Reportes de universidad, facultades y carreras.

internal partial class Program
{
    private static void MostrarEstadisticasGrupo(int[] grupo, int cantidadGrupo)
    {
        Console.WriteLine($"Cantidad de estudiantes (con notas):   {cantidadGrupo}");
        Console.WriteLine($"Promedio general:                      {FormatearDecimal(CalcularPromedioGrupo(grupo, cantidadGrupo))}");

        double promedioMasAlto = promedios[grupo[0]];
        double promedioMasBajo = promedios[grupo[0]];
        for (int i = 1; i < cantidadGrupo; i++)
        {
            if (promedios[grupo[i]] > promedioMasAlto)
            {
                promedioMasAlto = promedios[grupo[i]];
            }
            if (promedios[grupo[i]] < promedioMasBajo)
            {
                promedioMasBajo = promedios[grupo[i]];
            }
        }
        Console.WriteLine($"Promedio más alto:                     {FormatearDecimal(promedioMasAlto)}");
        Console.WriteLine($"Promedio más bajo:                     {FormatearDecimal(promedioMasBajo)}");

        Console.WriteLine();
        MostrarMejoresEstudiantes(grupo, cantidadGrupo);
        Console.WriteLine();
        MostrarPeoresEstudiantes(grupo, cantidadGrupo);
        Console.WriteLine();

        int aprobadosNotas = 0;
        int aprobadosAsistencia = 0;
        int aprobadosGeneral = 0;
        for (int i = 0; i < cantidadGrupo; i++)
        {
            int indice = grupo[i];
            if (estadosNotas[indice] == "Aprobado")
            {
                aprobadosNotas++;
            }
            if (estadosAsistencia[indice] == "Aprobado")
            {
                aprobadosAsistencia++;
            }
            if (estadosGenerales[indice] == "Aprobado")
            {
                aprobadosGeneral++;
            }
        }

        int reprobadosNotas = cantidadGrupo - aprobadosNotas;
        int reprobadosAsistencia = cantidadGrupo - aprobadosAsistencia;
        int reprobadosGeneral = cantidadGrupo - aprobadosGeneral;

        Console.WriteLine($"Aprobados por notas:                   {aprobadosNotas}");
        Console.WriteLine($"Reprobados por notas:                  {reprobadosNotas}");
        Console.WriteLine($"Porcentaje de aprobación por notas:    {FormatearDecimal(CalcularPorcentaje(aprobadosNotas, cantidadGrupo))} %");
        Console.WriteLine($"Porcentaje de reprobación por notas:   {FormatearDecimal(CalcularPorcentaje(reprobadosNotas, cantidadGrupo))} %");
        Console.WriteLine($"Aprobados por asistencia:              {aprobadosAsistencia}");
        Console.WriteLine($"Reprobados por asistencia:             {reprobadosAsistencia}");
        Console.WriteLine($"Porcentaje de aprobación asistencia:   {FormatearDecimal(CalcularPorcentaje(aprobadosAsistencia, cantidadGrupo))} %");
        Console.WriteLine($"Porcentaje de reprobación asistencia:  {FormatearDecimal(CalcularPorcentaje(reprobadosAsistencia, cantidadGrupo))} %");
        Console.WriteLine($"Aprobados en estado general:           {aprobadosGeneral}");
        Console.WriteLine($"Reprobados en estado general:          {reprobadosGeneral}");
        Console.WriteLine($"Porcentaje de aprobación general:      {FormatearDecimal(CalcularPorcentaje(aprobadosGeneral, cantidadGrupo))} %");
        Console.WriteLine($"Porcentaje de reprobación general:     {FormatearDecimal(CalcularPorcentaje(reprobadosGeneral, cantidadGrupo))} %");

        Console.WriteLine();
        MostrarPromediosPorGenero(grupo, cantidadGrupo);
    }

    private static void MostrarPromediosPorGenero(int[] grupo, int cantidadGrupo)
    {
        Console.WriteLine("Promedio por género:");

        double sumaMasculino = 0.0;
        int cantidadMasculino = 0;
        double sumaFemenino = 0.0;
        int cantidadFemenino = 0;

        for (int i = 0; i < cantidadGrupo; i++)
        {
            int indice = grupo[i];
            if (generos[indice] == "Masculino")
            {
                sumaMasculino += promedios[indice];
                cantidadMasculino++;
            }
            else if (generos[indice] == "Femenino")
            {
                sumaFemenino += promedios[indice];
                cantidadFemenino++;
            }
        }

        if (cantidadMasculino > 0)
        {
            Console.WriteLine($"  Masculino ({cantidadMasculino} estudiantes): {FormatearDecimal(sumaMasculino / cantidadMasculino)}");
        }
        else
        {
            Console.WriteLine("  Masculino: sin estudiantes en este grupo.");
        }

        if (cantidadFemenino > 0)
        {
            Console.WriteLine($"  Femenino ({cantidadFemenino} estudiantes): {FormatearDecimal(sumaFemenino / cantidadFemenino)}");
        }
        else
        {
            Console.WriteLine("  Femenino: sin estudiantes en este grupo.");
        }
    }

    private static void MostrarMejoresEstudiantes(int[] grupo, int cantidadGrupo)
    {
        double mejorPromedio = promedios[grupo[0]];
        double mejorAsistencia = asistencias[grupo[0]];

        for (int i = 1; i < cantidadGrupo; i++)
        {
            int indice = grupo[i];
            if (promedios[indice] > mejorPromedio ||
                (promedios[indice] == mejorPromedio && asistencias[indice] > mejorAsistencia))
            {
                mejorPromedio = promedios[indice];
                mejorAsistencia = asistencias[indice];
            }
        }

        Console.WriteLine("Mejor estudiante (o empatados):");
        for (int i = 0; i < cantidadGrupo; i++)
        {
            int indice = grupo[i];
            if (promedios[indice] == mejorPromedio && asistencias[indice] == mejorAsistencia)
            {
                Console.WriteLine($"  {carnets[indice]} | {nombresCompletos[indice]} | Promedio {FormatearDecimal(promedios[indice])} | Asistencia {FormatearDecimal(asistencias[indice])} %");
            }
        }
    }

    private static void MostrarPeoresEstudiantes(int[] grupo, int cantidadGrupo)
    {
        double peorPromedio = promedios[grupo[0]];
        double peorAsistencia = asistencias[grupo[0]];

        for (int i = 1; i < cantidadGrupo; i++)
        {
            int indice = grupo[i];
            if (promedios[indice] < peorPromedio ||
                (promedios[indice] == peorPromedio && asistencias[indice] < peorAsistencia))
            {
                peorPromedio = promedios[indice];
                peorAsistencia = asistencias[indice];
            }
        }

        Console.WriteLine("Peor estudiante (o empatados):");
        for (int i = 0; i < cantidadGrupo; i++)
        {
            int indice = grupo[i];
            if (promedios[indice] == peorPromedio && asistencias[indice] == peorAsistencia)
            {
                Console.WriteLine($"  {carnets[indice]} | {nombresCompletos[indice]} | Promedio {FormatearDecimal(promedios[indice])} | Asistencia {FormatearDecimal(asistencias[indice])} %");
            }
        }
    }

    private static void MostrarReporteUniversidad()
    {
        MostrarTitulo("REPORTE GENERAL DE LA UNIVERSIDAD");

        if (cantidadEstudiantes == 0)
        {
            MostrarAlerta("No hay estudiantes registrados. No se pueden calcular estadísticas.");
            return;
        }

        int[] grupo = new int[MAXIMO_ESTUDIANTES];
        int cantidadGrupo = ObtenerGrupoUniversidad(grupo);

        if (cantidadGrupo == 0)
        {
            MostrarAlerta("Hay estudiantes registrados, pero ninguno tiene notas registradas. Use la opción 2 del menú para registrarlas.");
            return;
        }

        MostrarEstadisticasGrupo(grupo, cantidadGrupo);

        int[] grupoAuxiliar = new int[MAXIMO_ESTUDIANTES];

        Console.WriteLine();
        Console.WriteLine("Cantidad de estudiantes por facultad (con notas registradas):");
        for (int f = 1; f <= CANTIDAD_FACULTADES; f++)
        {
            string facultad = ObtenerNombreFacultad(f);
            int cantidadFacultad = ObtenerGrupoPorFacultad(facultad, grupoAuxiliar);
            Console.WriteLine($"  {facultad}: {cantidadFacultad}");
        }

        Console.WriteLine();
        Console.WriteLine("Cantidad de estudiantes por carrera (con notas registradas):");
        for (int f = 1; f <= CANTIDAD_FACULTADES; f++)
        {
            string facultad = ObtenerNombreFacultad(f);
            string[] carrerasFacultad = ObtenerCarrerasSegunFacultad(f);
            for (int c = 0; c < carrerasFacultad.Length; c++)
            {
                int cantidadCarrera = ObtenerGrupoPorFacultadYCarrera(facultad, carrerasFacultad[c], grupoAuxiliar);
                Console.WriteLine($"  {carrerasFacultad[c]} ({facultad}): {cantidadCarrera}");
            }
        }

        Console.WriteLine();
        MostrarTop3ConEmpates(grupo, cantidadGrupo);
    }

    private static void MostrarReportesTodasLasFacultades()
    {
        MostrarTitulo("REPORTES DE TODAS LAS FACULTADES");

        for (int f = 1; f <= CANTIDAD_FACULTADES; f++)
        {
            MostrarReporteFacultad(f);
        }
    }

    private static void MostrarReporteFacultad(int opcionFacultad)
    {
        string facultad = ObtenerNombreFacultad(opcionFacultad);

        Console.WriteLine();
        Console.WriteLine($"FACULTAD: {facultad}");

        int[] grupo = new int[MAXIMO_ESTUDIANTES];
        int cantidadGrupo = ObtenerGrupoPorFacultad(facultad, grupo);

        if (cantidadGrupo == 0)
        {
            Console.WriteLine("Sin estudiantes registrados");
            return;
        }

        MostrarEstadisticasGrupo(grupo, cantidadGrupo);

        Console.WriteLine();
        Console.WriteLine("Cantidad de estudiantes por carrera de la facultad:");
        string[] carrerasFacultad = ObtenerCarrerasSegunFacultad(opcionFacultad);
        int[] grupoAuxiliar = new int[MAXIMO_ESTUDIANTES];
        for (int c = 0; c < carrerasFacultad.Length; c++)
        {
            int contador = ObtenerGrupoPorFacultadYCarrera(facultad, carrerasFacultad[c], grupoAuxiliar);
            Console.WriteLine($"  {carrerasFacultad[c]}: {contador}");
        }

        Console.WriteLine();
        MostrarTop3ConEmpates(grupo, cantidadGrupo);
    }

    private static void MostrarReportesTodasLasCarreras()
    {
        MostrarTitulo("REPORTES DE TODAS LAS CARRERAS");

        for (int f = 1; f <= CANTIDAD_FACULTADES; f++)
        {
            string[] carrerasFacultad = ObtenerCarrerasSegunFacultad(f);
            for (int c = 0; c < carrerasFacultad.Length; c++)
            {
                MostrarReporteCarrera(f, carrerasFacultad[c]);
            }
        }
    }

    private static void MostrarReporteCarrera(int opcionFacultad, string carrera)
    {
        string facultad = ObtenerNombreFacultad(opcionFacultad);

        Console.WriteLine();
        Console.WriteLine($"CARRERA: {carrera}");
        Console.WriteLine($"Facultad a la que pertenece: {facultad}");

        int[] grupo = new int[MAXIMO_ESTUDIANTES];
        int cantidadGrupo = ObtenerGrupoPorFacultadYCarrera(facultad, carrera, grupo);

        if (cantidadGrupo == 0)
        {
            Console.WriteLine("Sin estudiantes registrados");
            return;
        }

        MostrarEstadisticasGrupo(grupo, cantidadGrupo);

        Console.WriteLine();
        MostrarTop3ConEmpates(grupo, cantidadGrupo);
    }
}
