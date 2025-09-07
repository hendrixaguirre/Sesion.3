namespace ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--Bienvenido al programa para calcular la suma de n números naturales--");
            int suma = 0;
            int contador = 1;
            Console.Write("Ingrese un número natural: "); int num = Convert.ToInt32(Console.ReadLine());
            while (contador <= num) 
            {
                suma += contador;
                contador++;
            }
            Console.WriteLine($"La suma de los {num} primeros números naturales es: {suma}");
            Console.WriteLine("\nGracias por utilizar el programa!!");
        }
    }
}
