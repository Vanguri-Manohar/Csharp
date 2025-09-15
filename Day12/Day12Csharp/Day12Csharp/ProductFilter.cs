using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Day12Csharp
{
    class Products
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
    class ProductFilter
    {
        public Expression<Func<Products,bool>> FilterCriteria { get; set; }

        static void Main()
        {
            var filter = new ProductFilter
            {
                FilterCriteria = p => p.Price < 100
            };

            var pr = new List<Products>
            {
                new Products{Name="Pens",Price=10},
                new Products{Name="Pencil",Price=100 },
                new Products{Name="books",Price=50 },
                new Products{Name="oil",Price=300 },

            };

            var lessPriceProducts = pr.AsQueryable().Where(filter.FilterCriteria).ToList();

            foreach(var item in lessPriceProducts)
            {
                Console.WriteLine($"The less priced prods{item.Name} and its price is {item.Price}");
            }

            Console.ReadLine();
        }

        static void Expr1()
        {
            Expression<Func<int, bool>> Check = num => num < 10;

            Func<int, bool> expdel = Check.Compile();

            Console.WriteLine(expdel(15));

        }

       
    }
}
