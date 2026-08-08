using System;
using DataCore.Models;
using DataCore.Algorithms;

namespace DataCore
{
    class Program
    {
        static void Main(string[] args)
        {
            var rng = new Random();
            var arreglo = new RegistroDatos[40];

            try
            {
                for (int i = 0; i < arreglo.Length; i++)
                {
                    arreglo[i] = new RegistroDatos(
                        id: rng.Next(1, 1001),
                        hash: (long)(rng.NextDouble() * long.MaxValue),
                        pesoBytes: rng.Next(10, 5001)
                    );
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error al crear registro: {ex.Message}");
                return;
            }

            Console.WriteLine("--- ESTADO INICIAL ---");
            foreach (var r in arreglo)
            {
                Console.WriteLine($"Id: {r.Id,4} | Hash: {r.HashValidacion,20} | Peso: {r.PesoBytes} bytes");
            }

            Ordenamiento.OrdenarPorSeleccion(arreglo);

            Console.WriteLine("\n--- ESTADO FINAL ORDENADO ---");
            foreach (var r in arreglo)
            {
                Console.WriteLine($"Id: {r.Id,4} | Hash: {r.HashValidacion,20} | Peso: {r.PesoBytes} bytes");
            }
        }
    }
}
