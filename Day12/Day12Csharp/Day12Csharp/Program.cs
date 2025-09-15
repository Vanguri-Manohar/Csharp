using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day12Csharp
{
    public class Car
    {
        static string Make = "Ford";
        public  void ShowCar()
        {
            Console.WriteLine("car-benz");
        }

        // nested or inner class

        public class Engine
        {
            
            public void ShowEngine()
            {
                Car c = new Car();
                Console.WriteLine("Disel Engine"+ Car.Make);
                c.ShowCar();
            }
        }
    }

    //Ex2

    class Computer
    {
        public void Display()
        {
            Console.WriteLine("Computer class Method");
        }

        class CPU
        {
            public void ShowCpu()
            {
                Console.WriteLine("It is cpu");
            }
        }
    }
    class Laptop : Computer
    {

    }
    class Program
    {
        static void Main(string[] args)
        {
            Car Suvcar = new Car();
            Suvcar.ShowCar();

            Car.Engine Dengine = new Car.Engine();
            Dengine.ShowEngine();

            Laptop l = new Laptop();
            
            Console.ReadLine();
        }
    }
}
