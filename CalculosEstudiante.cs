// Carnet, promedio y estados.

internal partial class Program
{
    private static void ConstruirNombreCompleto(int indice)
    {
        nombresCompletos[indice] = nombres[indice] + " " + primerosApellidos[indice] + " " + segundosApellidos[indice];
    }

    private static string ObtenerIniciales(string primerApellido, string segundoApellido)
    {
        string inicial1 = primerApellido.Substring(0, 1).ToUpperInvariant();
        string inicial2 = segundoApellido.Substring(0, 1).ToUpperInvariant();
        return inicial1 + inicial2;
    }

    private static int ContarCoincidenciasCarnet(int año, string iniciales, int indiceIgnorado)
    {
        string prefijo = año.ToString() + "-" + iniciales + "-";
        int coincidencias = 0;
        for (int i = 0; i < cantidadEstudiantes; i++)
        {
            if (i == indiceIgnorado)
            {
                continue;
            }
            if (carnets[i] != null && carnets[i].StartsWith(prefijo, StringComparison.OrdinalIgnoreCase))
            {
                coincidencias++;
            }
        }
        return coincidencias;
    }

    private static bool ExisteCarnet(string carnet, int indiceIgnorado)
    {
        for (int i = 0; i < cantidadEstudiantes; i++)
        {
            if (i == indiceIgnorado)
            {
                continue;
            }
            if (carnets[i] != null && carnets[i].Equals(carnet, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    private static string GenerarCarnet(int año, string iniciales, int indiceIgnorado)
    {
        int correlativo = CORRELATIVO_INICIAL_CARNET + ContarCoincidenciasCarnet(año, iniciales, indiceIgnorado);
        string carnet = año.ToString() + "-" + iniciales + "-" + correlativo.ToString();

        // Evita carnets duplicados tras eliminaciones.
        while (ExisteCarnet(carnet, indiceIgnorado))
        {
            correlativo++;
            carnet = año.ToString() + "-" + iniciales + "-" + correlativo.ToString();
        }
        return carnet;
    }

    private static void CalcularPromedio(int indice)
    {
        promedios[indice] = (notas1[indice] + notas2[indice] + notas3[indice]) / CANTIDAD_NOTAS;
    }

    private static void CalcularEstadoNotas(int indice)
    {
        estadosNotas[indice] = promedios[indice] >= NOTA_MINIMA_APROBACION ? "Aprobado" : "Reprobado";
    }

    private static void CalcularEstadoAsistencia(int indice)
    {
        estadosAsistencia[indice] = asistencias[indice] >= ASISTENCIA_MINIMA_APROBACION ? "Aprobado" : "Reprobado";
    }

    private static void CalcularEstadoGeneral(int indice)
    {
        bool aprobado = promedios[indice] >= NOTA_MINIMA_APROBACION && asistencias[indice] >= ASISTENCIA_MINIMA_APROBACION;
        estadosGenerales[indice] = aprobado ? "Aprobado" : "Reprobado";
    }

    private static void RecalcularDatosEstudiante(int indice)
    {
        ConstruirNombreCompleto(indice);

        if (!notasRegistradas[indice])
        {
            // Pendiente: sin notas.
            promedios[indice] = 0.0;
            estadosNotas[indice] = "Pendiente";
            estadosAsistencia[indice] = "Pendiente";
            estadosGenerales[indice] = "Pendiente";
            return;
        }

        CalcularPromedio(indice);
        CalcularEstadoNotas(indice);
        CalcularEstadoAsistencia(indice);
        CalcularEstadoGeneral(indice);
    }
}
