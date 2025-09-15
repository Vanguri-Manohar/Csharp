using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4Csharp
{

    class Student
    {
        private string Rollno;
        private string name;
        private string Class;

        public void GetData()
        {
            Console.WriteLine("Enter the rol no");
            Rollno = Console.ReadLine();
            Console.WriteLine("Enter the name");
            name = Console.ReadLine();
            Console.WriteLine("Enter the Class");
            Class = Console.ReadLine();
        }

        public void PutData()
        {
            Console.WriteLine("The roll no is {0}",Rollno);
            Console.WriteLine("The name is {0}",name);
            Console.WriteLine("The class is {0}",Class);
        }
    }

    class Marks : Student
    {
        public int[] a = new int[5];
        public void GetMarks()
        {
            
            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine("Enter Subject {0}", i + 1);
                a[i] = int.Parse(Console.ReadLine());
            }

        }

        public void PutMarks()
        {
            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine("Subject {0} is {1} ", i + 1,a[i]);
            }
        }
        
    }

    class Results : Marks
    {
        int total = 0;
        public void GetResults()
        {
            for(int i = 0; i <= a.Length; i++)
            {
                total += a[i];
            }
        }

        public void putResults()
        {
            Console.WriteLine("__________Results____________");
            PutData();
            PutMarks();
            Console.WriteLine("Total marks {0}",total);
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Results results = new Results();
            results.GetData();
            results.PutData();
            Console.Read();

        }
    }
}
