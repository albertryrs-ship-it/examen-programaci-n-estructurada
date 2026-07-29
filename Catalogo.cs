// Catálogo UNICAES I-2026.

internal partial class Program
{
    private const int CANTIDAD_FACULTADES = 5;

    private static readonly string[] facultadesCatalogo =
    {
        "Facultad de Ciencias Empresariales",
        "Facultad de Ingeniería y Arquitectura",
        "Facultad de Ciencias y Humanidades",
        "Facultad de Ciencias de la Salud",
        "Facultad Multidisciplinaria de Ilobasco"
    };

    private static readonly string[] carrerasEmpresariales =
    {
        "Licenciatura en Administración de Empresas",
        "Licenciatura en Contaduría Pública",
        "Licenciatura en Mercadeo y Negocios Internacionales",
        "Licenciatura en Gestión de Negocios Digitales",
        "Licenciatura en Relaciones Internacionales y Comercio Exterior",
        "Licenciatura en Gastronomía y Hostelería",
        "Licenciatura en Logística y Operaciones",
        "Técnico en Gestión de Ventas"
    };

    private static readonly string[] carrerasIngenieriaArquitectura =
    {
        "Ingeniería Química",
        "Ingeniería Mecánica",
        "Ingeniería en Desarrollo de Software",
        "Ingeniería en Telecomunicaciones y Redes",
        "Arquitectura",
        "Ingeniería Civil",
        "Ingeniería en Sistemas Informáticos",
        "Ingeniería Agronómica",
        "Ingeniería Industrial",
        "Ingeniería Eléctrica",
        "Ingeniería en Tecnología y Procesamiento de Alimentos",
        "Técnico en Textiles"
    };

    private static readonly string[] carrerasCienciasHumanidades =
    {
        "Licenciatura en Diseño Gráfico Publicitario",
        "Licenciatura en Ciencias Jurídicas",
        "Licenciatura en Periodismo y Comunicación Audiovisual",
        "Licenciatura en Idioma Inglés",
        "Licenciatura en Ciencias Religiosas"
    };

    private static readonly string[] carrerasCienciasSalud =
    {
        "Doctorado en Medicina",
        "Licenciatura en Enfermería",
        "Técnico en Enfermería",
        "Licenciatura en Nutrición y Dietética",
        "Licenciatura en Química y Farmacia"
    };

    private static readonly string[] carrerasIlobasco =
    {
        "Ingeniería en Desarrollo de Software",
        "Ingeniería en Sistemas Informáticos",
        "Licenciatura en Idioma Inglés",
        "Licenciatura en Mercadeo y Negocios Internacionales",
        "Licenciatura en Enfermería",
        "Técnico en Enfermería",
        "Licenciatura en Administración de Empresas",
        "Ingeniería en Tecnología y Procesamiento de Alimentos",
        "Técnico en Lácteos y Cárnicos",
        "Técnico en Gestión y Desarrollo Turístico"
    };

    private static string[] ObtenerCarrerasSegunFacultad(int opcionFacultad)
    {
        switch (opcionFacultad)
        {
            case 1:
                return carrerasEmpresariales;
            case 2:
                return carrerasIngenieriaArquitectura;
            case 3:
                return carrerasCienciasHumanidades;
            case 4:
                return carrerasCienciasSalud;
            default:
                return carrerasIlobasco;
        }
    }

    private static string ObtenerNombreFacultad(int opcionFacultad)
    {
        return facultadesCatalogo[opcionFacultad - 1];
    }

    // Opción 1-5, o -1 si no está en el catálogo.
    private static int ObtenerOpcionFacultad(string facultad)
    {
        for (int f = 0; f < CANTIDAD_FACULTADES; f++)
        {
            if (facultadesCatalogo[f].Equals(facultad, StringComparison.OrdinalIgnoreCase))
            {
                return f + 1;
            }
        }
        return -1;
    }

    private static bool CarreraPerteneceAFacultad(int opcionFacultad, string carrera)
    {
        string[] carrerasFacultad = ObtenerCarrerasSegunFacultad(opcionFacultad);
        for (int c = 0; c < carrerasFacultad.Length; c++)
        {
            if (carrerasFacultad[c].Equals(carrera, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    private static void MostrarMenuFacultades()
    {
        Console.WriteLine("Seleccione la facultad:");
        for (int f = 0; f < CANTIDAD_FACULTADES; f++)
        {
            Console.WriteLine($"{f + 1}. {facultadesCatalogo[f]}");
        }
        Console.WriteLine();
    }

    private static void MostrarCarrerasSegunFacultad(int opcionFacultad)
    {
        string[] carrerasFacultad = ObtenerCarrerasSegunFacultad(opcionFacultad);
        Console.WriteLine($"Seleccione la carrera de {ObtenerNombreFacultad(opcionFacultad)}:");
        for (int c = 0; c < carrerasFacultad.Length; c++)
        {
            Console.WriteLine($"{c + 1}. {carrerasFacultad[c]}");
        }
        Console.WriteLine();
    }

    private static int SeleccionarFacultad()
    {
        Console.WriteLine();
        MostrarMenuFacultades();
        return LeerOpcionMenu("Opción de facultad: ", 1, CANTIDAD_FACULTADES);
    }

    private static string SeleccionarCarrera(int opcionFacultad)
    {
        Console.WriteLine();
        MostrarCarrerasSegunFacultad(opcionFacultad);
        string[] carrerasFacultad = ObtenerCarrerasSegunFacultad(opcionFacultad);
        int opcionCarrera = LeerOpcionMenu("Opción de carrera: ", 1, carrerasFacultad.Length);
        return carrerasFacultad[opcionCarrera - 1];
    }
}
