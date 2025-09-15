using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{

    class DailyLimitExceededException
    {
        public static void  Withdraw()
        {
            Console.WriteLine("Enter the amount ");
            int withdrawl = int.Parse(Console.ReadLine());
            if (withdrawl > 50000)
            {
                throw new Exception("This cannot be the value and should be less than 500000");
            }
            else
            {
                Console.WriteLine("The amount is sufficient");
            }
        }
    }
    class ExceptionHandlingProgram1
    {
        static void Main()
        {
            try
            {
                DailyLimitExceededException.Withdraw();
            }

            catch (Exception dle)
            {
                Console.WriteLine(dle.Message);
            }

            Console.ReadLine();

        }
    }
}
