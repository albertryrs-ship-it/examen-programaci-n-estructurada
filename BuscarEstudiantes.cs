// Buscar estudiante.

internal partial class Program
{
    private static void BuscarEstudiante()
    {
        MostrarTitulo("BUSCAR ESTUDIANTE");

        if (cantidadEstudiantes == 0)
        {
            MostrarAlerta("No hay estudiantes registrados para buscar.");
            return;
        }

        Console.WriteLine("1. Buscar por carnet (búsqueda exacta)");
        Console.WriteLine("2. Buscar por nombre (coincidencia parcial)");
        Console.WriteLine("3. Buscar por facultad");
        Console.WriteLine("4. Buscar por carrera");
        Console.WriteLine();
        int opcion = LeerOpcionMenu("Seleccione el tipo de búsqueda: ", 1, 4);

        switch (opcion)
        {
            case 1:
            {
                string carnet = LeerTextoNoVacio("Ingrese el carnet: ");
                int indice = BuscarPorCarnet(carnet);
                if (indice == -1)
                {
                    MostrarAlerta($"No se encontró ningún estudiante con el carnet \"{carnet}\".");
                }
                else
                {
                    MostrarEstudiante(indice);
                }
                break;
            }
            case 2:
            {
                string nombre = LeerTextoNoVacio("Ingrese el nombre o parte del nombre: ");
                int resultados = 0;
                for (int i = 0; i < cantidadEstudiantes; i++)
                {
                    if (nombresCompletos[i].Contains(nombre, StringComparison.OrdinalIgnoreCase))
                    {
                        MostrarEstudiante(i);
                        resultados++;
                    }
                }
                if (resultados == 0)
                {
                    MostrarAlerta($"No se encontraron estudiantes cuyo nombre contenga \"{nombre}\".");
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine($"Coincidencias encontradas: {resultados}");
                }
                break;
            }
            case 3:
            {
                int opcionFacultad = SeleccionarFacultad();
                string facultad = ObtenerNombreFacultad(opcionFacultad);
                int resultados = 0;
                for (int i = 0; i < cantidadEstudiantes; i++)
                {
                    if (facultades[i].Equals(facultad, StringComparison.OrdinalIgnoreCase))
                    {
                        MostrarEstudiante(i);
                        resultados++;
                    }
                }
                if (resultados == 0)
                {
                    MostrarAlerta($"No se encontraron estudiantes en la facultad \"{facultad}\".");
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine($"Estudiantes encontrados: {resultados}");
                }
                break;
            }
            case 4:
            {
                // Busca por facultad + carrera (nombres repetidos).
                int opcionFacultad = SeleccionarFacultad();
                string facultad = ObtenerNombreFacultad(opcionFacultad);
                string carrera = SeleccionarCarrera(opcionFacultad);
                int resultados = 0;
                for (int i = 0; i < cantidadEstudiantes; i++)
                {
                    if (facultades[i].Equals(facultad, StringComparison.OrdinalIgnoreCase) &&
                        carreras[i].Equals(carrera, StringComparison.OrdinalIgnoreCase))
                    {
                        MostrarEstudiante(i);
                        resultados++;
                    }
                }
                if (resultados == 0)
                {
                    MostrarAlerta($"No se encontraron estudiantes en la carrera \"{carrera}\" de la {facultad}.");
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine($"Estudiantes encontrados: {resultados}");
                }
                break;
            }
        }
    }

    private static int BuscarPorCarnet(string carnet)
    {
        for (int i = 0; i < cantidadEstudiantes; i++)
        {
            if (carnets[i].Equals(carnet, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }
        return -1;
    }
}
