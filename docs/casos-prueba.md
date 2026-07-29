# Casos de prueba manuales

Casos ejecutados sobre la versión final del sistema (`dotnet run`). Cada caso indica los pasos, el resultado esperado y el resultado obtenido.

Nota sobre versiones: la facultad y la carrera se seleccionan por menús numéricos dependientes del catálogo UNICAES I-2026, y las notas y la asistencia se registran con la opción 2 del menú (flujo en dos pasos: el estudiante queda "Pendiente" hasta registrarlas). Los casos de las secciones 2 a 5 conservan su lógica (carnets, aprobación, CRUD, reportes y rankings), reverificada con el flujo actual.

## 1. Validaciones de entrada (alertas personalizadas)

| # | Caso | Entrada | Resultado esperado | Resultado |
|---|---|---|---|---|
| 1.1 | Año de ingreso anterior a 2020 | `2019` | Alerta "El año de ingreso debe estar entre 2020 y el año actual" y nueva solicitud | Correcto |
| 1.1b | Año de ingreso futuro | año actual + 1 | Misma alerta; el año actual sí se acepta | Correcto |
| 1.2 | Edad mayor al máximo | `70` | Alerta "La edad debe estar entre 17 y 60 años" y nueva solicitud | Correcto |
| 1.3 | Edad menor al mínimo | `16` | Alerta "La edad debe estar entre 17 y 60 años"; `17` sí se acepta | Correcto |
| 1.4 | Género con palabra completa | `Masculino` | Alerta "Escriba únicamente M (masculino) o F (femenino)"; `m` sí se acepta | Correcto |
| 1.5 | Género no válido | `X` | Alerta "Escriba únicamente M (masculino) o F (femenino)" | Correcto |
| 1.6 | Nota fuera de rango | `15` | Alerta "La nota debe estar entre 0.0 y 10.0" | Correcto |
| 1.7 | Asistencia fuera de rango | `150` | Alerta "La asistencia debe estar entre 0 y 100 por ciento" | Correcto |
| 1.8 | Campo de texto vacío | ENTER sin texto | Alerta "El campo no puede quedar vacío" | Correcto |
| 1.9 | Texto donde se espera número | `abc` | Alerta "no es un número entero válido" | Correcto |
| 1.10 | Opción de menú inexistente | `12` | Alerta "La opción debe estar entre 1 y 11" | Correcto |

Ninguna de estas entradas cerró el programa (RNF-03).

## 1c. Registro de notas por separado (flujo en dos pasos)

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 1c.1 | Registrar estudiante sin notas | Alerta informativa; ficha con notas/promedio/asistencia "Sin registrar" y los tres estados "Pendiente" | Correcto |
| 1c.2 | Reporte con solo estudiantes pendientes | Alerta "Hay estudiantes registrados, pero ninguno tiene notas registradas" | Correcto |
| 1c.3 | Modificar notas de un estudiante pendiente | Alerta "El estudiante todavía no tiene notas registradas. Regístrelas primero con la opción 2" | Correcto |
| 1c.4 | Registrar notas con carnet inexistente | Alerta "No existe ningún estudiante con el carnet" | Correcto |
| 1c.5 | Registrar notas (9.5/9.5/9.5, asistencia 95) | Promedio y estados calculados; el estudiante entra a reportes y rankings | Correcto |
| 1c.6 | Registrar notas por segunda vez al mismo estudiante | Alerta "ya tiene notas registradas. Para cambiarlas utilice Modificar estudiante" | Correcto |
| 1c.7 | Reporte con un estudiante con notas y otro pendiente | El conteo muestra 1 estudiante (con notas); el pendiente queda excluido de estadísticas y rankings | Correcto |

## 1a. Catálogo de facultades y carreras (menús dependientes)

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 1a.1 | Opción de facultad fuera de rango (`6` o `0`) | Alerta "La opción debe estar entre 1 y 5" y nueva solicitud | Correcto |
| 1a.2 | Opción de carrera fuera de rango en Ciencias de la Salud (`6`) | Alerta "La opción debe estar entre 1 y 5" y nueva solicitud | Correcto |
| 1a.3 | Seleccionar facultad 4 y carrera 2 | Se guardan exactamente "Facultad de Ciencias de la Salud" y "Licenciatura en Enfermería" | Correcto |
| 1a.4 | Registro con facultad 2 (Ingeniería y Arquitectura) | El menú de carreras muestra sus 12 carreras, no las de otra facultad | Correcto |
| 1a.5 | Intento de escribir la facultad como texto | No existe entrada de texto: solo se acepta el número del menú | Correcto |

## 1b. Nombre completo unificado y campos de solo letras

| # | Caso | Entrada | Resultado esperado | Resultado |
|---|---|---|---|---|
| 1b.1 | Nombre con menos de 3 palabras | `Juan Perez` | Alerta "Debe ingresar al menos un nombre y dos apellidos (mínimo 3 palabras)" | Correcto |
| 1b.2 | Nombre con dígitos | `Juan P3rez Lopez` | Alerta "contiene números o símbolos. Solo se permiten letras y espacios" | Correcto |
| 1b.3 | Separación automática | `Julio Alberto Reyes Rios` | Nombres "Julio Alberto", apellidos "Reyes" y "Rios"; carnet con iniciales RR | Correcto |
| 1b.4 | Modificar el nombre completo | `Maria Lopez Perez` sobre `2025-RR-601` | Apellidos re-extraídos y carnet regenerado a `2025-LP-601` | Correcto |

