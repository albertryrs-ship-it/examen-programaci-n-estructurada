using System;
using System.Globalization;

class Program
{
    // Constantes y arreglos paralelos.
    private const int MAXIMO_ESTUDIANTES_POR_CARRERA = 50;
    private const int CANTIDAD_CARRERAS_CATALOGO = 40;
    private const int MAXIMO_ESTUDIANTES = MAXIMO_ESTUDIANTES_POR_CARRERA * CANTIDAD_CARRERAS_CATALOGO;
    private const int CANTIDAD_NOTAS = 3;
    private const double NOTA_MINIMA_APROBACION = 6.0;
    private const double ASISTENCIA_MINIMA_APROBACION = 75.0;
    private const int CORRELATIVO_INICIAL_CARNET = 601;
    private const int AÑO_INGRESO_MINIMO = 2020;
    private const int EDAD_MINIMA = 17;
    private const int EDAD_MAXIMA = 60;

    private static readonly string[] nombres = new string[MAXIMO_ESTUDIANTES];
    private static readonly string[] primerosApellidos = new string[MAXIMO_ESTUDIANTES];
    private static readonly string[] segundosApellidos = new string[MAXIMO_ESTUDIANTES];
    private static readonly string[] nombresCompletos = new string[MAXIMO_ESTUDIANTES];
    private static readonly int[] añosIngreso = new int[MAXIMO_ESTUDIANTES];
    private static readonly int[] edades = new int[MAXIMO_ESTUDIANTES];
    private static readonly string[] inicialesApellidos = new string[MAXIMO_ESTUDIANTES];
    private static readonly string[] carnets = new string[MAXIMO_ESTUDIANTES];
    private static readonly string[] generos = new string[MAXIMO_ESTUDIANTES];
    private static readonly double[] notas1 = new double[MAXIMO_ESTUDIANTES];
    private static readonly double[] notas2 = new double[MAXIMO_ESTUDIANTES];
    private static readonly double[] notas3 = new double[MAXIMO_ESTUDIANTES];
    private static readonly double[] promedios = new double[MAXIMO_ESTUDIANTES];
    private static readonly double[] asistencias = new double[MAXIMO_ESTUDIANTES];
    private static readonly string[] carreras = new string[MAXIMO_ESTUDIANTES];
    private static readonly string[] facultades = new string[MAXIMO_ESTUDIANTES];
    private static readonly string[] estadosNotas = new string[MAXIMO_ESTUDIANTES];
    private static readonly string[] estadosAsistencia = new string[MAXIMO_ESTUDIANTES];
    private static readonly string[] estadosGenerales = new string[MAXIMO_ESTUDIANTES];
    private static readonly bool[] notasRegistradas = new bool[MAXIMO_ESTUDIANTES]; // con notas

    private static int cantidadEstudiantes = 0;

    // Catálogo UNICAES I-2026.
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

    // Menú principal.
    static void Main()
    {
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
    }

    // Menú, alertas y utilidades de consola.
    private static void MostrarMenuPrincipal()
    {
        Console.WriteLine("SISTEMA INTEGRADOR DE GESTIÓN ACADÉMICA UNICAES");
        Console.WriteLine();
        Console.WriteLine("1. Registrar estudiante");
        Console.WriteLine("2. Registrar notas y asistencia");
        Console.WriteLine("3. Mostrar todos los estudiantes");
        Console.WriteLine("4. Buscar estudiante");
        Console.WriteLine("5. Modificar estudiante");
        Console.WriteLine("6. Eliminar estudiante");
        Console.WriteLine("7. Reporte general de la universidad");
        Console.WriteLine("8. Reportes de todas las facultades");
        Console.WriteLine("9. Reportes de todas las carreras");
        Console.WriteLine("10. Rankings académicos");
        Console.WriteLine("11. Salir");
        Console.WriteLine();
    }

