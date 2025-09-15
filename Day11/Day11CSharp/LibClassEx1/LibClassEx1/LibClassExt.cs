using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryClass;

namespace LibClassEx1
{
    public static class LibClassExt
    {
        public static int Add2Nos(this LibClass lcobj, int a,int b)
        {
            return a + b;
        }
        public static string message(this LibClass lcobj)
        {
            return "Hello this is from Extension";
        }
    }
}
