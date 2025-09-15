using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Day12Csharp
{
    class ExpressionTrees
    {
        static void Main()
        {
            Func<string, string, string> strjoin = (s1, s2) => string.Concat(s1, s2);
            Expression<Func<string, string, string>> strjoinexpr = (s1, s2) => string.Concat(s1, s2);

            var result=strjoinexpr.Compile()("Mano", "Har");

            Console.WriteLine(result);

            // create an expression tree that takes 2 int and gives the sum

            Expression<Func<int, int, int>> Result = (int n1, int n2) => (n1 + n2);
            var sum = Result.Compile()(10, 20);
            Console.WriteLine(sum);

            // creating expression tress using API
            //1.create parameter

            ParameterExpression num1 = Expression.Parameter(typeof(int),"num1");
            ParameterExpression num2 = Expression.Parameter(typeof(int), "num2");

            // create expression parameters

            ParameterExpression[] parameters = new ParameterExpression[] { num1, num2 };

            // create expression body

            BinaryExpression exprbody = Expression.Add(num1, num2);

            // create the expression

            Expression<Func<int, int, int>> expr = Expression.Lambda<Func<int, int, int>>(exprbody, parameters);

            // compile the expression

            Func<int, int, int> compiledexpr = expr.Compile();

            // Execute the expression

            int res = compiledexpr(10, 40);
            Console.WriteLine(res);
           
            Console.ReadLine();
        }
    }
}
