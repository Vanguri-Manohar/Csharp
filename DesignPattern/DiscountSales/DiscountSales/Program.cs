using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscountSales
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the Price");
            int Price = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the type of Discount");
            string DisType = Console.ReadLine();

            IDiscountStrategy DisDetails=null;

            if (DisType == "SeasonalDiscounts")
            {
                DisDetails = new SeasonalDiscounts();
            }
            else if (DisType == "ClearanceDiscounts")
            {
                DisDetails = new ClearanceDiscount();
            }
            else if (DisType == "MembershipDiscounts")
            {
                DisDetails = new MemberShipDiscount();
            }

            if (DisDetails != null)
            {
                Console.WriteLine($"The Price After Discount is {DisDetails.ApplyDiscounts(Price)}");
            }

            else
            {
                Console.WriteLine("Invalid code");
            }


            Console.ReadLine();



        }
    }
}
