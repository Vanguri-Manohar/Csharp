using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Day10Csharp
{
    class Program
    {
        static void WriteBinary()
        {
            using(BinaryWriter writer=new BinaryWriter(File.Open(@"C:\Users\saisatyam\Desktop\Csharp\Mybinfile.bin", FileMode.Create)))
            {
                writer.Write("0x8234hm");
                writer.Write("This is creating a file");
                writer.Write(true);
            }
        }

        static void ReadBinary()
        {
            using (BinaryReader reader = new BinaryReader(File.Open(@"C:\Users\saisatyam\Desktop\Csharp\Mybinfile.bin", FileMode.Open)))
            {
                Console.WriteLine("String1 :"+ " " + reader.ReadString());
                Console.WriteLine("String2 :" + " " + reader.ReadString());
                Console.WriteLine("Bool data :" + " " + reader.ReadBoolean());
            }
        }

        public static void WriteStream()
        {
            FileStream fs = new FileStream("OurStreamFile.txt",FileMode.Append,FileAccess.Write);

            StreamWriter sw = new StreamWriter(fs);

            // prompt the user for input

            Console.WriteLine("Enter the string :");
            string str = Console.ReadLine();

            // Write the data to the underlying stream
            sw.Write(str);

            // clear the buffer

            sw.Flush();
            //close the writer
            sw.Close();


        }

        public static void ReadStream()
        {
            FileStream fs = new FileStream("OurStreamFile.txt", FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);

            // positioning the file pointer at a place of choice in a file

            sr.BaseStream.Seek(5, SeekOrigin.Begin);

            // read till the end of file is encountered

            string str = sr.ReadLine();
            while(str != null)
            {
                Console.WriteLine("{0}",str);
                str = sr.ReadLine();
            }

            // close the reader and the string

            sr.Close();
            fs.Close();


        }
        static void Main(string[] args)
        {
            //WriteBinary();
            //ReadBinary();

            WriteStream();
            ReadStream();

            Console.Read();
        }
    }
}
