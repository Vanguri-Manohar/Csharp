using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day10Csharp
{
    
    class AnonymousMethods
    {
        delegate void Print(int v);
        static void Main()
        {
            int i = 100;
            Print p = delegate (int x) // delegate associated with an anonymous function
              {
                  x += i;
                  Console.WriteLine("We are inside the Anonymous Method {0} ",x);
              };

            p(10);  // invoking the delegate object to call the anonymus method


            // example 2

            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            int[] evennos=Array.FindAll(numbers,delegate(int n)
                {
                return n % 2 == 0;
                });
            Console.WriteLine("------evennos are----");

            foreach(int item in evennos)
            {
                Console.WriteLine(item);
            }

            // Types of delegates Example

            Console.WriteLine("----Predicate Delegate Types-----");
            Predicate<string> checkupper = delegate (string s)
              {
                  return s.Equals(s.ToUpper());
              };
            bool res = checkupper("MANOHAR");
            Console.WriteLine(res);
            res = checkupper("hello delegate");
            Console.WriteLine(res);

            // with lambda
            Predicate<string> isupper = s => s.Equals(s.ToUpper());
            Console.WriteLine(isupper("hello world"));

            Console.WriteLine("-----function delegate-----");

            Func<int> getRandomNumber = delegate ()
            {
                Random r = new Random();
                return r.Next(1, 100);
            };
            int rand = getRandomNumber();
            Console.WriteLine(rand);

            // with lambda

            Func<int> randomgen = () => new Random().Next(1, 100);
            Console.WriteLine(randomgen());

            //eg2 for func delagate with  lambda

            Func<int, int, int> sum = (n1, n2) => n1 + n2;
            Console.WriteLine(sum(20,30));

            Console.WriteLine("-----Action Delegate-----");

            Action<int> actiondel = delegate (int n)
              {
                  Console.WriteLine(n+5);
              };
            actiondel(10);

            Action<int> addaction = n => Console.WriteLine(n+10);
            addaction(15);

            //Task1
            Console.WriteLine("----------Task1--------------------");
            int[] numbers1 = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };


            Predicate<int> nodivisibleby3 = delegate (int x)
            {
                return x % 3 == 0;
            };

            int[] nodivisible = Array.FindAll(numbers, nodivisibleby3);

            foreach (var m in nodivisible)
            {
                Console.WriteLine(m);
            }

            // lambda function

            Console.WriteLine("----------using lambda-----");
            int[] resultLambda = Array.FindAll(numbers1, x => x % 3 == 0);

            foreach (var m in resultLambda)
            {
                Console.WriteLine(m);
            }
            Console.WriteLine("-------------------------------------------");
            // using function delegate using lambda

            Func<int, int, int> prod = (num1, num2) => (num1 * num2);
            Console.WriteLine(prod(5,10));

            Console.WriteLine("--------------------");

            Func<int,int,int> prod1 = delegate (int n1,int n2)
            {
                return n1 * n2;
            };
            int rand1 = prod1(10,10);
            Console.WriteLine(rand1);


            Console.ReadLine();
        }
    }
}
