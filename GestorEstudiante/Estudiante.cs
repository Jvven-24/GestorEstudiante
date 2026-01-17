using System;

namespace GestorDeEstudiantes
{
    internal class Estudiante
    {
        // A) Atributos privados
        private string nombre;
        private string matricula;
        private double nota1;
        private double nota2;
        private double nota3;

        // Constructor
        public Estudiante()
        {
            nombre = "";
            matricula = "";
            nota1 = 0;
            nota2 = 0;
            nota3 = 0;
        }

        // MÉTODOS PÚBLICOS

        // Método para registrar datos del estudiante
        public void RegistrarDatos()
        {
            Console.WriteLine("\n--- REGISTRO DE ESTUDIANTE ---\n");

            nombre = Utilidades.LeerTexto("Ingrese el nombre del estudiante: ");
            matricula = Utilidades.LeerTexto("Ingrese la matrícula: ");

            // Leer y validar las notas
            nota1 = Utilidades.LeerNota("Ingrese la nota 1 (0-100): ");
            nota2 = Utilidades.LeerNota("Ingrese la nota 2 (0-100): ");
            nota3 = Utilidades.LeerNota("Ingrese la nota 3 (0-100): ");
        }

        // Método para calcular el promedio
        public double CalcularPromedio()
        {
            return (nota1 + nota2 + nota3) / 3.0;
        }

        // Método para mostrar resumen completo
        public void MostrarResumen()
        {
            double promedio = CalcularPromedio();
            string estatus = DeterminarEstatus(promedio);

            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║      RESUMEN DEL ESTUDIANTE            ║");
            Console.WriteLine("╠════════════════════════════════════════╣");
            Console.WriteLine($"║ Nombre:     {nombre,-26} ║");
            Console.WriteLine($"║ Matrícula:  {matricula,-26} ║");
            Console.WriteLine("╠════════════════════════════════════════╣");
            Console.WriteLine($"║ Nota 1:     {nota1,-26:F2} ║");
            Console.WriteLine($"║ Nota 2:     {nota2,-26:F2} ║");
            Console.WriteLine($"║ Nota 3:     {nota3,-26:F2} ║");
            Console.WriteLine("╠════════════════════════════════════════╣");
            Console.WriteLine($"║ Promedio:   {promedio,-26:F2} ║");
            Console.WriteLine($"║ Estatus:    {estatus,-26} ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
        }

        // Método internal (visible dentro del ensamblado)
        internal string ObtenerMatricula()
        {
            return matricula;
        }

        // MÉTODOS PRIVADOS

        // Valida que una nota esté en el rango correcto
        private bool ValidarNota(double nota)
        {
            return nota >= 0 && nota <= 100;
        }

        // Determina si el estudiante aprobó o reprobó
        private string DeterminarEstatus(double promedio)
        {
            if (promedio >= 70)
            {
                return "APROBADO ✓";
            }
            else
            {
                return "REPROBADO ✗";
            }
        }
    }
}