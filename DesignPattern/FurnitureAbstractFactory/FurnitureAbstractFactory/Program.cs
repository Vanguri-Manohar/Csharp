using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FurnitureAbstractFactory
{
    class Program
    {
        static void Main(string[] args)
        {
            IFurnitureFactory modernFur = new ModernFurnitureFactory();
            IChair modernchair = modernFur.CreateChair();
            modernchair.SitOn();

            ISofa modernsofa = modernFur.CreateSofa();
            modernsofa.LayOn();


            IFurnitureFactory vintageFur = new VintageFurnitureFactory();

            IChair vintagechair = vintageFur.CreateChair();
            vintagechair.SitOn();

            ISofa vintagesofa = vintageFur.CreateSofa();
            vintagesofa.LayOn();

            Console.ReadLine();

        }
    }
}
