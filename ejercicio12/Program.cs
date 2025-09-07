namespace ejercicio12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----Bienvenido al programa que convierte días de semanas y días----");
            Console.Write("Ingrese la cantidad de días que desea convertir: "); int dias = int.Parse(Console.ReadLine()!);
            if (dias >= 0)
            {
                int semanas = dias / 7;
                int diasRestantes = dias % 7;
                Console.WriteLine($"Las semanas son: {semanas}");
                Console.WriteLine($"Los días restantes son: {diasRestantes}");  
            }
            else
            {
                Console.WriteLine("El número ingresado no es válido");
            }
            Console.WriteLine("\nGracias por utilizar el programa!!");
        }
    }
}
