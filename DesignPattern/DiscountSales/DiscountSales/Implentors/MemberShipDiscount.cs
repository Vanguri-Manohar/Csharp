using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscountSales
{
    class MemberShipDiscount : IDiscountStrategy
    {
        public decimal ApplyDiscounts(decimal price)
        {
            return price-(0.05m * price);
        }
    }
}
