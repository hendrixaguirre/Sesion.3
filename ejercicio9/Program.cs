namespace ejercicio9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----Bienvenido al programa para calcular\n    el promedio de calificaciones----");
            Console.Write("Ingrese el número de calificaciones que desea promediar: "); int cantidad = int.Parse(Console.ReadLine()!);
            List<int> calificaciones = new List<int>();
            int suma = 0;
            double promedio = 0;
            int i=1;
            while (i <= cantidad)
            {
                Console.Write($"Ingrese la calificación {i}: "); int calificacion = int.Parse(Console.ReadLine()!);
                calificaciones.Add(calificacion);
                suma += calificacion;
                i++;
            }
            promedio = suma / cantidad;
            Console.WriteLine($"El promedio de las {cantidad} calificaciones es: {promedio}");
            Console.WriteLine("\nGracias por utilizar el programa!!");   
        }
    }
}
