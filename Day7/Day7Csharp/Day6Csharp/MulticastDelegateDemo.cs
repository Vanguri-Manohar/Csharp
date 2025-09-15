using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{
    public delegate long SquareDelegate(int side);
    public delegate void UserDelegate(string message);
    class MulticastDelegateDemo
    {
        public static long AreaofSquare(int side)
        {
            return side * side;
        }

        public static long PerimeterOfSquare(int side)
        {
            return 4 * side;
        }

        public static void DisplayUser(string Message)
        {
            Console.WriteLine($"{Message} User");
        }

        public static void DisplayAdmin(string Message)
        {
            Console.WriteLine($"{Message} Admin");
        }

        static void Main()
        {
            SquareDelegate squareDelegate = new SquareDelegate(AreaofSquare);
            Console.WriteLine($"Area of the Square :{squareDelegate(5)}");

            squareDelegate += PerimeterOfSquare;

            //Console.WriteLine($"perimeter of the Square :{squareDelegate(5)}");

            // explicit invokation

            Console.WriteLine($"{squareDelegate.Invoke(5)}");


            UserDelegate userDelegate = new UserDelegate(DisplayUser);
            userDelegate += DisplayAdmin;

            userDelegate.Invoke("Hello");
            Console.ReadLine();
        }
    }
}
