using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Day3Csharp;

namespace Accesstestproj
{
    class AccessTest_Program : AccessSpecifierEg
    {
        static void Main(string[] args)
        {
            AccessSpecifierEg ag = new AccessSpecifierEg();
            ag.publicmember = 1000;
            AccessTest_Program atg = new AccessTest_Program();
            atg.publicmember = 0;
            atg.protectedmember = 200;
            atg.internalpmember = 300;
        }
    }
}
