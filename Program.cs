using System;
using DataCore.Models;
using DataCore.Algorithms;
using DataCore.DataStructures;

namespace DataCore
{
    class Program
    {
        static void Main(string[] args)
        {
            // Instanciar la estructura dinámica[cite: 3]
            TablaDinamica dataCore = new TablaDinamica();

            Console.WriteLine("--- INSERTANDO REGISTROS EN LA LISTA ENLAZADA ---");
            for (int i = 1; i <= 15; i++)
            {
                RegistroDatos reg = new RegistroDatos(
                    id: i,
                    hash: (long)(new Random().NextDouble() * long.MaxValue),
                    pesoBytes: i * 100
                );
                dataCore.InsertarFinal(reg);
                Console.WriteLine($"[INSERT] Registro {i} añadido a la cadena.");
            }

            Console.WriteLine("\n--- Eliminando registros con Id 5 y Id 11 ---");
            dataCore.EliminarPorId(5);
            dataCore.EliminarPorId(11);
            Console.WriteLine("Cadena reestructurada exitosamente. Sin NullReferenceException.");

            // Convertir a arreglo y ordenar con QuickSort (Fase 2)[cite: 3]
            RegistroDatos[] arreglo = dataCore.ObtenerComoArreglo();
            Console.WriteLine($"\nRegistros en arreglo: {arreglo.Length} (esperado: 13)");

            Ordenamiento.QuickSort(arreglo, 0, arreglo.Length - 1);

            Console.WriteLine("\n--- Arreglo ordenado por Id (QuickSort) ---");
            foreach (var r in arreglo)
            {
                Console.WriteLine($"Id: {r.Id,4} | Hash: {r.HashValidacion,20} | Peso: {r.PesoBytes} bytes");
            }
        }
    }
}