# Pruebas Automatizadas con Selenium - BookVault

Tarea 4 de Programación III (profesor Kelyn Tejada, ITLA) — Abel González.

Suite de pruebas automatizadas con **Selenium WebDriver (C# / NUnit)** sobre
**BookVault**, una aplicación de gestión de inventario de libros (login +
CRUD) construida específicamente para esta tarea.

## Entregables

| Entregable | Link |
|---|---|
| Historias de usuario (Jira) | https://abelgonzalez-tarea4.atlassian.net/jira/software/projects/SCRUM/summary |
| Video: ejecución de las pruebas | https://youtu.be/Qqsce1eleUA |
| Video: reporte HTML con capturas | https://youtu.be/80UScX7Q6jg |
| Reporte HTML + capturas (en este repo) | [`Reporte-Ejecucion/reporte.html`](./Reporte-Ejecucion/reporte.html) |

## Historias de usuario cubiertas

Cada una con 3 escenarios: camino feliz, prueba negativa y prueba de límites.

1. **HU1 - Inicio de sesión como administrador** (`Tests/LoginTests.cs`)
2. **HU2 - Crear libro** (`Tests/CrearLibroTests.cs`)
3. **HU3 - Listar y buscar libros** (`Tests/ListarLibrosTests.cs`)
4. **HU4 - Editar libro** (`Tests/EditarLibroTests.cs`)
5. **HU5 - Eliminar libro** (`Tests/EliminarLibroTests.cs`)

Total: 15 escenarios de prueba.

## Stack técnico

- Selenium WebDriver 4.27 (C#, .NET 10)
- NUnit 4.3 + NUnit3TestAdapter
- Patrón Page Object Model (`Pages/`)
- AventStack.ExtentReports para el reporte HTML con capturas automáticas
- ChromeDriver (resuelto automáticamente por Selenium Manager)

## Cómo correr las pruebas

Requiere tener la aplicación BookVault corriendo en `http://localhost:5173`
(frontend) con su backend en el puerto 4001.

```bash
dotnet test
```

El reporte se genera en `bin/Debug/net10.0/Reportes/reporte.html` (una copia
de la última corrida está versionada en `Reporte-Ejecucion/` para que sea
visible directamente en GitHub sin necesidad de ejecutar nada).
