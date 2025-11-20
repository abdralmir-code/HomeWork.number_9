using System;
namespace Tumakov_and_Latypova
{
    internal class Circle : Point, IBasicOperations
    {
        public void Square()
        {
            Console.Write("Введите радиус окружности: ");
            string input = Console.ReadLine();
            if (double.TryParse(input, out double radius))
            {
                double Square = Math.PI * (radius * radius);
                Console.WriteLine($"Площадь круга равна: {Square}");
            }
        }
    }
}
