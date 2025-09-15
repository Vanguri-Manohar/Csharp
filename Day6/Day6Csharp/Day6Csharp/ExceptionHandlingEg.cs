using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{
    class ExceptionHandlingEg
    {
        static void Main()
        {
            int a = 10, b = 5;
            
            try
            {
                string[] books = { "ooas", "AI", "DS" };
                Console.WriteLine(books[3]);
                int result = a / b;
                Console.WriteLine(result);

                try
                {
                    Console.WriteLine("Nested try block");
                }
                catch(Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            catch(DivideByZeroException ed)
            {
                Console.WriteLine(ed);
            }

            catch(IndexOutOfRangeException ior)
            {
                Console.WriteLine(ior.Message);
                
            }
            finally
            {
                Console.WriteLine("Thanks");
            }
            Console.ReadLine();
        }
    }
}
