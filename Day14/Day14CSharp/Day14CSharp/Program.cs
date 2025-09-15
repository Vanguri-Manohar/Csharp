using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day14CSharp
{

    class Person
    {
        public string Name { get; set; }
    }
    class Program
    {
        static void CheckType(object obj)
        {
            switch (obj)
            {
                case Person p:
                    Console.WriteLine("obj is Person Type");
                    Console.WriteLine($"Name of of the person:{p.Name}");
                    break;

                case int i:
                    Console.WriteLine("obj is Integer");
                    Console.WriteLine($"value of int is {i}");
                    break;
                default:
                    Console.WriteLine("obj is some other type");
                    break;
            }

        
        }

        static void Main(string[] args)
        {
            var person = new Person { Name = "Manohar" };
            CheckType(56);
            CheckType(person);
            //CheckType("Hi");

            // property pattern driver
            //WriteStringLEngth("C Sharp");
            //WriteStringLEngth(" ");
            //WriteStringLEngth("A");

            Console.ReadLine();

        }

        //public static string GetNumberSign(int n)
        //{
        //switch (n)
        //{
        //    case n < 0:
        //        return "negative number";
        //        break;
        //    case 0:
        //        return "Number Zero";
        //    case >= 1:
        //        return "Positive number";
        //}
        //return n switch
        //{
        //    < 0 => "Negative number",
        //    0 => "Zero number",
        //    >= 1 => "Positive number"
        //};
    }

        // property pattern
        //public static void WriteStringLEngth(string str)
        //{
        //    if(str is null)
        //    {
        //        Console.WriteLine("It is a null string");
        //        return;
        //    }
        //    if(str is {Length:0 })
        //    {
        //        Console.WriteLine("Empty string");
        //        return;
        //    }

        //    if(str is { Length: 1 })
        //    {
        //        Console.WriteLine("is is length 1");
        //        return;
        //    }
        //    else
        //    {
        //        Console.WriteLine("more than 1 length");
        //        return;
        //    }
        //}

        // positional pattern

        public struct CheckBooleanData
        {
            public bool Data1 { get; set; }
            public bool Data2 { get; set; }

            public void unWrap(out bool d1,out bool d2)
            {
                d1 = Data1;
                d2 = Data2;

            }
        }


        // positional pattern with logical "AND" and "OR"
        //public static bool LogicalAnd(CheckBooleanData n1)
        //{
        //    // using switch expressions

        //    return n1 switch
        //    {
        //        (false,false)=>false;
        //        (true,false)=>false;
        //        (false,true)=>false;
        //        (true,true)=>true;
        //    }
        //}

        //public static bool LogicalOR(CheckBooleanData n1)
        //{
        //    // using switch expressions

        //    switch (n1)
        //    {
        //        case (false, false) return false;
        //        case (true, false) return true;
        //        case (false, true) => return true;
        //        case (true, true) => return true;
        //    };
        //}
      
    }

