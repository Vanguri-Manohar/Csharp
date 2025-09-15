using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day3Csharp
{

    public class AccessSpecifierEg
    {
        private int Privatemember;
        public int publicmember;
        protected int protectedmember;
        internal int internalmember;
        internal protected int internalpmember;

        void Allaccessfun()
        {
            Privatemember = 1;
            publicmember = 2;
            protectedmember = 3;
            internalmember = 4;
            internalpmember = 5;
        }

        //static void Main(string[] args)
        //{

        //}

    }
    public class Program:AccessSpecifierEg
    {
        
        public void Checkaccess()
        {
            AccessSpecifierEg aeg = new AccessSpecifierEg();
            Program pg = new Program();
            aeg.publicmember = 10;
            aeg.internalmember = 20;
            aeg.internalpmember = 30;
            Console.WriteLine("---------------------------");
            pg.protectedmember = 50;
            pg.publicmember = 100;
            pg.internalpmember = 150;
            pg.internalmember = 200;
        }
    }
}
