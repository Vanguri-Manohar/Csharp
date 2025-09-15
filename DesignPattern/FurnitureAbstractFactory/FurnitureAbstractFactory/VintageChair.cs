using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FurnitureAbstractFactory
{
    public class VintageChair : IChair
    {
        public void SitOn()
        {
            Console.WriteLine("This is Vintage Chair");
        }
    }
}
