namespace ejercicio8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----Bienvenido al programa para determinar si\n     un número es positivo o negativo----");
            Console.Write("Ingrese un número entero: "); int numero = int.Parse(Console.ReadLine()!);
            if (numero > 0)
            {
                Console.WriteLine($"El número {numero} es positivo");
            }
            else if (numero < 0)
            {
                Console.WriteLine($"El número {numero} es negativo");
            }
            else if (numero == 0)
            {
                Console.WriteLine("El número es cero");
            }
            else
            {
                Console.WriteLine("El valor ingresado no es un número entero");
            }
            Console.WriteLine("\nGracias por utilizar el programa!!");
        }
    }
}
