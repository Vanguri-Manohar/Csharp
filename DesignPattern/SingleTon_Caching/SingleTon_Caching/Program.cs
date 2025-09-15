using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingleTon_Caching
{
    class Program
    {
        static void Main(string[] args)
        {
            SingleTonCache cache = SingleTonCache.GetInstance();

            //1. add some data to the cache
            Console.WriteLine("Adding Keys and Values to the cache----");
            Console.WriteLine($"Adding EID as Key to the cache : {cache.Add("EID1", 101)}");
            Console.WriteLine($"Adding EName as another key to the cache : {cache.Add("EName1", "Sowmya")}");

            Console.WriteLine($"Adding EID as Key to the cache : {cache.Add("EID2", 102)}");
            Console.WriteLine($"Adding EName as another key to the cache : {cache.Add("EName2", "Sravya")}");

            Console.WriteLine($"Adding EID as Key to the cache : {cache.Add("EID3", 103)}");
            Console.WriteLine($"Adding EName as another key to the cache : {cache.Add("EName3", "Sai Satya")}");

            ////2. Retrive data from the cache
            //Console.WriteLine("Fetching Data from the collection");
            //Console.WriteLine($"Getting Employee ID from cache : {cache.Get("EID")}");
            //Console.WriteLine($"Getting Employee Name from cache : {cache.Get("EName")}");


            Console.WriteLine("Fetching Data from the collection");

            var allData = cache.GetAll();
            foreach (var x in allData)
            {
                Console.WriteLine($"Key= {x.Key},  Value= {x.Value}");
            }


            //3.calling add or update
             Console.WriteLine($"Adding the existing key to check AddorUpdate() : {cache.AddOrUpdate("EID1",105)}");
            Console.WriteLine($"Adding the existing key to check AddorUpdate() : {cache.AddOrUpdate("EName1", "Sree")}");
            Console.WriteLine("-------------------");

            var allData1 = cache.GetAll();
            foreach (var x in allData1)
            {
                Console.WriteLine($"Key: {x.Key}, Value: {x.Value}");
            }

            //4. removing a key
            // Console.WriteLine("Removing Key from cache");

            // Console.WriteLine($"Removing ID 101 : {cache.Remove("EID")}");
            //   Console.WriteLine($"Getting Employee ID from cache : {cache.Get("EID")}");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine(cache.Remove("EName1"));
            Console.WriteLine("----------------------");
            var allData2 = cache.GetAll();
            foreach (var x in allData2)
            {
                Console.WriteLine($"Key: {x.Key}, Value: {x.Value}");
            }
            //Console.WriteLine("Fetching Data from the collection");
            //Console.WriteLine($"Getting Employee ID from cache : {cache.Get("EID")}");
            //Console.WriteLine($"Getting Employee Name from cache : {cache.Get("EName")}");
            Console.Read();
        }
    }
}
