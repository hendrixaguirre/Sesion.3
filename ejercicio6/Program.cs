using System.ComponentModel.DataAnnotations.Schema;

namespace ejercicio6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----Bienvenido al programa para mostrar la tabla de multiplicar de un número----");
            Console.Write("Ingrese un número natural positivo: "); int num = int.Parse(Console.ReadLine()!);
            int contador = 1;
            do
            {
                int tabla = num * contador;
                contador++;
                Console.WriteLine($"{num} x {contador-1} = {tabla}");

            } while (contador <= 10);
            Console.WriteLine("\nGracias por utilizar el programa!!");
        }
    }
}
