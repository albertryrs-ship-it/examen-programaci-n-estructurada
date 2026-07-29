// Menú principal.

bool salir = false;
while (!salir)
{
    LimpiarPantalla();
    MostrarMenuPrincipal();
    int opcion = LeerOpcionMenu("Seleccione una opción: ", 1, 11);

    switch (opcion)
    {
        case 1:
            RegistrarEstudiante();
            break;
        case 2:
            RegistrarNotas();
            break;
        case 3:
            MostrarTodosLosEstudiantes();
            break;
        case 4:
            BuscarEstudiante();
            break;
        case 5:
            ModificarEstudiante();
            break;
        case 6:
            EliminarEstudiante();
            break;
        case 7:
            MostrarReporteUniversidad();
            break;
        case 8:
            MostrarReportesTodasLasFacultades();
            break;
        case 9:
            MostrarReportesTodasLasCarreras();
            break;
        case 10:
            MostrarRankingsAcademicos();
            break;
        case 11:
            salir = true;
            Console.WriteLine();
            Console.WriteLine("Gracias por utilizar el sistema. Toda la información registrada se ha perdido.");
            break;
    }

    if (!salir)
    {
        PausarPantalla();
    }
}
