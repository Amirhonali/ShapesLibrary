using System;
using System.Collections.Generic;
using ShapesLibrary;

namespace ShapesConsoleApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Пример работы библиотеки ShapesLib");

            // Создаём несколько фигур
            List<IShape> shapes = new List<IShape>
            {
                new Circle(5),
                new Triangle(3, 4, 5)
            };

            foreach (var shape in shapes)
            {
                Console.WriteLine($"Площадь {shape.GetType().Name}: {shape.GetArea()}");
            }

            // Проверка прямоугольного треугольника
            Triangle t = new Triangle(3, 4, 5);
            Console.WriteLine($"Треугольник 3-4-5 прямоугольный? {t.IsRightTriangle()}");

            // Взаимодействие с пользователем
            Console.WriteLine("\nВведите радиус круга:");
            double r = double.Parse(Console.ReadLine());
            Circle userCircle = new Circle(r);
            Console.WriteLine($"Площадь вашего круга: {userCircle.GetArea()}");

            Console.WriteLine("Введите стороны треугольника через пробел (a b c):");
            string[] sides = Console.ReadLine().Split();
            double a = double.Parse(sides[0]);
            double b = double.Parse(sides[1]);
            double c = double.Parse(sides[2]);
            Triangle userTriangle = new Triangle(a, b, c);
            Console.WriteLine($"Площадь вашего треугольника: {userTriangle.GetArea()}");
            Console.WriteLine($"Прямоугольный ли он? {userTriangle.IsRightTriangle()}");
        }
    }
}