using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{
    class ToDoList
    {
        public string task { get; set; }
        public string Priority { get; set; }

        ArrayList a1 = new ArrayList();

        internal void AddTask(string userTask,string UserPriority)
        {
            //a1.Add(new ToDoList { task = userTask, Priority = UserPriority });

            ToDoList tdm = new ToDoList();
            tdm.AddTask(userTask,UserPriority);
            
        }

        internal ArrayList DisplayTodo()
        {
            return a1;
        }

        internal void  RemoveTask(string userTask)
        {
            foreach(ToDoList item in a1)
            {
                if (item.task == userTask)
                {
                    a1.Remove(userTask);
                }
            }
        }



    }

    class Test
    {
        static void Main()
        {
            
        }
    }
}

