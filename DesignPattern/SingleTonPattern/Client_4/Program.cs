using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SingleTonPattern;
namespace Client_4
{
    class Program
    {
        static void Main(string[] args)
        {
            SingleTonClass client4 = SingleTonClass.GetInstance();
            client4.Show("This is Client4");
            Console.ReadLine();
        }
    }
}
