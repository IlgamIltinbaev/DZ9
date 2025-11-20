using ACipherClass;
using BCipherClass;
using PointClass;
using CircleClass;
using RectangleClass;
using CipherInterface;
namespace Tymakov
{
    class Program
    {
        public void Test(ICipher cipher, string text)
        {
            Console.WriteLine($"Метод {cipher}:");
            string result = cipher.Encode(text);
            Console.WriteLine($"Результат шифровки:{result}");
            result = cipher.Decode(result);
            Console.WriteLine($"Результат дешифровки:{result}");
        }
        public static void Main()
        {
            //Упражнение 10.1
            Console.WriteLine("\tУпражнение 10.1");
            string text = "пахлома";
            Console.WriteLine($"Текст для проверки:{text}");
            Program mc = new Program();
            ICipher A = new ACipher();
            mc.Test(A, text);
            ICipher B = new BCipher();
            mc.Test(B, text);
            //Домашнее задание 10.1
            Console.WriteLine("\tДомашнее задание 10.1");
            Point Point = new Point("Красный", true, 35, 40);
            Circle Circle = new Circle("Бирюзовый", false, 10, 10, 9);
            Rectangle Rectangle = new Rectangle("Черный", true, 20, 15, 8, 6);
            Point.PrintInfo();
            Point.MoveToVertical(10);
            Point.ChoiceColor("Синий");
            Point.PrintInfo();
            Circle.PrintInfo();
            Circle.MoveToHorizontal(-10);
            Console.WriteLine($"Площадь окружности:{Circle.GetArea():F3}");
            Rectangle.PrintInfo();
            Rectangle.MoveToHorizontal(-5);
            Rectangle.MoveToVertical(20);
            Console.WriteLine($"Площадь прямоугольника:{Rectangle.GetArea():F3}");
        }

    }
}