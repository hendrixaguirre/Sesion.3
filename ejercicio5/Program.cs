namespace ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----Bienvenido al menú----");
            Console.WriteLine(" 1. Saludar\n 2. Fecha actual\n 3. Salir del programa");
            Console.Write("Ingrese su opción (1-3): "); string opcion = Console.ReadLine()!;
            switch (opcion)
            {
                case "1":
                    Console.WriteLine("Hola, cómo estás?");
                    break;
                case "2":
                    Console.WriteLine($"La fecha actual es: {DateTime.Now:dd/MM/yyyy}");
                    break;
                case "3":
                    Console.WriteLine("Has salido del programa");
                    break;
            }

            Console.WriteLine("\nGracias por utilizar el programa!!");
        }
    }
}
