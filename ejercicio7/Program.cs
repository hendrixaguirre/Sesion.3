namespace ejercicio7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----Bienvenido al programa que determina números pares e impares----");
            List<int> numeros = new List<int>();
            int pares = 0;
            int impares = 0;
            for (int i = 1; i <=10; i++)
            {
                Console.Write($"Ingrese el número {i}: "); int numero = int.Parse(Console.ReadLine()!);
                numeros.Add(numero);
                if (numero % 2 == 0)
                {
                    pares++;
                }
                else
                {
                    impares++;
                }
            }
            Console.WriteLine($"La cantidad de números pares es: {pares}");
            Console.WriteLine($"La cantidad de números impares es: {impares}");
            Console.WriteLine("\nGracias por utilizar el programa!!");
        }
    }
}
