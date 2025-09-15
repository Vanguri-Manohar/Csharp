using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{

    class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentCourse { get; set; }

        public int StudentMark { get; set; }

        List<Student> studentsList = new List<Student>();

        // adding 1 student at a time
        internal void AddStudent(Student student)
        {
            studentsList.Add(student);
        }

        // display the student

        internal List<Student> DisplayStudent()
        {
            return studentsList;
        }
        internal List<Student> GetStudentsByCourse(string course)
        {
            List<Student> students = new List<Student>();

            foreach(var student in studentsList)
            {
                if (student.StudentCourse == course)
                {
                    students.Add(student);
                }
            }
            return students;
        }

    }
    class Program
    {
        static void Main(string[] args)
        {
           // List<string> bookList = new List<string>();

            Student student = new Student();

            student.AddStudent(new Student { StudentId = 1, StudentName = "Hari", StudentCourse = "It", StudentMark = 58 });
            student.AddStudent(new Student { StudentId = 1, StudentName = "Hari", StudentCourse = "It", StudentMark = 58 });
            student.AddStudent(new Student { StudentId = 1, StudentName = "Hari", StudentCourse = "cse", StudentMark = 58 });

            List<Student> studentdata = student.DisplayStudent();

            foreach(var x in studentdata)
            {
                Console.WriteLine($"ID: {x.StudentId}, Name: {x.StudentName}, Course: {x.StudentCourse}, Marks: {x.StudentMark}");

            }
            Console.WriteLine("_____________________________________________________________________________");
            List<Student> itsstudents = student.GetStudentsByCourse("cse");


            foreach (var s in itsstudents)
            {
                Console.WriteLine($"ID: {s.StudentId}, Name: {s.StudentName}, Course: {s.StudentCourse}, Marks: {s.StudentMark}");
            }

            Console.ReadLine();


        }
    }
}
