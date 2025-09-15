using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{

    class Inputs
    {
        public static void Student()
        {
            int[] arr = new int[3];
            int total = 0;
            float average;
            Console.WriteLine("Enter the marks");
            for(int i = 0; i < 3; i++)
            {
                Console.WriteLine("Enter the marks {0}",i+1);
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            for(int i=0;i<3;i++)
            {
                if (arr[i] < 0 || arr[i]> 100)
                {
                    throw new Exception("Scores can not be Negative!!");
                   
                }
                else
                {
                    total += arr[i];
                }
               
            }
            average = total/3;

            Console.WriteLine("The average is {0},{1}",average,total);


           
            
        }
    }
    class ExceptionHandlingProgram2
    {
        static void Main()
        {
            try
            {
                Inputs.Student();
            }
            catch(Exception nv)
            {
                Console.WriteLine(nv.Message);
            }

            finally
            {
                Console.WriteLine("Grade calculation complete");
            }

            Console.ReadLine();
        }
    }
}
