using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day12Csharp
{
    class LambdaExpressions
    {
        static void Main()
        {
            List<int> numbers = new List<int>() { 36, 71, 12, 15, 29, 18, 27, 17, 9, 34 };
            //List<int> squares = new List<int>();

            // using lambda find out out the squares of each element
            var square = numbers.Select(n => n * n);

            foreach(var v in square)
            {
                Console.WriteLine("{0} ",v);
            }

            //find all the numbers divisible by 3

            var div3 = numbers.Where(n => n % 3 == 0);

            foreach (var v in div3)
            {
                Console.Write("{0} ", v);
            }

            // lambda with objects 
            Student s = Student.GetStudents().Find(st => st.id == 104);
            Console.WriteLine(s.Name);

            //sort by name
            var s1 = Student.GetStudents().OrderBy(x=>x.Name);

            foreach(var item in s1)
            {
                Console.WriteLine(item.id +" "+item.Name);
            }
            Console.WriteLine("---------------------------using query-----------------");

            IEnumerable<Student> stdname1 = from student in Student.GetStudents()
                                           orderby student.Name
                                           select student;

            foreach(var x in stdname1)
            {
                Console.WriteLine(x.id+" "+x.Name);
            }

            Console.ReadLine();
        }
    }
}
