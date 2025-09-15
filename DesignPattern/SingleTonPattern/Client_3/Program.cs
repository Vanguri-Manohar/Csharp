using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SingleTonPattern;

namespace Client_3
{
    class Program
    {
        static void Main(string[] args)
        {
            SingleTonClass client3 = SingleTonClass.GetInstance();

            client3.Show("This is Client3");

            Console.ReadLine();
        }
    }
}
