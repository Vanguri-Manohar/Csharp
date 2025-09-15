using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace Practice1
{
    [Serializable]
    class Customer
    {
        public int CID;
        public string CustName;

        [NonSerialized]
        public float CustRating;
    }
    class FileEg1
    {
        public static void Main()
        {
            Customer customer = new Customer() { CID = 101, CustName = "Manohar", CustRating = 4.5f };

            //IFormatter or Binary Formatter
            IFormatter formatter = new BinaryFormatter();

            Stream stream = new FileStream("C:\\Users\\saisatyam\\Desktop\\Csharp\\Practice\\Practice1\\FirstFile.txt",
                FileMode.Create, FileAccess.Write);

            formatter.Serialize(stream, customer);
            stream.Close();

            Console.WriteLine("-----Reading from file------");

            stream = new FileStream("C:\\Users\\saisatyam\\Desktop\\Csharp\\Practice\\Practice1\\FirstFile.txt",
                FileMode.Open, FileAccess.Read);

            Customer dcust = (Customer)formatter.Deserialize(stream);
            Console.WriteLine(dcust.CID + " " + dcust.CustName + " " + dcust.CustRating);
            Console.Read();

        }
    }
}
