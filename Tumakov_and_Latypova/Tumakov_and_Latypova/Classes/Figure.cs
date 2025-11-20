using System;
namespace Tumakov_and_Latypova
{
    public interface IBasicOperations
    {
        void HorizontalMovement();
        void VerticalMovement();
        void ColorChange();
        void StatusPool();
    }
    internal class Figure : IBasicOperations
    {
        public string color;
        public State state;
        public void ColorChange()
        {
            Console.Write("Введите цвет фигуры, который вы хотите: ");
            string Color = Console.ReadLine();
            this.color = Color;
            Console.WriteLine($"Цвет фигуры {this.color}");
        }
        public void HorizontalMovement()
        {
            Console.Write("Введите вашу начальную координату по оси OX: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int X))
            {
                Console.WriteLine($"Ваша координата по оси OX {X}");
            }
            Console.Write("Куда вы собираетесь сдвинуться <вправо>/<влево>: ");
            string Right_or_Left = Console.ReadLine();  
            if (Right_or_Left is "вправо")
            {
                Console.Write("Введите положительное число, на которое хотите сдвинуться вправо: ");
                string X_Right_input = Console.ReadLine();
                if (int.TryParse(X_Right_input, out int X_Right))
                {
                    int Coordinates_R = X + X_Right;
                    Console.WriteLine($"Ваша координата: {Coordinates_R}");
                }
            }
            else if (Right_or_Left is "влево")
            {
                Console.Write("Введите отрицательное число, на которое хотите сдвинуться влево: ");
                string X_Left_input = Console.ReadLine();
                if (int.TryParse(X_Left_input, out int X_Left))
                {
                    int Coordinates_L = X + X_Left;
                    Console.WriteLine($"Ваша координата: {Coordinates_L}");
                }
            }
        }
        public void StatusPool()
        {
            Console.Write("Введите состояние <visible>/<invisible>: ");
            string input = Console.ReadLine();
            if (input is "visible")
            {
                this.state = State.visible;
                Console.WriteLine($"Состояние: {state}");
            }
            else
            {
                this.state = State.invisible;
                Console.WriteLine($"Состояние: {state}");
            }
        }
        public void VerticalMovement()
        {
            Console.Write("Введите вашу начальную координату по оси OY: ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int Y))
            {
                Console.WriteLine($"Ваша координата по оси OY: {Y}");
            }
            Console.Write("Куда вы собираетесь сдвинуться <вверх>/<вниз>: ");
            string Up_or_Down = Console.ReadLine();
            if (Up_or_Down is "вверх")
            {
                Console.Write("Введите положительное число, на которое хотите сдвинуться вверх: ");
                string Y_Up_input = Console.ReadLine();
                if (int.TryParse(Y_Up_input, out int Y_Up))
                {
                    int Coordinates_Up = Y + Y_Up;
                    Console.WriteLine($"Ваша координата: {Coordinates_Up}");
                }
            }
            else if (Up_or_Down is "вниз")
            {
                Console.Write("Введите отрицательное число, на которое хотите сдвинуться вниз: ");
                string Y_Down_input = Console.ReadLine();
                if (int.TryParse(Y_Down_input, out int Y_Down))
                {
                    int Coordinates_Down = Y + Y_Down;
                    Console.WriteLine($"Ваша координата: {Coordinates_Down}");
                }
            }
        }
    }
}
