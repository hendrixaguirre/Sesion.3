using System.Linq.Expressions;

namespace ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Calcular la nota de un estudiante que tiene 3 parciales los cuakes se suman y dividen entre 3.
            // Decir si aprobó o reprobó, un estudiante si su nota final es mayor o igual a 85.

            bool decicion = true;
            while (decicion)
            {
                Console.WriteLine("1. Ingresar notas del estudiante");
                Console.WriteLine("2. Salir");
                Console.Write("Digite su opción: ");
                string opcion = Console.ReadLine() ?? "";
                if (opcion == "1")
                {
                    Console.Write("Ingrese el nombre del estudiante: "); string nombre = Console.ReadLine() ?? "Anónimo";
                    Console.Write("Ingrese la nota del primer parcial: "); int parcial1 = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Ingrese la nota del segundo parcial: "); int parcial2 = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Ingrese la nota del tercer parcial: "); int parcial3 = int.Parse(Console.ReadLine() ?? "0");
                    int notaFinal = (parcial1 + parcial2 + parcial3) / 3;

                    if (notaFinal >= 85)
                    {
                        Console.WriteLine($"El estudiante {nombre} aprobó la clase con una nota de: {notaFinal}");
                    }
                    else
                    {
                        Console.WriteLine($"El estudiante {nombre} reprobó la clase con la nota de: {notaFinal}");
                    }
                }
                else if (opcion == "2")
                {
                    decicion = false;
                    Console.WriteLine("Gracias por hacer uso del programa");
                }
                else
                {
                    Console.WriteLine("Opción inválida, por favor intente nuevamente");
                }
            }

            
            
        }

    }
}
