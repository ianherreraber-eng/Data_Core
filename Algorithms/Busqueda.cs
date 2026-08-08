using System;
using DataCore.Models;

namespace DataCore.Algorithms
{
    public class Busqueda
    {
        public static void BuscarRegistroIndexado(RegistroDatos[] arr, int idBuscado)
        {
            if (arr == null || arr.Length == 0)
            {
                Console.WriteLine("[ERROR] El arreglo está vacío o no ha sido inicializado.");
                return;
            }

            int izq = 0;
            int der = arr.Length - 1;
            int comparaciones = 0;

            while (izq <= der)
            {
                comparaciones++;
                int medio = izq + (der - izq) / 2;

                if (arr[medio].Id == idBuscado)
                {
                    Console.WriteLine($"\n[OK] Registro encontrado en {comparaciones} comparaciones:");
                    Console.WriteLine($"Id: {arr[medio].Id,4} | Hash: {arr[medio].HashValidacion,20} | Peso: {arr[medio].PesoBytes} bytes");
                    return;
                }

                if (arr[medio].Id < idBuscado)
                    izq = medio + 1;
                else
                    der = medio - 1;
            }

            Console.WriteLine($"\n[INFO] Registro con ID {idBuscado} no encontrado tras {comparaciones} comparaciones.");
        }
    }
}