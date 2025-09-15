using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2Csharp
{
   struct Student
    {
        public float mathsmarks;
        public float sciencemarks;
    }
    class UserDefinedValueTypes
    {
        static void Main()
        {
            Student s1 = new Student();
            s1.mathsmarks = 91.5f;
            s1.sciencemarks = 80f;
            Student s2 = s1;
            Console.WriteLine(s1.mathsmarks+s1.sciencemarks);
            Console.WriteLine(s2.mathsmarks + s2.sciencemarks);
            

            Console.WriteLine("after changing....................");
            s1.mathsmarks = 50f;
            Console.WriteLine(s2.mathsmarks+s2.sciencemarks);
            
            Console.WriteLine(s1.mathsmarks + s1.sciencemarks);
            Console.WriteLine("**************************************");
            Enumerations.Enumoperations();
            Console.ReadLine();
        }
    }
    enum cities {Agra,Banglore,Chennai,Delhi,Hyderabad,Vizag}
    
    class Enumerations
    {
        public static void Enumoperations()
        {
            foreach(int c in Enum.GetValues(typeof(cities)))
            {
                if (c == 1)
                {
                    Console.WriteLine(Enum.GetName(typeof(cities), c) + " " + "is a Garden City");
                }
                else if (c == 2)
                {
                    Console.WriteLine(Enum.GetName(typeof(cities), c) + " " + "is a Garden City");
                }
                else if (c == 3)
                {
                    Console.WriteLine(Enum.GetName(typeof(cities), c) + " " + "is a Garden City");
                }
                else if (c == 4)
                {
                    Console.WriteLine(Enum.GetName(typeof(cities), c) + " " + "is a Garden City");
                }

            }
            foreach(var x in Enum.GetValues(typeof(cities)))
            {
                Console.WriteLine(x);
            }
            

        }
    }

}


