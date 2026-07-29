// Constantes y arreglos paralelos.

internal partial class Program
{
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
}
