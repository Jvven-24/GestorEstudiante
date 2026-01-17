using System;

namespace GestorDeEstudiantes
{
    internal class Utilidades
    {
        // Método estático público para leer una nota válida
        public static double LeerNota(string mensaje)
        {
            double nota = 0;
            bool notaValida = false;

            do
            {
                try
                {
                    Console.Write(mensaje);
                    string entrada = Console.ReadLine();

                    if (EsNumero(entrada))
                    {
                        nota = double.Parse(entrada);

                        if (nota >= 0 && nota <= 100)
                        {
                            notaValida = true;
                        }
                        else
                        {
                            Console.WriteLine(">>> Error: La nota debe estar entre 0 y 100. Intente de nuevo.");
                        }
                    }
                    else
                    {
                        Console.WriteLine(">>> Error: Debe ingresar un número válido.");
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine(">>> Error: Entrada inválida. Intente de nuevo.");
                }

            } while (!notaValida);

            return nota;
        }

        // Método estático público para leer texto no vacío
        public static string LeerTexto(string mensaje)
        {
            string texto = "";
            bool textoValido = false;

            do
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(texto))
                {
                    textoValido = true;
                }
                else
                {
                    Console.WriteLine(">>> Error: El texto no puede estar vacío. Intente de nuevo.");
                }

            } while (!textoValido);

            return texto;
        }

        // Método privado para validar si una cadena es un número
        private static bool EsNumero(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }

            // Intentar convertir a double
            double resultado;
            return double.TryParse(texto, out resultado);
        }

        // Método adicional público para demostrar más funcionalidad
        public static void MostrarEncabezado(string titulo)
        {
            int longitudLinea = titulo.Length + 4;
            string linea = new string('=', longitudLinea);

            Console.WriteLine($"\n{linea}");
            Console.WriteLine($"  {titulo}");
            Console.WriteLine($"{linea}\n");
        }
    }
}