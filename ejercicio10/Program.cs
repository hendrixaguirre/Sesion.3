namespace ejercicio10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----Bienvenido al programa para determinar si la contraseña es correcta o no----");
            Console.Write("Ingrese la contraseña: "); string contraseña = Console.ReadLine()!;
            string contraseña1 = "240907";
            do
            {
                Console.WriteLine("Contraseña incorrecta, intente nuevamente!!\n");
                Console.Write("- Ingrese la contraseña: "); contraseña = Console.ReadLine()!;

            } while (contraseña != contraseña1);
            {
                Console.WriteLine("* Contraseña correcta, bienvenido al sistema");
            }
        }
    }
}
