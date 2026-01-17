using System;

namespace GestorDeEstudiantes
{
    class Program
    {
        static void Main(string[] args)
        {
            Estudiante estudiante = new Estudiante();
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("===== GESTOR DE ESTUDIANTES =====");
                Console.WriteLine("1. Registrar estudiante");
                Console.WriteLine("2. Mostrar resumen del estudiante");
                Console.WriteLine("3. Calcular promedio");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                try
                {
                    opcion = int.Parse(Console.ReadLine());
                }
                catch
                {
                    opcion = 0;
                }

                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        estudiante.RegistrarDatos();
                        Utilidades.MostrarMensaje("Estudiante registrado correctamente.");
                        break;

                    case 2:
                        estudiante.MostrarResumen();
                        break;

                    case 3:
                        double promedio = estudiante.CalcularPromedio();
                        Console.WriteLine("Promedio: " + promedio);
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Utilidades.MostrarMensaje("Opción inválida", 2);
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 4);
        }
    }
}
