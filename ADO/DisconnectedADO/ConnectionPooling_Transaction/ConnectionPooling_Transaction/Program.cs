using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Data;
using System.Transactions;

namespace ConnectionPooling_Transaction
{
    class Program
    {
        public static string connectstr = "Data Source=ICS-LT-D72BJ84\\SQLEXPRESS; Initial Catalog = Northwind; " + "user id=sa;password=Manohar@2004;pooling=true ";

        static void Main(string[] args)
        {
            Transaction_Northwind(connectstr);

            //var stopwatch = new Stopwatch();
            //stopwatch.Start();
            //for(int i = 0; i < 1000; i++)
            //{
            //    SqlConnection con = new SqlConnection(connectstr);
            //    con.Open();
            //    con.Close();
            //}
            //stopwatch.Stop();
            //Console.WriteLine($"The Time Taken :{stopwatch.ElapsedMilliseconds} ms");

            Console.ReadLine();

        }

        //Transaction example
        public static void Transaction_Northwind(string str)
        {
            using(SqlConnection con=new SqlConnection(str))
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand(); // an sql comand object is created and returned

                // for transaction
                SqlTransaction tran;
                tran = con.BeginTransaction(); //associating a transaction object to the connection
                cmd.Transaction = tran;
                try
                {
                    cmd.CommandText = "insert into region values(150,'Infinite Region')";
                    cmd.ExecuteNonQuery();
                    cmd.CommandText = "update region set regiondescription='Mansson Region'" +
                        "where regionid=200";
                    cmd.ExecuteNonQuery();
                    tran.Commit();
                    Console.WriteLine("Transaction completed....");
                }
                catch(SqlException se)
                {
                  //  Console.WriteLine(se.Message);
                    Console.WriteLine("OOPS !! SOMETHING WENT WRONG");
                    try
                    {
                        tran.Rollback();
                    }
                    catch(Exception e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
            }
        }
    }
}
