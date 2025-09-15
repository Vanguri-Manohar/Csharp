using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPattern_2
{
    class Dog : IAnimal
    {
        public string Speak()
        {
            return "Bow Bow";
        }
    }

    class Cat : IAnimal
    {
        public string Speak()
        {
            return "Mew Mew";
        }
    }

    class Shark : IAnimal
    {
        public string Speak()
        {
            return "Cant talk";
        }
    }

    class Octopus : IAnimal
    {
        public string Speak()
        {
            return "oup oup";
        }
    }


}
