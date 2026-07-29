// Registrar estudiante (sin notas).

internal partial class Program
{
    private static void RegistrarEstudiante()
    {
        MostrarTitulo("REGISTRAR ESTUDIANTE");

        if (cantidadEstudiantes >= MAXIMO_ESTUDIANTES)
        {
            MostrarAlerta($"Capacidad máxima alcanzada: no es posible registrar más de {MAXIMO_ESTUDIANTES} estudiantes en total.");
            return;
        }

        int indice = cantidadEstudiantes;

        LeerNombreCompleto("Nombre completo (nombres y dos apellidos): ", out string nombresLeidos, out string primerApellido, out string segundoApellido);
        nombres[indice] = nombresLeidos;
        primerosApellidos[indice] = primerApellido;
        segundosApellidos[indice] = segundoApellido;
        añosIngreso[indice] = LeerAñoIngresoValido($"Año de ingreso ({AÑO_INGRESO_MINIMO} a {DateTime.Now.Year}): ");
        edades[indice] = LeerEdadValida($"Edad ({EDAD_MINIMA} a {EDAD_MAXIMA} años): ");
        generos[indice] = LeerGeneroValido("Género (M/F): ");

        int opcionFacultad = SeleccionarFacultad();
        string facultadSeleccionada = ObtenerNombreFacultad(opcionFacultad);
        string carreraSeleccionada = SeleccionarCarrera(opcionFacultad);

        if (ContarEstudiantesPorCarrera(facultadSeleccionada, carreraSeleccionada) >= MAXIMO_ESTUDIANTES_POR_CARRERA)
        {
            MostrarAlerta($"La carrera \"{carreraSeleccionada}\" de la {facultadSeleccionada} ya alcanzó el máximo de {MAXIMO_ESTUDIANTES_POR_CARRERA} estudiantes. Registro cancelado.");
            return;
        }

        facultades[indice] = facultadSeleccionada;
        carreras[indice] = carreraSeleccionada;

        // Notas pendientes (opción 2).
        notas1[indice] = 0.0;
        notas2[indice] = 0.0;
        notas3[indice] = 0.0;
        asistencias[indice] = 0.0;
        notasRegistradas[indice] = false;

        inicialesApellidos[indice] = ObtenerIniciales(primerosApellidos[indice], segundosApellidos[indice]);
        carnets[indice] = GenerarCarnet(añosIngreso[indice], inicialesApellidos[indice], -1);
        RecalcularDatosEstudiante(indice);

        cantidadEstudiantes++;

        Console.WriteLine();
        MostrarExito($"Estudiante registrado correctamente con el carnet {carnets[indice]}.");
        MostrarAlerta("Las notas y la asistencia quedan pendientes. Regístrelas con la opción 2 del menú principal.");
        MostrarEstudiante(indice);
    }
}
