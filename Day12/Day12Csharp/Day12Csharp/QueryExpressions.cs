using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day12Csharp
{
    class QueryExpressions
    {
        static void Main()
        {
            int[] intval = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //Query Expressions
            IEnumerable<int> oddvalues = from v in intval where (v % 2) != 0 select v;
            //iterate the result collection
            foreach(int x in oddvalues)
                {
                Console.WriteLine(x);
                }
            Console.WriteLine("------Query Expressions with Objects------");
            IEnumerable<Student> stdname = from student in Student.GetStudents()
                                          where student.Name.EndsWith("r")
                                          select student;
            foreach (var s in stdname)
            {
                Console.WriteLine($"{s.id} {s.Name}  {s.Email}");
            }

            IEnumerable<string> stdname1 = from student in Student.GetStudents()
                                           where student.id==101
                                           select student.Name;
            foreach (var s in stdname1)
            {
                Console.WriteLine($"{s}");
            }
            Console.ReadKey();


            Console.ReadKey();

        }
    }

    public class Student
    {
        public int id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public static List<Student> GetStudents()
        {
            List<Student> stdlist = new List<Student>()
            {
                new Student{id=101,Name="Manohar",Email="Vanguri@gmail.com"},
                new Student{id=102,Name="Mara",Email="Mara@gmail.com"},
                new Student{id=103,Name="Moana",Email="Moana@gmail.com"},
                new Student { id = 104, Name = "Moana1", Email = "Moana1@gmail.com" },

             };

            //Student s1 = new Student { id = 101, Name = "Manohar", Email = "vanguri@gmail.com" };
            //stdlist.Add(s1);
            return stdlist;
        }
    }
}
