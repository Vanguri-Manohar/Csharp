using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day14CSharp
{
    class IteratorsEg
    {
        public static IEnumerable<string> GetData()
        {
            List<string> colors = new List<string>() { "Red", "Blue", "Green", "Yellow", "Rose" };
            foreach(var items in colors)
            {
                yield return items;
            }
        }

        // example for yeild with return and break
        public static IEnumerable<int>GetRandomYears()
        {
            int year;
            while (true)
            {
                Random random = new Random();
                year = random.Next(1900, 2025);
                if (year % 4 == 0)
                {
                    Console.WriteLine($" Leap year {year} Encounterd");
                    yield break;
                }

                yield return year;
            }
            Console.WriteLine("Method Done");
        }
        static void Main()
        {
            IEnumerable<string> retcolours = GetData();
            foreach(var i in retcolours)
            {
                Console.WriteLine(i);
              
            }
            foreach()
            Console.ReadLine();
        }
    }
}
