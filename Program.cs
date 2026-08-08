using System;
using System.Diagnostics; // Necesario para Stopwatch[cite: 2]
using DataCore.Models;
using DataCore.Algorithms;

namespace DataCore
{
    class Program
    {
        static void Main(string[] args)
        {
            int tamaño = 10000;
            Console.WriteLine($"Generando {tamaño:N0} registros aleatorios...");
            
            // Usamos semilla fija (42) para reproducibilidad científica del benchmark[cite: 2]
            var rng = new Random(42);
            var arregloOriginal = new RegistroDatos[tamaño];

            try
            {
                for (int i = 0; i < arregloOriginal.Length; i++)
                {
                    arregloOriginal[i] = new RegistroDatos(
                        id: rng.Next(1, 100001),
                        hash: (long)(rng.NextDouble() * long.MaxValue),
                        pesoBytes: rng.Next(10, 5001)
                    );
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error crítico: {ex.Message}");
                return;
            }

            // Clonar para garantizar condiciones idénticas[cite: 2, 5]
            var copiaSeleccion = (RegistroDatos[])arregloOriginal.Clone();
            var copiaQuickSort = (RegistroDatos[])arregloOriginal.Clone();

            Console.WriteLine("\n--- REPORTE COMPARATIVO DE ORDENAMIENTO ---");
            Console.WriteLine($"Registros procesados: {tamaño:N0}\n");

            // BENCHMARK 1: Selección (Fase 1)
            Console.WriteLine("Ejecutando SelectionSort (O(n^2))...");
            var swSeleccion = Stopwatch.StartNew();
            Ordenamiento.OrdenarPorSeleccion(copiaSeleccion);
            swSeleccion.Stop();
            long msSeleccion = swSeleccion.ElapsedMilliseconds;

            // BENCHMARK 2: QuickSort (Fase 2)
            Console.WriteLine("Ejecutando QuickSort (O(n log n))...");
            Ordenamiento.contadorLlamadas = 0;
            var swQuickSort = Stopwatch.StartNew();
            Ordenamiento.QuickSort(copiaQuickSort, 0, copiaQuickSort.Length - 1);
            swQuickSort.Stop();
            long msQuickSort = swQuickSort.ElapsedMilliseconds;

            // Resultados
            Console.WriteLine("\n--- RESULTADOS FINALES ---");
            Console.WriteLine($"Tiempo SelectionSort : {msSeleccion} ms");
            Console.WriteLine($"Tiempo QuickSort     : {msQuickSort} ms");
            Console.WriteLine($"Llamadas recursivas QS: {Ordenamiento.contadorLlamadas:N0}");

            if (msQuickSort > 0)
            {
                long ratio = msSeleccion / msQuickSort;
                Console.WriteLine($"Ratio de velocidad: QuickSort fue {ratio}x más rápido");
            }
        }
    }
}