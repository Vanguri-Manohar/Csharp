using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingleTonPattern_2
{
    class Program
    {
        static void Main(string[] args)
        {
            UserSession.usobj.Initialize("Manohar",new[] { "ASE","User"});

            //accessing the session information

            Console.WriteLine(UserSession.usobj.UserName);

            UserSession.usobj.Clear();

            Console.ReadLine();
        }
    }
}
