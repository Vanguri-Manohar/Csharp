using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day9Csharp
{
    class PersonDescription
    {
        public string Firstname, Lastname;
        public PersonDescription(string f,string l)
        {
            this.Firstname = f;
            this.Lastname = l;
        }
    }
    class Person
    {
        public int Age;
        public PersonDescription desc; //compostion

        public Person(int a,string fn,string ln)
        {
            Age = a;
            desc = new PersonDescription(fn, ln);
        }

        public object ShallowCopy()
        {
            return this.MemberwiseClone();
        }

        public Person DeepCopy()
        {
            Person pcopy = new Person(this.Age, desc.Firstname, desc.Lastname);
            return pcopy;
        }
    }
    class DeepvsShallow
    {
        static void Main()
        {
            Person p1 = new Person(21, "Manohar", "Vanguri");
            Person p2 = (Person)p1.ShallowCopy();
            Console.WriteLine($"p1.age is {p1.Age},p1's fn is {p1.desc.Firstname}");
            Console.WriteLine($"p2.age is {p2.Age},p2's fn is {p2.desc.Firstname}");
            p2.desc.Firstname = "Kishor";
            Console.WriteLine("-------------------");
            Console.WriteLine(p1.desc.Firstname);
            Console.WriteLine(p2.desc.Firstname);

            Console.WriteLine("--------------Deep Copy-----------");

            Person p3 = p1.DeepCopy();

            Console.WriteLine($"p1.age is {p1.Age},p1's fn is {p1.desc.Firstname}");
            Console.WriteLine($"p2.age is {p3.Age},p2's fn is {p3.desc.Firstname}");
            p3.desc.Lastname = "Krishna";
            Console.WriteLine("---------changes on deepcopy----");
            Console.WriteLine($"p1.age is {p1.Age},p1's fn is {p1.desc.Lastname}");
            Console.WriteLine($"p2.age is {p3.Age},p2's fn is {p3.desc.Lastname}");

            Console.ReadLine();

        }
    }
}
