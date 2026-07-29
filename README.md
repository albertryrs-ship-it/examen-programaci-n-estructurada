# Sistema Integrador de Gestión Académica - La Única ES

Aplicación de consola en C# (.NET 8) que administra la información académica de los estudiantes durante un ciclo, con un máximo de 50 estudiantes por carrera (2000 en total considerando las 40 carreras del catálogo), usando únicamente programación estructurada y arreglos paralelos. Los datos viven solo en memoria: al cerrar el programa se pierden.

La facultad y la carrera se seleccionan desde el catálogo oficial de UNICAES para el ciclo I-2026 (5 facultades y 40 carreras) mediante menús numéricos dependientes; nunca se escriben como texto libre.

## Requisitos del entorno

- SDK de .NET 8 (`dotnet --list-sdks` debe mostrar una versión 8.x).
- Cualquier terminal (Linux, Windows o macOS).

## Compilar y ejecutar

```bash
dotnet build
dotnet run
```

## Estructura de la entrega

El código está dividido en un archivo por módulo. Todos los módulos amplían la misma clase técnica parcial `Program` (la que el compilador genera para las instrucciones de nivel superior) con métodos y datos estáticos; no se crean clases de dominio, objetos ni `struct`.

| Archivo | Contenido |
|---|---|
| `Program.cs` | Solo el ciclo del menú principal (instrucciones de nivel superior). |
| `Datos.cs` | Constantes del sistema y arreglos paralelos compartidos. |
| `Catalogo.cs` | Catálogo oficial de facultades y carreras (UNICAES I-2026) y menús dependientes. |
| `Pantalla.cs` | Menú, alertas, títulos y utilidades de consola. |
| `Lectores.cs` | Lecturas de consola validadas con alertas personalizadas. |
| `CalculosEstudiante.cs` | Nombre completo, iniciales, carnet, promedio y estados. |
| `RegistroEstudiantes.cs` | RF-01: registrar estudiante (sin notas) con el catálogo. |
| `RegistroNotas.cs` | Registro de notas y asistencia por carnet. |
| `MostrarEstudiantes.cs` | RF-02: mostrar estudiantes. |
| `BuscarEstudiantes.cs` | RF-03: búsquedas por carnet, nombre, facultad y carrera. |
| `ModificarEstudiantes.cs` | RF-04: modificar estudiante, con edición conjunta de facultad y carrera. |
| `EliminarEstudiantes.cs` | RF-05: eliminar estudiante y desplazar arreglos. |
| `Grupos.cs` | Grupos por facultad y por facultad+carrera, y fórmulas compartidas. |
| `Reportes.cs` | Reportes de universidad, facultades y carreras (catálogo completo). |
| `Rankings.cs` | Rankings top 3 con ranking denso y empates. |
| `SistemaGestionAcademica.csproj` | Proyecto de consola para .NET 8. |
| `docs/casos-prueba.md` | Casos de prueba manuales ejecutados y sus resultados. |
| `Sistema_Gestion_Academica_UNICAES_Actualizado.md` | Especificación actualizada del sistema. |
| `Catalogo_Facultades_Carreras_UNICAES_2026.md` | Catálogo de referencia de facultades y carreras. |

## Funcionalidad

