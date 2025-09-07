namespace ejercicio11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----Bienvenido al programa que determina cuál\n   es el número mayor entre tres de ellos----");
            Console.Write("Ingrese el primer número: "); int numero = int.Parse(Console.ReadLine()!);
            Console.Write("Ingrese el segundo número: "); int numero2 = int.Parse(Console.ReadLine()!);
            Console.Write("Ingrese el tercer número: "); int numero3 = int.Parse(Console.ReadLine()!);
            if ((numero > numero2) && (numero > numero3))
            {
                Console.WriteLine($"El número mayor es: {numero}");
            }
            else if ((numero2 > numero) && (numero2 > numero3))
            {
                Console.WriteLine($"El número mayor es: {numero2}");
            }
            else
            {
                Console.WriteLine($"El número mayor es: {numero3}");
            }
            Console.WriteLine("\nGracias por utilizar el programa!!");
        }
    }
}
