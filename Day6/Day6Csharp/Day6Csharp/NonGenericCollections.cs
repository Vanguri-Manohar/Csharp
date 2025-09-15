using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{
    class NonGenericCollections
    {
        static void ArrayListDemo()
        {
            ArrayList a1 = new ArrayList();
            a1.Add(10);
            a1.Add("Hi");
            a1.Add(78.90);
            a1.Add(true);

            Console.WriteLine($" Capacity :{a1.Capacity}");
            Console.WriteLine($" Count :{a1.Count}");

            foreach (var item in a1)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine($"index of :{a1.IndexOf(2)}");

            a1.RemoveAt(1);

            a1.Add("Sai");
            a1.Add(90);

            foreach (var item in a1)
            {
                Console.WriteLine(item);
            }

        }

        static void HashTable()
        {
            Hashtable ht = new Hashtable();
            ht.Add("Satya", "A");
            ht.Add("John", "B");
            ht.Add("nithin", "C");
            ht.Add("Shiva", "C");   // in hashtable key cannot be null
           // ht.Add(null, "o");

            foreach (DictionaryEntry item in ht)
            {
                Console.WriteLine(item.Key + "  " + item.Value);
            }

            //display students with same grade

            foreach (DictionaryEntry item in ht)
            {
                if (item.Value.Equals("A"))
                {
                    Console.WriteLine(item.Key);

                }
            }
        }

        static void SortedList()
        {
            SortedList st = new SortedList();
            st.Add("Satya", "A");
            st.Add("John", "D");
            st.Add("nithin", "C");
            st.Add("Shiva", "C");   // in sorted list key cannot be null

            foreach (DictionaryEntry de in st)
            {
                Console.WriteLine(de.Key + "  " + de.Value);
            }


        }
        public static void Main()
        {
            // ArrayListDemo();

            //HashTable();

            SortedList();
            Console.ReadLine();
        }

    }
}
