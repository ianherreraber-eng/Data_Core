using System;
using DataCore.Models;

namespace DataCore.Algorithms
{
    public class Ordenamiento
    {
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

            Console.WriteLine($"Comparaciones realizadas: {comparaciones}");
            Console.WriteLine($"Intercambios reales: {intercambios}");
        }
    }
}