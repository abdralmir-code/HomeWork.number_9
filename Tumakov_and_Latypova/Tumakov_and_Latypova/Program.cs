using System;
namespace Tumakov_and_Latypova
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 10.1
            Console.WriteLine("Задание 10.1 - ACipher");
            ACipher aCipher = new ACipher();    
            string encoded = aCipher.encode("Привет");
            Console.WriteLine(encoded);
            string decoded = aCipher.decode(encoded);
            Console.WriteLine(decoded);
            Console.WriteLine("Задание 10.1 - BCipher");
            BCipher bCipher = new BCipher();
            string encodedB = bCipher.encode("Пока");
            Console.WriteLine(encodedB);
            string decodedB = bCipher.decode(encodedB);
            Console.WriteLine(decodedB);
            // Задание 10.2
            Console.WriteLine("Задание 10.2");
            Figure figure = new Figure();
            figure.ColorChange();
            Circle circle = new Circle();
            circle.HorizontalMovement();
            Rectangle rectangle = new Rectangle();
            rectangle.Square();
            Point point = new Point();
            point.VerticalMovement();
        }
    }
}



