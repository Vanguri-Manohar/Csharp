using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace Day9Csharp
{

    class StudentFactory
    {
        // pool size for maximum objects
        //    static int MaxPoolSize = 3;

        //    static readonly Queue objPool=new Queue(MaxPoolSize);

        //    public Student GetStudent()
        //    {
        //        Student stdobj;
        //        //check from the Q collection pool.if exists,return the object else create
        //        if (Student.objectcounter >= MaxPoolSize && objPool)
        //        {
        //            stdobj = RetriveFromPool();
        //        }
        //        else
        //        {
        //            stdobj = GetNewStudent();
        //        }
        //        return stdobj;
        //    }
        //}

        //Student GetNewStudent()
        //{
        //    Student s = new Student();

        //}
        //class Student
        //{
        //    public static int objectcounter = 0;
        //    public string FirstName { get; set; }
        //    public string LastName { get; set; } 
        //    public string Class { get; set; }

        //    public int Rollno { get; set; }
        //    public Student()
        //    {
        //        ++objectcounter;
        //    }
        //}


        //class ObjectPooling
        //{
        //}
    } 
}
