using System;
using ShapesLibrary;

namespace ShapesLibrary
{
    public class Triangle : IShape
    {
        public double A { get; }
        public double B { get; }
        public double C { get; }

        public Triangle(double a, double b, double c)
        {
            if (a + b <= c || a + c <= b || b + c <= a)
                throw new ArgumentException("Такого треугольника не существует");

            A = a;
            B = b;
            C = c;
        }

        public double GetArea()
        {
            double s = (A + B + C) / 2.0;
            return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
        }

        public bool IsRightTriangle()
        {
            double[] sides = new double[] { A, B, C };
            Array.Sort(sides);
            return Math.Abs(sides[0] * sides[0] + sides[1] * sides[1] - sides[2] * sides[2]) < 1e-9;
        }
    }
}