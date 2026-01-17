using System;

namespace GestorDeEstudiantes
{
    class Utilidades
    {
        // Método público estático
        public static double LeerNota(string mensaje)
        {
            double nota;
            bool valido;

            do
            {
                Console.Write(mensaje);
                string texto = Console.ReadLine();

                valido = EsNumero(texto);

                if (valido)
                {
                    nota = double.Parse(texto);
                    if (nota >= 0 && nota <= 100)
                        return nota;
                }

                Console.WriteLine("Nota inválida. Debe estar entre 0 y 100.");

            } while (true);
        }

        // Método público estático
        public static string LeerTexto(string mensaje)
        {
            string texto;

            do
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();

            } while (string.IsNullOrEmpty(texto));

            return texto;
        }

        // Método privado
        private static bool EsNumero(string texto)
        {
            double numero;
            return double.TryParse(texto, out numero);
        }

        // 🔹 SOBRECARGA DE MÉTODOS (requisito)
        public static void MostrarMensaje(string texto)
        {
            Console.WriteLine(texto);
        }

        public static void MostrarMensaje(string texto, int veces)
        {
            for (int i = 0; i < veces; i++)
            {
                Console.WriteLine(texto);
            }
        }
    }
}
