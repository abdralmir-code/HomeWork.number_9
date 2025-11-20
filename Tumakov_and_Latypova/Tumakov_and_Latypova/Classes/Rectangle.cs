using System;
namespace Tumakov_and_Latypova
{
    internal class Rectangle : Point
    {
        public void Square()
        {
            Console.Write("Введите длину: ");
            string input1 = Console.ReadLine();
            Console.WriteLine("Введите ширину: ");
            string input2 = Console.ReadLine();
            if ((double.TryParse(input1, out double output1)) && (double.TryParse(input2, out double output2)))
            {
                double Square = output1 * output2;
                Console.WriteLine($"Площадь прямоугольника равна: {Square}");
            }
        }
    }
}
