using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Day10Csharp
{
    // File info and directory info classes

   
    class FilesEg2
    {
        static void Main()
        {
            DirectoryInfo dinfo = new DirectoryInfo(@"C:\Users\saisatyam\Desktop\Csharp\TestDir");
            if (dinfo.Exists)
            {
                Console.WriteLine("Directory by the name already exists");
            }
            else
            {
                dinfo.Create();
                Console.WriteLine("New Directory Created..");
            }

            Console.WriteLine("Iterating to sub directiores");

            DirectoryInfo di = new DirectoryInfo(@"C:\Users\saisatyam\Desktop\Csharp\Chsarp_FullCourse");

            if (di.Exists)
            {
                DirectoryInfo[] subdirs = di.GetDirectories();
                foreach(object obj in subdirs)
                {
                    
                        Console.WriteLine(obj.ToString());
      
                }
            }
            else
            {
                Console.WriteLine("The given directory does not exist");
            }


            Console.WriteLine("-----files fro dir");

            FileInfo[] finfo = di.GetFiles();

            foreach(FileInfo f in finfo)
            {
                Console.WriteLine("File Name{0} size:{1}",f.Name,f.Length);
            }

            Console.ReadLine();
        }

    }
}
