using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{
    class Program1
    {
        static void Main()
        {
            int[] arr = new int[5];
            Console.WriteLine("Enter the array elements");

            for(int i = 0; i < 5; i++)
            {
                Console.WriteLine("Enter the element {0}",i+1);
                arr[i] = int.Parse(Console.ReadLine());
            }
            int total = 0;
            for (int i = 0; i < 5; i++)
            {
                total += arr[i];
                
            }
            float discount;
            discount = (0.1f) * total;

            int discountamount = (int)((total)-(discount));

            Console.WriteLine("The total after discount is {0}", discountamount);

            Console.ReadLine();

        }
    }
}
