using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day3Csharp
{
    class MethodsnParameters
    {
        public static void SimpleValueMethod(int j)
        {
            j = 100;
            Console.WriteLine("js value is {0}", j);

        }

        // by reference

        public static void SimpleRefMethod(ref int j)
        {
            j = 100;
            Console.WriteLine("js value is {0}", j);

        }

        public static int Caluclate(int n1, int n2, out int sum, out int product,out int divide)
        {
            sum = n1 + n2;  // output value
            product = n1 * n2;//output value
            divide = n1 / n2;
            return n1 - n2;  //return value
        }
        //parameter array
        public static int AddElements(int x,int y,params int[] arr)
        {
            int sum = 0;
            foreach(int n in arr)
            {
                sum += n;
            }

            return sum;
        }

        public static void ParamsMethod(params int[] number)
        {
            Console.WriteLine("There are {0} elements",number.Length);
            foreach(int i in number)
            {
                Console.WriteLine(i);
            }
        }
    }

    class Tester
    {
        public static void Main()
        {
            int i = 10;
            MethodsnParameters.SimpleValueMethod(i);
            Console.WriteLine("Is value is {0}", i);
            Console.WriteLine("-----------------------------------------------------------------");
            MethodsnParameters.SimpleRefMethod(ref i);
            Console.WriteLine("Is value is {0}", i);

            Console.WriteLine("______________________________");
            int total, prod, div, diff;
            diff = MethodsnParameters.Caluclate(100,20,out total,out prod,out div);
            Console.WriteLine($"The sum is {total}, product is {prod} and difference is {diff} and division is {div}");


            Console.WriteLine("--------------parameter array----------");

            //Console.WriteLine(MethodsnParameters.AddElements());
            Console.WriteLine(MethodsnParameters.AddElements(5,6,2));

            Console.WriteLine("***************************************************");
            int[] num = new int[3];
            num[0] = 10;
            num[1] = 20;
            num[2] = 30;

            MethodsnParameters.ParamsMethod(); //0 argument
            MethodsnParameters.ParamsMethod(num);
            MethodsnParameters.ParamsMethod(1,2,3,4,5,6,7);

            Console.Read();


        }
    }
}
