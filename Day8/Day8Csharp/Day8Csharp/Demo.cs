using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8Csharp
{

    class Mycollection
    {
        public static IEnumerable<int> GetEveneNumber(List<int> numbers)
        {
            foreach(int number in numbers)
            {
                if (number % 2 == 0)
                {
                    yield return number;
                }
            }
        }

    }
    class Demo
    {
      static void Main()
        {
            List<int> nums = new List<int> { 1, 2, 4, 5, 8, 90, 67 };


            IEnumerable<int> evennum = Mycollection.GetEveneNumber(nums);

            foreach(int n in nums)
            {
                Console.WriteLine($" Even numbers is {n}");
            }

            IList<string> fruits = new List<string>();

            fruits.Add("Apple");
            fruits.Add("Orange");
            fruits.Add("grapes");
            fruits.Add("mango");

            Console.ReadLine();
        }

    }
}