1. **Registrar estudiante**: solicita el nombre completo en un solo campo (mínimo 3 palabras: las dos últimas se toman como apellidos y el resto como nombres), año de ingreso (desde 2020 hasta el año actual), edad (17 a 60), género (solo M o F) y, mediante menús numéricos, la facultad y una carrera perteneciente a ella. Las notas y la asistencia NO se piden aquí: el estudiante queda con estado "Pendiente".
2. **Registrar notas y asistencia**: localiza al estudiante por carnet y captura las tres notas (0 a 10) y la asistencia (0 a 100). Si el estudiante ya tiene notas, se rechaza con alerta (los cambios se hacen en "Modificar estudiante"). Al registrarlas se calculan promedio y estados, y el estudiante entra a reportes y rankings.
3. **Mostrar todos los estudiantes**: ficha completa de cada registro; los pendientes muestran "Sin registrar" en notas y "Pendiente" en estados.
4. **Buscar estudiante**: por carnet (exacta), nombre (parcial), facultad (menú del catálogo) o carrera (menú dependiente de la facultad, para no mezclar carreras homónimas de distintas facultades); las comparaciones ignoran mayúsculas y minúsculas.
5. **Modificar estudiante**: se localiza por carnet; permite cambiar cualquier campo. Las notas y la asistencia solo pueden modificarse si ya fueron registradas. La facultad y la carrera se editan juntas con un submenú: conservar ambas, cambiar solo la carrera (dentro de la facultad actual), cambiar facultad y carrera (con resumen y confirmación) o cancelar sin cambios parciales. Cambiar facultad o carrera no modifica el carnet ni los estados; el carnet solo se regenera al cambiar el año o los apellidos, comprobando que no exista.
6. **Eliminar estudiante**: muestra los datos, pide confirmación y desplaza todos los arreglos para no dejar huecos.
7. **Reporte general de la universidad**: totales, promedios, mejores/peores con empates, aprobados/reprobados con porcentajes, conteos por facultad y por carrera (recorriendo el catálogo completo), promedio por género y top 3. Solo analiza estudiantes con notas registradas.
8. **Reportes de todas las facultades**: recorre siempre las cinco facultades del catálogo; las que no tienen estudiantes con notas muestran `Sin estudiantes registrados` sin calcular promedios ni porcentajes.
9. **Reportes de todas las carreras**: recorre las 40 carreras del catálogo (por facultad, para distinguir carreras homónimas), indicando la facultad a la que pertenece cada una; las vacías muestran `Sin estudiantes registrados`.
10. **Rankings académicos**: top 3 con ranking denso (los empates comparten posición y se muestran todos) para la universidad, cada facultad del catálogo y cada carrera de cada facultad; los pendientes no participan.
11. **Salir**: termina el programa y se pierde toda la información.

## Reglas de negocio

- Aprobación por notas: promedio ≥ 6.0.
- Aprobación por asistencia: ≥ 75 %.
- Estado general aprobado solo si se cumplen ambas condiciones.
- Carnet automático con formato `AÑO-INICIALES-CORRELATIVO`; el correlativo inicia en 601 y es independiente por combinación de año e iniciales. Si tras eliminaciones el correlativo calculado ya existe, se avanza al siguiente libre para garantizar unicidad.
- Máximo 50 estudiantes por carrera (por par facultad+carrera): el registro 51 en la misma carrera se rechaza con alerta, igual que un cambio de carrera hacia una carrera llena. La capacidad total es de 2000 estudiantes (50 × 40 carreras del catálogo).
- La facultad debe existir en el catálogo y la carrera debe pertenecer a la facultad seleccionada; los nombres se guardan exactamente como aparecen en el catálogo.
- Flujo en dos pasos: primero se registra al estudiante (queda "Pendiente") y después sus notas y asistencia con la opción 2. Un estudiante pendiente no aparece en reportes ni rankings.

## Manejo de errores

Toda entrada inválida (campo vacío, texto donde se espera número, valores fuera de rango, género distinto de M/F, opción de menú inexistente, búsquedas sin resultados o capacidad agotada) produce una alerta personalizada `[ALERTA] ...` en la consola y vuelve a solicitar el dato. Ninguna entrada incorrecta cierra el programa.

Restricciones de entrada adicionales:

- El nombre completo solo acepta letras (incluidos acentos y ñ) y espacios; los números y símbolos se rechazan.
- El nombre completo exige al menos 3 palabras (uno o más nombres y dos apellidos). Limitación conocida: los apellidos compuestos ("De La Cruz") no se detectan; siempre se toman las dos últimas palabras como apellidos.
- El género acepta únicamente la letra M o F (sin distinguir mayúsculas); internamente se guarda "Masculino" o "Femenino" para los reportes.
- La edad debe estar entre 17 y 60 años.
- La facultad y la carrera solo se eligen por número desde los menús del catálogo.

## Restricciones cumplidas

- Solo programación estructurada: sin clases propias, sin `struct`, sin objetos de dominio.
- Sin archivos, sin JSON, sin base de datos ni almacenamiento permanente.
- Arreglos paralelos sincronizados en registro, modificación y eliminación.
- Reglas de aprobación y límites (incluido el máximo por carrera) declarados como constantes.
- Catálogo institucional en arreglos independientes (`facultadesCatalogo`, `carrerasEmpresariales`, `carrerasIngenieriaArquitectura`, `carrerasCienciasHumanidades`, `carrerasCienciasSalud`, `carrerasIlobasco`) resuelto con `switch`.
