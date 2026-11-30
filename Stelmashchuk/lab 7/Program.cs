using System;

namespace Lab7
{
    public class Vector
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Vector() : this(0, 0)
        {
        }

        public Vector(double x, double y)
        {
            X = x;
            Y = y;
        }

        public static Vector operator -(Vector v)
        {
            if (v is null)
                throw new ArgumentNullException(nameof(v));

            return new Vector(-v.X, -v.Y);
        }

        public static Vector operator +(Vector v1, Vector v2)
        {
            if (v1 is null || v2 is null)
                throw new ArgumentNullException(v1 is null ? nameof(v1) : nameof(v2));

            return new Vector(v1.X + v2.X, v1.Y + v2.Y);
        }

        public static bool operator ==(Vector? v1, Vector? v2)
        {
            if (ReferenceEquals(v1, v2))
                return true;
            if (v1 is null || v2 is null)
                return false;

            return Math.Abs(v1.X - v2.X) < 1e-9 && Math.Abs(v1.Y - v2.Y) < 1e-9;
        }

        public static bool operator !=(Vector? v1, Vector? v2)
        {
            return !(v1 == v2);
        }

        public static Vector operator *(Vector v, double scalar)
        {
            if (v is null)
                throw new ArgumentNullException(nameof(v));

            return new Vector(v.X * scalar, v.Y * scalar);
        }

        public static Vector operator *(double scalar, Vector v)
        {
            return v * scalar;
        }

        public static double operator *(Vector v1, Vector v2)
        {
            if (v1 is null || v2 is null)
                throw new ArgumentNullException(v1 is null ? nameof(v1) : nameof(v2));

            return v1.X * v2.X + v1.Y * v2.Y;
        }

        public double Length()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        public void Print(string? label = null)
        {
            if (!string.IsNullOrEmpty(label))
                Console.WriteLine($"{label} = ({X:F2}; {Y:F2})");
            else
                Console.WriteLine($"({X:F2}; {Y:F2})");
        }

        public override string ToString()
        {
            return $"({X:F2}; {Y:F2})";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Vector other)
                return this == other;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Vector v1 = new Vector(3, 4);
            Vector v2 = new Vector(1, -2);

            v1.Print("v1");
            v2.Print("v2");
            Console.WriteLine($"Length v1: {v1.Length():F2}");
            Console.WriteLine($"Length v2: {v2.Length():F2}");
            Console.WriteLine();

            Vector negV1 = -v1;
            negV1.Print("-v1");
            Console.WriteLine();

            Vector sum = v1 + v2;
            sum.Print("v1 + v2");
            Console.WriteLine();

            Vector multRight = v2 * 2;
            Vector multLeft = 2 * v2;
            multRight.Print("v2 * 2");
            multLeft.Print("2 * v2");
            Console.WriteLine();

            double dotProduct = v1 * v2;
            Console.WriteLine($"v1 * v2 = {dotProduct:F2}");
            Console.WriteLine();

            Vector v3 = new Vector(3, 4);
            v3.Print("v3");

            Console.WriteLine($"v1 == v2: {v1 == v2}");
            Console.WriteLine($"v1 != v2: {v1 != v2}");
            Console.WriteLine($"v1 == v3: {v1 == v3}");
            Console.WriteLine($"v1 != v3: {v1 != v3}");
        }
    }
}
