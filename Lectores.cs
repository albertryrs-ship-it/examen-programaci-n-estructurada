// Lecturas validadas.

using System.Globalization;

internal partial class Program
{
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
}
