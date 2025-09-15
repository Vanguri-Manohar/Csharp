using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{
    public delegate void AddDelegate(int a, int b);

    internal class Operation
    {
        public event AddDelegate AddEvenet;

        public void GetData(int x,int y)
        {
            if(x>0 && y > 0)
            {
                //raise the event
                AddEvenet(x, y);
            }
            else
            {
                Console.WriteLine("Value of A and B should be greater than 0");
            }
        }
    }

    class Caluclation
    {
        // handling the event
        internal void Add(int value1,int value2)
        {
            Console.WriteLine($"ADD : {value1+value2}");
        }
    }
    class EventDemo2
    {
        static void Main()
        {
            Operation operation = new Operation();
            Caluclation caluclation = new Caluclation();

            //operation.AddEvenet += new AddDelegate(caluclation.Add); or
            operation.AddEvenet += caluclation.Add;

            operation.GetData(7, 8);

            Console.ReadLine(); 
        }
    }
}
