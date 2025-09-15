using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPattern
{
    class Program
    {
        static void Main(string[] args)
        {
            // fetch the regular Bike and Car

            IVehicleFactory regularfactory = new RegularVehicleFactory();

            IBike regularbike = regularfactory.CreateBike();
            regularbike.GetDetails();

            ICar regularCar = regularfactory.CreateCar();
            regularCar.GetDetails();

            // fetch the sports bike and car details

            IVehicleFactory sportsfac = new SportsVehicleFactory();

            IBike sportsbike = sportsfac.CreateBike();

            sportsbike.GetDetails();

            ICar sportscar = sportsfac.CreateCar();
            sportscar.GetDetails();

            Console.ReadLine();
        }
    }
}
