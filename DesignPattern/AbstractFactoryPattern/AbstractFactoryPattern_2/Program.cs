using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryPattern_2
{
    class Program
    {
        static void Main(string[] args)
        {
            IAnimal animal = null;
            AnimalFactory animalFactory = null;
            string sound = null;

            Console.WriteLine("Enter the type of Animal(Land/sea)");
            string atype = Console.ReadLine();

            animalFactory = AnimalFactory.CreateAnimalFactory(atype);

            Console.WriteLine($"Animal Type choosen "  +animalFactory.GetType().Name);

            // create animal objects

            Console.WriteLine("Enter the actual animal");

            string animalname = Console.ReadLine();

            animal = animalFactory.GetAnimal(animalname);
            Console.WriteLine($"Animal Choosen is {animalname}");

            sound = animal.Speak();

            Console.WriteLine($"The sound of the {animal} coming from the factory {animalname} is" +
                $"{sound}");

            Console.ReadLine();
        }
    }
}
