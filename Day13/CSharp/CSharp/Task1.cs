using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp
{
    class Task1
    {
        public static void Main()
        {
            int n1 = 10, n2 = 20, n3 = 30;
            var (min1, max1, avg1) = Calculate(n1, n2, n3);
            Console.WriteLine($"Minimum value:{min1} Maximum Value: {max1} Average Value:{avg1}");
            Console.Read();
        }
        public static (int min1, int max1, double avg1) Calculate(int x, int y, int z)
        {
            int min1 = Math.Min(x, Math.Min(y, z));
           
            int max1 = Math.Max(x, Math.Max(y, z));
            double avg1 = (x + y + z) / 3.0;
            return (min1, max1, avg1);
        }
    }
}
