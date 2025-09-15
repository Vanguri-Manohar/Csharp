using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscountSales
{
    interface IDiscountStrategy
    {
        decimal ApplyDiscounts(decimal price);
    }
}
