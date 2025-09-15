using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FurnitureAbstractFactory
{
    public class VintageSofa : ISofa
    {
        public void LayOn()
        {
            Console.WriteLine("This is vintage Sofa");
        }
    }
}
