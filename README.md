# DataCore Engine v4.0

**Institución:** Universidad Tecnológica de México (UNITEC)
**Docente:** Paula Daniela Muñoz Zárate
**Periodo Académico:** Enero - Junio 2025

## Descripción General
DataCore Engine v4.0 es un motor de base de datos indexada en memoria dinámica desarrollado en C#. El sistema implementa una Lista Simplemente Enlazada para la gestión de memoria dinámica (Heap) y permite materializar los datos en un arreglo denso para ejecutar ordenamientos (SelectionSort y QuickSort) y búsquedas binarias de alta eficiencia (O(log n)). Todo es gestionado a través de una interfaz de línea de comandos (CLI) interactiva.

## Requisitos y Ejecución
*   **Plataforma:** .NET 7.0 (o superior)
*   **Lenguaje:** C# 11

Para ejecutar el proyecto, clona el repositorio y ejecuta el siguiente comando en la raíz del proyecto:
`dotnet run`

## Funcionalidades Implementadas
- [x] Insertar nuevo registro (Dinámico en Heap)
- [x] Eliminar registro por ID (Redirección de punteros)
- [x] Mostrar todos los registros
- [x] Ordenar con SelectionSort O(n^2)
- [x] Ordenar con QuickSort O(n log n)
- [x] Búsqueda Binaria por ID O(log n)
- [x] Menú interactivo con manejo de excepciones (Try-Catch)

## Estructura del Proyecto
*   `Program.cs`: Menú interactivo CLI y orquestador principal.
*   `Models/RegistroDatos.cs`: Struct inmutable de valor (Stack).
*   `DataStructures/TablaDinamica.cs` y `NodoRegistro.cs`: Lista enlazada genérica y gestión de nodos (Heap).
*   `Algorithms/Ordenamiento.cs` y `Busqueda.cs`: Lógica de SelectionSort, QuickSort y Búsqueda Binaria.

## Referencias
*   Documentación oficial de Microsoft .NET.
*   Material de la asignatura de Estructura de Datos.