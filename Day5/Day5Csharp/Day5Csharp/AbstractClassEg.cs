using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day5Csharp
{
    abstract class Shapes
    {
        public string prop1 { get; set; }

        public abstract float perimeter { get; set; }
        public abstract int Area();

        

        public Shapes(string s)
        {
            prop1 = s;
            Console.WriteLine("The string is constructed is {0}",prop1);
        }
        public void DrawShape()
        {
            Console.WriteLine("Drawing the Shape......");
        }

        public virtual void ShapeTypes()
        {
            Console.WriteLine("this is base type shape");
        }
    }

    class Square : Shapes
    {
        int side = 0;
        public override float perimeter { get; set; }
        public Square(int n,string s):base(s)
        {
            side = n;
        }
        public override int Area()
        {
            return side * side;
        }
        public new void DrawShape()
        {
            Console.WriteLine("Drawing the Shape square......");
        }

        public override void ShapeTypes()
        {
            base.ShapeTypes();
            Console.WriteLine("This is sub shapetypes");
        }

       
    }
    class AbstractClassEg
    {
        static void Main()
        {
            Shapes shape = new Square(6,"Base");
            Console.WriteLine("The area of square is {0}",shape.Area());
            //shape.DrawShape();
            Square s = new Square(7,"Manohar");
            Console.WriteLine("The area of square is {0}", s.Area());
            //s.DrawShape();

            shape.ShapeTypes();
            Console.ReadLine();
        }
    }
}
