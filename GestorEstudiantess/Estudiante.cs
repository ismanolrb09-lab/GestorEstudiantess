using System;

namespace GestorDeEstudiantes
{
    class Estudiante
    {
        // Atributos privados
        private string nombre;
        private string matricula;
        private double nota1;
        private double nota2;
        private double nota3;

        // Método público
        public void RegistrarDatos()
        {
            nombre = Utilidades.LeerTexto("Ingrese el nombre: ");
            matricula = Utilidades.LeerTexto("Ingrese la matrícula: ");

            nota1 = Utilidades.LeerNota("Ingrese nota 1: ");
            nota2 = Utilidades.LeerNota("Ingrese nota 2: ");
            nota3 = Utilidades.LeerNota("Ingrese nota 3: ");
        }

        // Método público con retorno
        public double CalcularPromedio()
        {
            return (nota1 + nota2 + nota3) / 3;
        }

        // Método público
        public void MostrarResumen()
        {
            double promedio = CalcularPromedio();
            string estatus = DeterminarEstatus(promedio);

            Console.WriteLine("===== RESUMEN DEL ESTUDIANTE =====");
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Matrícula: " + matricula);
            Console.WriteLine("Nota 1: " + nota1);
            Console.WriteLine("Nota 2: " + nota2);
            Console.WriteLine("Nota 3: " + nota3);
            Console.WriteLine("Promedio: " + promedio);
            Console.WriteLine("Estatus: " + estatus);
        }

        // Método privado
        private bool ValidarNota(double nota)
        {
            if (nota >= 0 && nota <= 100)
                return true;
            else
                return false;
        }

        // Método privado
        private string DeterminarEstatus(double promedio)
        {
            if (promedio >= 70)
                return "Aprobado";
            else
                return "Reprobado";
        }

        // Método internal (demostrativo)
        internal string ObtenerMatricula()
        {
            return matricula;
        }
    }
}
