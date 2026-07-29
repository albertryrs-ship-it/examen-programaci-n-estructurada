// Modificar estudiante.

internal partial class Program
{
    private static void ModificarEstudiante()
    {
        MostrarTitulo("MODIFICAR ESTUDIANTE");

        if (cantidadEstudiantes == 0)
        {
            MostrarAlerta("No hay estudiantes registrados para modificar.");
            return;
        }

        string carnet = LeerTextoNoVacio("Ingrese el carnet del estudiante a modificar: ");
        int indice = BuscarPorCarnet(carnet);
        if (indice == -1)
        {
            MostrarAlerta($"No existe ningún estudiante con el carnet \"{carnet}\". No se puede modificar.");
            return;
        }

        bool terminar = false;
        while (!terminar)
        {
            Console.WriteLine();
            Console.WriteLine("Datos actuales del estudiante:");
            MostrarEstudiante(indice);
            Console.WriteLine();
            Console.WriteLine("Campos disponibles para modificar:");
            Console.WriteLine("1. Nombre completo");
            Console.WriteLine("2. Año de ingreso");
            Console.WriteLine("3. Edad");
            Console.WriteLine("4. Género");
            Console.WriteLine("5. Nota 1");
            Console.WriteLine("6. Nota 2");
            Console.WriteLine("7. Nota 3");
            Console.WriteLine("8. Asistencia");
            Console.WriteLine("9. Facultad y carrera");
            Console.WriteLine("10. Terminar modificación");
            Console.WriteLine();
            int opcion = LeerOpcionMenu("Seleccione el campo a modificar: ", 1, 10);

            if (opcion >= 5 && opcion <= 8 && !notasRegistradas[indice])
            {
                MostrarAlerta("El estudiante todavía no tiene notas registradas. Regístrelas primero con la opción 2 del menú principal.");
                continue;
            }

            bool regenerarCarnet = false;
            switch (opcion)
            {
                case 1:
                    LeerNombreCompleto("Nuevo nombre completo (nombres y dos apellidos): ", out string nombresLeidos, out string primerApellido, out string segundoApellido);
                    nombres[indice] = nombresLeidos;
                    primerosApellidos[indice] = primerApellido;
                    segundosApellidos[indice] = segundoApellido;
                    regenerarCarnet = true;
                    break;
                case 2:
                    añosIngreso[indice] = LeerAñoIngresoValido($"Nuevo año de ingreso ({AÑO_INGRESO_MINIMO} a {DateTime.Now.Year}): ");
                    regenerarCarnet = true;
                    break;
                case 3:
                    edades[indice] = LeerEdadValida($"Nueva edad ({EDAD_MINIMA} a {EDAD_MAXIMA} años): ");
                    break;
                case 4:
                    generos[indice] = LeerGeneroValido("Nuevo género (M/F): ");
                    break;
                case 5:
                    notas1[indice] = LeerNotaValida("Nueva nota 1 (0.0 a 10.0): ");
                    break;
                case 6:
                    notas2[indice] = LeerNotaValida("Nueva nota 2 (0.0 a 10.0): ");
                    break;
                case 7:
                    notas3[indice] = LeerNotaValida("Nueva nota 3 (0.0 a 10.0): ");
                    break;
                case 8:
                    asistencias[indice] = LeerAsistenciaValida("Nueva asistencia (0 a 100): ");
                    break;
                case 9:
                    EditarFacultadYCarrera(indice);
                    continue;
                case 10:
                    terminar = true;
                    break;
            }

            if (terminar)
            {
                break;
            }

            if (regenerarCarnet)
            {
                string carnetAnterior = carnets[indice];
                inicialesApellidos[indice] = ObtenerIniciales(primerosApellidos[indice], segundosApellidos[indice]);
                string nuevoCarnet = GenerarCarnet(añosIngreso[indice], inicialesApellidos[indice], indice);

                if (ExisteCarnet(nuevoCarnet, indice))
                {
                    MostrarAlerta($"El carnet regenerado {nuevoCarnet} ya pertenece a otro estudiante. La modificación del carnet fue rechazada.");
                }
                else
                {
                    carnets[indice] = nuevoCarnet;
                    if (!carnetAnterior.Equals(nuevoCarnet, StringComparison.OrdinalIgnoreCase))
                    {
                        MostrarExito($"El carnet fue regenerado: {carnetAnterior} -> {nuevoCarnet}.");
                    }
                }
            }

            RecalcularDatosEstudiante(indice);
            MostrarExito("Campo actualizado y datos recalculados correctamente.");
        }

        Console.WriteLine();
        MostrarExito("Modificación finalizada. Datos finales del estudiante:");
        MostrarEstudiante(indice);
    }

    // Editar facultad y carrera (sin tocar carnet ni notas).
    private static void EditarFacultadYCarrera(int indice)
    {
        Console.WriteLine();
        Console.WriteLine($"Facultad actual: {facultades[indice]}");
        Console.WriteLine($"Carrera actual:  {carreras[indice]}");
        Console.WriteLine();
        Console.WriteLine("1. Conservar facultad y carrera");
        Console.WriteLine("2. Cambiar solamente la carrera");
        Console.WriteLine("3. Cambiar facultad y carrera");
        Console.WriteLine("0. Cancelar");
        Console.WriteLine();
        int opcion = LeerOpcionMenu("Seleccione una opción: ", 0, 3);

        if (opcion == 0 || opcion == 1)
        {
            MostrarAlerta("Se conservan la facultad y la carrera actuales.");
            return;
        }

        // Valores temporales hasta confirmar.
        string nuevaFacultad;
        string nuevaCarrera;

        if (opcion == 2)
        {
            nuevaFacultad = facultades[indice];
            int opcionFacultadActual = ObtenerOpcionFacultad(facultades[indice]);
            nuevaCarrera = SeleccionarCarrera(opcionFacultadActual);
        }
        else
        {
            int opcionFacultad = SeleccionarFacultad();
            nuevaFacultad = ObtenerNombreFacultad(opcionFacultad);
            nuevaCarrera = SeleccionarCarrera(opcionFacultad);
        }

        // Cupo solo si cambia de carrera.
        bool mismaCarrera = nuevaFacultad.Equals(facultades[indice], StringComparison.OrdinalIgnoreCase) &&
            nuevaCarrera.Equals(carreras[indice], StringComparison.OrdinalIgnoreCase);
        if (!mismaCarrera && ContarEstudiantesPorCarrera(nuevaFacultad, nuevaCarrera) >= MAXIMO_ESTUDIANTES_POR_CARRERA)
        {
            MostrarAlerta($"La carrera \"{nuevaCarrera}\" de la {nuevaFacultad} ya alcanzó el máximo de {MAXIMO_ESTUDIANTES_POR_CARRERA} estudiantes. Se conservan la facultad y la carrera originales.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Facultad anterior: {facultades[indice]}");
        Console.WriteLine($"Carrera anterior:  {carreras[indice]}");
        Console.WriteLine();
        Console.WriteLine($"Nueva facultad:    {nuevaFacultad}");
        Console.WriteLine($"Nueva carrera:     {nuevaCarrera}");
        Console.WriteLine();

        if (!LeerConfirmacion("¿Confirma los cambios? (S/N): "))
        {
            MostrarAlerta("Cambio cancelado. Se conservan la facultad y la carrera originales.");
            return;
        }

        facultades[indice] = nuevaFacultad;
        carreras[indice] = nuevaCarrera;
        MostrarExito("Facultad y carrera actualizadas. El carnet, las notas y los estados académicos no cambian.");
    }
}