## 2. Generación de carnet

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 2.1 | Primer estudiante 2025 con apellidos Reyes Ríos | `2025-RR-601` | Correcto |
| 2.2 | Segundo estudiante 2025 con iniciales RR (Rodríguez Ramos) | `2025-RR-602` | Correcto |
| 2.3 | Estudiante 2024 con iniciales LP (López Pérez) | `2024-LP-601` (correlativo independiente) | Correcto |
| 2.4 | Modificar el año de ingreso de `2025-RR-601` a 2026 | Carnet regenerado `2026-RR-601`, informado en pantalla | Correcto |
| 2.5 | Iniciales GD en 2023 | `2023-GD-601` | Correcto |

## 3. Reglas de aprobación

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 3.1 | Notas 6.0, 6.0, 6.0 y asistencia 75 % | Aprobado por notas, por asistencia y en estado general (límites inclusivos) | Correcto |
| 3.2 | Promedio 8.00 con asistencia 70 % | Aprobado por notas, reprobado por asistencia, estado general Reprobado | Correcto |
| 3.3 | Promedio 9.50 con asistencia 95 % | Aprobado en los tres estados | Correcto |

## 4. CRUD y sincronización de arreglos

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 4.1 | Mostrar estudiantes sin registros | Alerta "No hay estudiantes registrados." | Correcto |
| 4.2 | Mostrar 3 estudiantes registrados | Ficha completa de cada uno, con edad, notas, facultad y carrera del catálogo | Correcto |
| 4.3 | Búsqueda parcial por nombre (`rey`) | Encuentra "Julio Alberto Reyes Rios" ignorando mayúsculas | Correcto |
| 4.4 | Búsqueda por facultad mediante menú | Lista solo los estudiantes de la facultad elegida | Correcto |
| 4.5 | Búsqueda por carrera mediante menús facultad+carrera | Lista solo los estudiantes de esa carrera en esa facultad | Correcto |
| 4.6 | Eliminar con confirmación `S` | Estudiante eliminado, contador reducido, sin huecos en los arreglos | Correcto |
| 4.7 | Modificación con recálculo | Tras cambiar el año se recalculan carnet, promedio y estados | Correcto |

## 4a. Edición conjunta de facultad y carrera

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 4a.1 | Opción "Conservar facultad y carrera" | No cambia ningún dato | Correcto |
| 4a.2 | Cambiar solo la carrera | El menú muestra únicamente las carreras de la facultad actual; tras confirmar, la facultad no cambia | Correcto |
| 4a.3 | Cambiar facultad y carrera | Se muestran las 5 facultades, luego solo las carreras de la nueva facultad, un resumen anterior/nuevo y la confirmación conjunta | Correcto |
| 4a.4 | Cancelar (`0`) o responder `N` en la confirmación | Se conservan la facultad y la carrera originales; sin cambios parciales | Correcto |
| 4a.5 | Cambiar facultad y carrera de un estudiante con notas | El carnet, las notas, el promedio, la asistencia y los estados no cambian | Correcto |
| 4a.6 | Reporte tras cambiar la facultad | El estudiante aparece de inmediato en la nueva facultad y desaparece de la anterior | Correcto |

## 5. Reportes y rankings

| # | Caso | Resultado esperado | Resultado |
|---|---|---|---|
| 5.1 | Reporte de universidad con 3 estudiantes | Totales, promedios, porcentajes y conteos por facultad y por carrera recorriendo el catálogo completo | Correcto |
| 5.2 | Empate completo en primer lugar | Ambos estudiantes en Posición 1 del ranking denso; la Posición 2 es el siguiente resultado | Correcto |
| 5.3 | Mejor/peor con empates | Los dos empatados aparecen como mejores; la peor estudiante aparece sola | Correcto |
| 5.4 | Reportes de todas las facultades | Se recorren siempre las 5 facultades del catálogo; las vacías muestran "Sin estudiantes registrados" sin promedios ni porcentajes | Correcto |
| 5.5 | Reportes de todas las carreras | Se recorren las 40 carreras del catálogo indicando su facultad; las vacías muestran "Sin estudiantes registrados" | Correcto |
| 5.6 | Carrera homónima en dos facultades (p. ej. "Ingeniería en Desarrollo de Software") | Cada facultad tiene su propio reporte y ranking de la carrera; los estudiantes no se mezclan entre facultades | Correcto |
| 5.7 | Reportes y rankings sin estudiantes | Alertas informativas o "Sin estudiantes registrados", sin cálculos ni divisiones entre cero | Correcto |
| 5.8 | Grupo con menos de tres posiciones | Se muestran las posiciones disponibles con nota aclaratoria | Correcto |

## 6. Casos pendientes de ejecución masiva

Estos casos de la especificación requieren mucha entrada manual; el diseño los cubre y pueden reproducirse siguiendo los mismos pasos:

- Registrar 50 estudiantes en la misma carrera y verificar el rechazo del número 51 en esa carrera (la alerta se emite tras seleccionar la facultad y la carrera, y el registro se cancela sin guardar datos); el mismo estudiante sí puede registrarse en otra carrera con cupo.
- Intentar cambiar la facultad/carrera de un estudiante hacia una carrera llena (el cambio se rechaza y se conservan los datos originales).
- Empate solo en promedio con distinta asistencia (el ordenamiento usa la asistencia como segundo criterio).
- Empate en tercer lugar con más de tres estudiantes en el top 3 (el corte del ranking es por posición, no por cantidad de estudiantes).
- Eliminación del primer, un intermedio y el último registro (el desplazamiento cubre los tres casos con el mismo ciclo).
