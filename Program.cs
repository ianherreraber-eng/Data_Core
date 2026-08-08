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
            TablaDinamica dataCore = new TablaDinamica();
            RegistroDatos[]? arregloOrdenado = null;
            bool estaOrdenado = false;
            int opcion = -1;

            // Generar algunos registros de prueba iniciales
            var rng = new Random();
            for (int i = 1; i <= 5; i++)
            {
                dataCore.InsertarFinal(new RegistroDatos(rng.Next(1, 100), (long)(rng.NextDouble() * long.MaxValue), rng.Next(10, 500)));
            }

            do
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("       DataCore Engine v4.0 - Menú CLI  ");
                Console.WriteLine("========================================");
                Console.WriteLine("[1] Insertar nuevo registro");
                Console.WriteLine("[2] Mostrar todos los registros");
                Console.WriteLine("[3] Ordenar con SelectionSort");
                Console.WriteLine("[4] Ordenar con QuickSort");
                Console.WriteLine("[5] Búsqueda Binaria por ID");
                Console.WriteLine("[6] Eliminar registro por ID");
                Console.WriteLine("[0] Salir del sistema");
                Console.WriteLine("========================================");
                Console.Write("Ingrese una opción: ");

                string entrada = Console.ReadLine() ?? "";

                try
                {
                    if (!int.TryParse(entrada, out opcion))
                        throw new FormatException("Entrada no numérica.");

                    if (opcion < 0 || opcion > 6)
                        throw new ArgumentOutOfRangeException(nameof(opcion), "Opción fuera de rango (0-6).");

                    switch (opcion)
                    {
                        case 1:
                            Console.Write("Ingrese ID del registro (entero > 0): ");
                            int id = int.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Ingrese Peso en Bytes (entero > 0): ");
                            int peso = int.Parse(Console.ReadLine() ?? "0");

                            dataCore.InsertarFinal(new RegistroDatos(id, (long)(rng.NextDouble() * long.MaxValue), peso));
                            estaOrdenado = false; // Invalidar caché porque la lista cambió[cite: 5]
                            Console.WriteLine("[OK] Registro insertado exitosamente.");
                            break;

                        case 2:
                            Console.WriteLine("\n--- Registros en la Lista Enlazada ---");
                            var tempArr = dataCore.ObtenerComoArreglo();
                            if (tempArr.Length == 0) Console.WriteLine("La lista está vacía.");
                            foreach (var r in tempArr)
                                Console.WriteLine($"Id: {r.Id,4} | Hash: {r.HashValidacion,20} | Peso: {r.PesoBytes} bytes");
                            break;

                        case 3:
                            arregloOrdenado = dataCore.ObtenerComoArreglo();
                            if (arregloOrdenado.Length > 0)
                            {
                                Ordenamiento.OrdenarPorSeleccion(arregloOrdenado);
                                estaOrdenado = true;
                                Console.WriteLine("[OK] Arreglo ordenado con SelectionSort.");
                            }
                            else Console.WriteLine("[ERROR] Lista vacía.");
                            break;

                        case 4:
                            arregloOrdenado = dataCore.ObtenerComoArreglo();
                            if (arregloOrdenado.Length > 0)
                            {
                                Ordenamiento.QuickSort(arregloOrdenado, 0, arregloOrdenado.Length - 1);
                                estaOrdenado = true;
                                Console.WriteLine("[OK] Arreglo ordenado con QuickSort.");
                            }
                            else Console.WriteLine("[ERROR] Lista vacía.");
                            break;

                        case 5:
                            if (!estaOrdenado || arregloOrdenado == null)
                            {
                                Console.WriteLine("[ADVERTENCIA] El arreglo no está ordenado o hubo cambios. Ejecutando QuickSort automático...[cite: 5]");
                                arregloOrdenado = dataCore.ObtenerComoArreglo();
                                if (arregloOrdenado.Length > 0)
                                {
                                    Ordenamiento.QuickSort(arregloOrdenado, 0, arregloOrdenado.Length - 1);
                                    estaOrdenado = true;
                                }
                                else
                                {
                                    Console.WriteLine("[ERROR] No hay datos para buscar.");
                                    break;
                                }
                            }
                            Console.Write("Ingrese ID a buscar: ");
                            int idBuscar = int.Parse(Console.ReadLine() ?? "0");
                            Busqueda.BuscarRegistroIndexado(arregloOrdenado, idBuscar);
                            break;

                        case 6:
                            Console.Write("Ingrese ID a eliminar: ");
                            int idEliminar = int.Parse(Console.ReadLine() ?? "0");
                            dataCore.EliminarPorId(idEliminar);
                            estaOrdenado = false; // Invalidar caché[cite: 5]
                            Console.WriteLine("[OK] Operación de eliminación completada.");
                            break;

                        case 0:
                            Console.WriteLine("\nCerrando DataCore Engine v4.0. ¡Hasta luego!");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("\n[ERROR] Entrada inválida. Por favor ingresa un número válido.[cite: 4, 5]");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"\n[ERROR] {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"\n[ERROR] Datos de registro inválidos: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[ERROR INESPERADO] {ex.Message}");
                }

            } while (opcion != 0);
        }
    }
}