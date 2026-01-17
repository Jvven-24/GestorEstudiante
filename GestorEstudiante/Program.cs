using System;

namespace GestorDeEstudiantes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Estudiante estudiante = null;
            int opcion = 0;
            bool continuar = true;

            Console.WriteLine("=== GESTOR DE ESTUDIANTES ===\n");

            do
            {
                try
                {
                    MostrarMenu();
                    opcion = int.Parse(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            estudiante = new Estudiante();
                            estudiante.RegistrarDatos();
                            MostrarMensaje("¡Estudiante registrado exitosamente!", 1);
                            break;

                        case 2:
                            if (estudiante != null)
                            {
                                estudiante.MostrarResumen();
                            }
                            else
                            {
                                MostrarMensaje("No hay estudiante registrado", 2);
                            }
                            break;

                        case 3:
                            if (estudiante != null)
                            {
                                double promedio = estudiante.CalcularPromedio();
                                Console.WriteLine($"\n>>> El promedio del estudiante es: {promedio:F2}");
                            }
                            else
                            {
                                MostrarMensaje("No hay estudiante registrado");
                            }
                            break;

                        case 4:
                            continuar = false;
                            MostrarMensaje("¡Hasta luego, jefe!", 1);
                            break;

                        default:
                            MostrarMensaje("Opción inválida. Intente de nuevo", 1);
                            break;
                    }
                }
                catch (FormatException)
                {
                    MostrarMensaje("Error: Debe ingresar un número válido", 2);
                }
                catch (Exception ex)
                {
                    MostrarMensaje($"Error inesperado: {ex.Message}", 1);
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }

            } while (continuar);
        }

        // Método sobrecargado - versión 1
        private static void MostrarMenu()
        {
            Console.WriteLine("\n╔════════════════════════════════╗");
            Console.WriteLine("║     MENÚ PRINCIPAL             ║");
            Console.WriteLine("╠════════════════════════════════╣");
            Console.WriteLine("║ 1. Registrar estudiante        ║");
            Console.WriteLine("║ 2. Mostrar resumen             ║");
            Console.WriteLine("║ 3. Calcular promedio           ║");
            Console.WriteLine("║ 4. Salir                       ║");
            Console.WriteLine("╚════════════════════════════════╝");
            Console.Write("\nSeleccione una opción: ");
        }

        // Método sobrecargado - versión 2
        private static void MostrarMensaje(string texto)
        {
            Console.WriteLine($"\n>>> {texto}");
        }

        // Método sobrecargado - versión 3
        private static void MostrarMensaje(string texto, int veces)
        {
            for (int i = 0; i < veces; i++)
            {
                Console.WriteLine($"\n>>> {texto}");
            }
        }
    }
}