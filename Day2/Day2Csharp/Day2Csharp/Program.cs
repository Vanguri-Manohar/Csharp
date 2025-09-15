using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2Csharp
{

    class ArraysEg
    {
        public static void SingleDimension()
        {
            int[] arr = new int[] { 42, 6, 8, 35, 3 };
            Console.WriteLine(arr.Rank);

            foreach(int n in arr)
            {
                Console.WriteLine(n);
            }
        }

        public static void TwoDimension()
        {
            int[,] arr = new int[2, 3] { { 1, 2, 3 }, { 4, 5, 6 } };
            //for(int i = 0; i < 2; i++)
            //{
            //    for(int j = 0; j < 3; j++)
            //    {
            //        Console.WriteLine(arr[i,j]);
            //    }
            //    Console.WriteLine();
            //}
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    Console.Write(arr[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            ArraysEg.SingleDimension();
            ArraysEg.TwoDimension();
            Console.ReadLine();
        }
    }
}
