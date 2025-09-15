using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{
    class Student
    {

    }
    class Program
    {
        static void Main(string[] args)
        {
            //int a = 36, b = 3;
            //Console.WriteLine("----------------- Arthimetic Expressions -------------");
            //Console.WriteLine($"a+b={a+b}");
            //Console.WriteLine($"a-b={a - b}");
            //Console.WriteLine($"a*b={a * b}");
            //Console.WriteLine($"a/b={a/b}");

            //Console.WriteLine("---------------- Relational Experssions ----------");

            //Console.WriteLine($"a>b ={a>b}");
            //Console.WriteLine($"a<b ={a < b}");
            //Console.WriteLine($"a==b ={a == b}");
            //Console.WriteLine($"a!=b ={a != b}");
            //Console.WriteLine($"a>=b ={a >= b}");
            //Console.WriteLine($"a<=b ={a <= b}");

            //Console.WriteLine("---------------- Equality ----------");

            int m = 5;
            int xy = 5;
            Console.WriteLine(m==xy);
            Console.WriteLine(xy.Equals(m));

            object a = new object();
            object b= new object();

            Student s1 = new Student();
            //Student s2 = new Student();
            

            Student s2 = s1;

            Console.WriteLine(s1 == s2);

            Console.WriteLine(Object.ReferenceEquals(s1,s2));

            string str1 = "Morning";
            string str2 = "Morning1";
            Console.WriteLine($"str1==str2 :{str1==str2}"); //true
            Console.WriteLine($"str1.Equals(str2) :{str1.Equals(str2)}");
            Console.WriteLine(Object.ReferenceEquals(str1,str2));
            Console.WriteLine(str1.CompareTo(str2));

            Console.ReadLine();










        }
    }
}
