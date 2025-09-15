using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day5Csharp
{
    class Phone
    {
        public string brand { get; set; } // name hiding

        public void PhoneFeatures()
        {
            Console.WriteLine("This is base class and features of phone" + " "+ brand);
        }
    }

    class Oneplus : Phone
    {
        public new void PhoneFeatures()
        {
            Console.WriteLine("This features ofone plus phone" + " " + brand);

        }

        public void ShowphoneType()
        {
            Console.WriteLine("Brand in base type phone {0}",base.brand);
            Console.WriteLine("Brand in derived type phone {0}", brand);

        }
    }
    class NameHiding
    {
        static void Main(string[] args)
        {
            Phone phone = new Phone();
           Oneplus op = new Oneplus();
            phone.brand = "Phone";
            phone.PhoneFeatures();

            //phone = new Oneplus();

            op.brand = "oneplus";
            op.PhoneFeatures();

            op.ShowphoneType();
            

            Console.ReadLine();

        }
    }
}
