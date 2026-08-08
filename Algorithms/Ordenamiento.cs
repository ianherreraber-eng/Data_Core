using System;
using DataCore.Models;

namespace DataCore.Algorithms
{
    public class Ordenamiento
    {
        // Contador para instrumentación del Call Stack[cite: 2]
        public static int contadorLlamadas = 0;

        public static void OrdenarPorSeleccion(RegistroDatos[] arr)
        {
            int comparaciones = 0;
            int intercambios = 0;

            for (int i = 0; i < arr.Length - 1; i++)
            {
                int indiceMinimo = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    comparaciones++;
                    if (arr[j].Id < arr[indiceMinimo].Id)
                    {
                        indiceMinimo = j;
                    }
                }

                if (indiceMinimo != i)
                {
                    (arr[i], arr[indiceMinimo]) = (arr[indiceMinimo], arr[i]);
                    intercambios++;
                }
            }
            Console.WriteLine($"  -> Selección: {comparaciones} comparaciones, {intercambios} intercambios.");
        }

        // Método de Control Recursivo[cite: 2]
        public static void QuickSort(RegistroDatos[] arr, int bajo, int alto)
        {
            contadorLlamadas++; // Instrumentación del Call Stack[cite: 2]
            if (bajo < alto) // Caso base: solo procede si hay más de 1 elemento[cite: 2]
            {
                int indicePivote = Particionar(arr, bajo, alto);
                QuickSort(arr, bajo, indicePivote);
                QuickSort(arr, indicePivote + 1, alto);
            }
        }

        // Método de particionado (Esquema con pivote central)
        private static int Particionar(RegistroDatos[] arr, int bajo, int alto)
        {
            // Estrategia de pivote central para mitigar riesgo de peor caso
            int pivoteId = arr[(bajo + alto) / 2].Id;
            int i = bajo - 1;
            int j = alto + 1;

            while (true)
            {
                do { i++; } while (arr[i].Id < pivoteId);
                do { j--; } while (arr[j].Id > pivoteId);

                if (i >= j) return j;

                // Intercambio usando sintaxis de tuplas de C# moderna[cite: 2]
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
        }
    }
}