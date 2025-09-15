using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4Csharp
{

    class Shape
    {
        protected float L,B,R;
        public virtual float Area()
        {
            return 3.14f * R * R;
        }

        public virtual float Circumference()
        {
            return 2 * 3.14f * R;
        }
    }

    class Rectangle : Shape
    {
        public void GetLB()
        {
            Console.WriteLine("Enter length");
            L = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter breadth");
            B= float.Parse(Console.ReadLine());

        }

        public override float Area()
        {
            GetLB();
            return L * B;
        }

        public override float Circumference()
        {
            return 2 * (L + B);
        }
    }

    class Circle : Shape
    {
        public void GetRadius()
        {
            Console.WriteLine("Enter the Radius");
            R = float.Parse(Console.ReadLine());
        }

        public override float Area()
        {
            return 11.45f;
        }
    }
    class OverridingEg
    {
        static void Main()
        {
            Rectangle rectangle = new Rectangle();
            Console.WriteLine("The area of rect is {0}",rectangle.Area());
            Console.WriteLine("Rectangle circumference is {0}",rectangle.Circumference());

            Circle circle = new Circle();

            Console.WriteLine("Area  and circumference of circle {0},{1}",circle.Area(),circle.Circumference());

            Console.WriteLine("___________________________________________________");

            circle.GetRadius();
            Console.WriteLine("Area  and circumference of circle {0},{1}", circle.Area(), circle.Circumference());

            Shape shape = new Shape();

            Console.WriteLine(shape.Area());
            Console.WriteLine(shape.Circumference());

            shape = new Rectangle(); // covariance
            Console.WriteLine(shape.Area());
            Console.WriteLine(shape.Circumference());

            Console.ReadLine();
        }
    }
}
