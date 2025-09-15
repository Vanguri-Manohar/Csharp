using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4Csharp
{
    interface ICustomer
    {
        // method declarations

        void Print();
        int Add(int a, int b);
    }
     interface Isupplier
    {
        void Prints();
    }
    class Customer : ICustomer,Isupplier
    {
        public void Print()
        {
            Console.WriteLine("Hello from Print method of Icustomer");
        }

        public int Add(int x,int y)
        {
            return x + y;
        }

        public void Prints()
        {
            Console.WriteLine("hii");
        }
    }

    class InterfaceTestor
    {
        static void Main()
        {
            Customer customer = new Customer();
            customer.Print();
            

            //ICustomer icust = new Customer();

            //icust.Print();


            Console.Read();
        }
    }
}
