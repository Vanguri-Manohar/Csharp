using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingleTonPattern
{
    class Program
    {
        static void Main(string[] args)
        {
            SingleTonClass trainer = SingleTonClass.GetInstance();
            trainer.Show("Working with single obj instance of the trainer");

            // let us create another instance

            SingleTonClass trainee = SingleTonClass.GetInstance();

            trainee.Show("Working with trainee");

            SingleTonClass manager = SingleTonClass.GetInstance();

            manager.Show("Invoking manager for third value");

            Console.ReadLine();
        }
    }
}