    private static void LimpiarPantalla()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            Console.WriteLine();
        }
    }

    private static void PausarPantalla()
    {
        Console.WriteLine();
        Console.Write("Presione ENTER para continuar...");
        Console.ReadLine();
    }

    private static void MostrarAlerta(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[ALERTA] {mensaje}");
        Console.ResetColor();
    }

    private static void MostrarExito(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK] {mensaje}");
        Console.ResetColor();
    }

    private static void MostrarTitulo(string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(titulo);
    }

    private static void MostrarSeparador()
    {
        Console.WriteLine("--------------------------------------------------");
    }

    private static string FormatearDecimal(double valor)
    {
        return valor.ToString("0.00", CultureInfo.InvariantCulture);
    }

    // Lecturas validadas.
    private static string LeerLinea()
    {
        string linea = Console.ReadLine();
        return linea == null ? "" : linea.Trim();
    }

    private static string LeerTextoNoVacio(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = LeerLinea();
            if (texto.Length > 0)
            {
                return texto;
            }
            MostrarAlerta("El campo no puede quedar vacío. Intente nuevamente.");
        }
    }

    private static bool EsSoloLetrasYEspacios(string texto)
    {
        foreach (char caracter in texto)
        {
            if (!char.IsLetter(caracter) && caracter != ' ')
            {
                return false;
            }
        }
        return true;
    }

    private static string LeerTextoSoloLetras(string mensaje)
    {
        while (true)
        {
            string texto = LeerTextoNoVacio(mensaje);
            if (EsSoloLetrasYEspacios(texto))
            {
                return texto;
            }
            MostrarAlerta($"\"{texto}\" contiene números o símbolos. Solo se permiten letras y espacios.");
        }
    }

    private static void LeerNombreCompleto(string mensaje, out string nombresLeidos, out string primerApellido, out string segundoApellido)
    {
        while (true)
        {
            string texto = LeerTextoSoloLetras(mensaje);
            string[] palabras = texto.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (palabras.Length < 3)
            {
                MostrarAlerta("Debe ingresar al menos un nombre y dos apellidos (mínimo 3 palabras). Ejemplo: Julio Alberto Reyes Rios.");
                continue;
            }

            // Últimas dos palabras = apellidos.
            segundoApellido = palabras[palabras.Length - 1];
            primerApellido = palabras[palabras.Length - 2];
            nombresLeidos = string.Join(' ', palabras, 0, palabras.Length - 2);
            return;
        }
    }

    private static int LeerEnteroValido(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = LeerLinea();
            if (texto.Length == 0)
            {
                MostrarAlerta("Debe ingresar un número entero, el campo está vacío.");
                continue;
            }
            if (int.TryParse(texto, NumberStyles.Integer, CultureInfo.InvariantCulture, out int valor))
            {
                return valor;
            }
            MostrarAlerta($"\"{texto}\" no es un número entero válido. Intente nuevamente.");
        }
    }

    private static double LeerDecimalValido(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = LeerLinea();
            if (texto.Length == 0)
            {
                MostrarAlerta("Debe ingresar un número, el campo está vacío.");
                continue;
            }
            string normalizado = texto.Replace(',', '.');
            if (double.TryParse(normalizado, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor))
            {
                return valor;
            }
            MostrarAlerta($"\"{texto}\" no es un número válido. Intente nuevamente.");
        }
    }

    private static double LeerNotaValida(string mensaje)
    {
        while (true)
        {
            double nota = LeerDecimalValido(mensaje);
            if (nota >= 0.0 && nota <= 10.0)
            {
                return nota;
            }
            MostrarAlerta("La nota debe estar entre 0.0 y 10.0. Intente nuevamente.");
        }
    }

    private static double LeerAsistenciaValida(string mensaje)
    {
        while (true)
        {
            double asistencia = LeerDecimalValido(mensaje);
            if (asistencia >= 0.0 && asistencia <= 100.0)
            {
                return asistencia;
            }
            MostrarAlerta("La asistencia debe estar entre 0 y 100 por ciento. Intente nuevamente.");
        }
    }

    private static int LeerAñoIngresoValido(string mensaje)
    {
        int añoActual = DateTime.Now.Year;
        while (true)
        {
            int año = LeerEnteroValido(mensaje);
            if (año >= AÑO_INGRESO_MINIMO && año <= añoActual)
            {
                return año;
            }
            MostrarAlerta($"El año de ingreso debe estar entre {AÑO_INGRESO_MINIMO} y {añoActual} (año actual). Intente nuevamente.");
        }
    }

    private static int LeerEdadValida(string mensaje)
    {
        while (true)
        {
            int edad = LeerEnteroValido(mensaje);
            if (edad >= EDAD_MINIMA && edad <= EDAD_MAXIMA)
            {
                return edad;
            }
            MostrarAlerta($"La edad debe estar entre {EDAD_MINIMA} y {EDAD_MAXIMA} años. Intente nuevamente.");
        }
    }

    private static string LeerGeneroValido(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = LeerLinea();
            if (texto.Length == 0)
            {
                MostrarAlerta("El género no puede quedar vacío. Escriba únicamente M o F.");
                continue;
            }
            if (texto.Equals("M", StringComparison.OrdinalIgnoreCase))
            {
                return "Masculino";
            }
            if (texto.Equals("F", StringComparison.OrdinalIgnoreCase))
            {
                return "Femenino";
            }
            MostrarAlerta($"\"{texto}\" no es una opción válida. Escriba únicamente M (masculino) o F (femenino).");
        }
    }

    private static int LeerOpcionMenu(string mensaje, int minimo, int maximo)
    {
        while (true)
        {
            int opcion = LeerEnteroValido(mensaje);
            if (opcion >= minimo && opcion <= maximo)
            {
                return opcion;
            }
            MostrarAlerta($"La opción debe estar entre {minimo} y {maximo}. Intente nuevamente.");
        }
    }

    private static bool LeerConfirmacion(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = LeerLinea();
            if (texto.Equals("S", StringComparison.OrdinalIgnoreCase) || texto.Equals("SI", StringComparison.OrdinalIgnoreCase) || texto.Equals("SÍ", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            if (texto.Equals("N", StringComparison.OrdinalIgnoreCase) || texto.Equals("NO", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            MostrarAlerta("Respuesta no reconocida. Escriba S para sí o N para no.");
        }
    }

    // Carnet, promedio y estados.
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

    // Registrar estudiante (sin notas).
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

    // Registrar notas y asistencia.
    private static void RegistrarNotas()
    {
        MostrarTitulo("REGISTRAR NOTAS Y ASISTENCIA");

        if (cantidadEstudiantes == 0)
        {
            MostrarAlerta("No hay estudiantes registrados. Registre primero al estudiante con la opción 1.");
            return;
        }

        string carnet = LeerTextoNoVacio("Ingrese el carnet del estudiante: ");
        int indice = BuscarPorCarnet(carnet);
        if (indice == -1)
        {
            MostrarAlerta($"No existe ningún estudiante con el carnet \"{carnet}\". No se pueden registrar notas.");
            return;
        }

        if (notasRegistradas[indice])
        {
            MostrarAlerta($"El estudiante {nombresCompletos[indice]} ya tiene notas registradas. Para cambiarlas utilice la opción \"Modificar estudiante\".");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Registrando notas de: {nombresCompletos[indice]} ({carnets[indice]})");
        Console.WriteLine();

        notas1[indice] = LeerNotaValida("Nota 1 (0.0 a 10.0): ");
        notas2[indice] = LeerNotaValida("Nota 2 (0.0 a 10.0): ");
        notas3[indice] = LeerNotaValida("Nota 3 (0.0 a 10.0): ");
        asistencias[indice] = LeerAsistenciaValida("Porcentaje de asistencia (0 a 100): ");

        notasRegistradas[indice] = true;
        RecalcularDatosEstudiante(indice);

        Console.WriteLine();
        MostrarExito("Notas y asistencia registradas. El estudiante ya participa en reportes y rankings.");
        MostrarEstudiante(indice);
    }

    // Mostrar estudiantes.
    private static void MostrarTodosLosEstudiantes()
    {
        MostrarTitulo("TODOS LOS ESTUDIANTES");

        if (cantidadEstudiantes == 0)
        {
            MostrarAlerta("No hay estudiantes registrados.");
            return;
        }

        Console.WriteLine($"Total de estudiantes registrados: {cantidadEstudiantes}");
        for (int i = 0; i < cantidadEstudiantes; i++)
        {
            MostrarEstudiante(i);
        }
    }

    private static void MostrarEstudiante(int indice)
    {
        MostrarSeparador();
        Console.WriteLine($"Carnet:                {carnets[indice]}");
        Console.WriteLine($"Nombre completo:       {nombresCompletos[indice]}");
        Console.WriteLine($"Año de ingreso:        {añosIngreso[indice]}");
        Console.WriteLine($"Edad:                  {edades[indice]} años");
        Console.WriteLine($"Género:                {generos[indice]}");
        Console.WriteLine($"Facultad:              {facultades[indice]}");
        Console.WriteLine($"Carrera:               {carreras[indice]}");

        if (notasRegistradas[indice])
        {
            Console.WriteLine($"Nota 1:                {FormatearDecimal(notas1[indice])}");
            Console.WriteLine($"Nota 2:                {FormatearDecimal(notas2[indice])}");
            Console.WriteLine($"Nota 3:                {FormatearDecimal(notas3[indice])}");
            Console.WriteLine($"Promedio:              {FormatearDecimal(promedios[indice])}");
            Console.WriteLine($"Asistencia:            {FormatearDecimal(asistencias[indice])} %");
        }
        else
        {
            Console.WriteLine("Nota 1:                Sin registrar");
            Console.WriteLine("Nota 2:                Sin registrar");
            Console.WriteLine("Nota 3:                Sin registrar");
            Console.WriteLine("Promedio:              Sin registrar");
            Console.WriteLine("Asistencia:            Sin registrar");
        }

        Console.WriteLine($"Estado por notas:      {estadosNotas[indice]}");
        Console.WriteLine($"Estado por asistencia: {estadosAsistencia[indice]}");
        Console.WriteLine($"Estado general:        {estadosGenerales[indice]}");
    }

    // Buscar estudiante.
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

    // Modificar estudiante.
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

    // Eliminar estudiante.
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

    // Grupos y fórmulas (solo con notas).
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

    // Reportes de universidad, facultades y carreras.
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

    // Rankings top 3 (denso).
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
