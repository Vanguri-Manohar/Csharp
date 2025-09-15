using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DisconnectedADO
{
    class Program
    {
        public static SqlConnection con = null;
        public static SqlDataAdapter da = null;
        public static DataSet ds = null;

        static void Main(string[] args)
        {
            //DisconnectedDataRead();
            // AddRegion_withAdapter();
            Update_Region();
            Console.Read();
        }

        public static void DisconnectedDataRead()
        {
            con = new SqlConnection("Data Source=ICS-LT-D72BJ84\\SQLEXPRESS; database=northwind;" +
                "user id=sa;password=Manohar@2004;");
            con.Open();
            da = new SqlDataAdapter("select * from Region", con);

            ds = new DataSet();

            da.Fill(ds, "NorthwindRegion");
            DataTable dt = ds.Tables["NorthwindRegion"]; // the dt object points to the datatable of the dataset

            //to access the data 
            foreach (DataRow dr in dt.Rows)
            {
                foreach (DataColumn dc in dt.Columns)
                {
                    Console.Write(dr[dc] + " ");
                }
                Console.WriteLine();
            }
            //adding one more datatable to the dataset collection
            Console.WriteLine("*********************************");
            da = new SqlDataAdapter("select * from shippers", con);
            da.Fill(ds, "NorthwindShippers");
            dt = ds.Tables["NorthwindShippers"];

            foreach (DataRow dr1 in dt.Rows)
            {
                foreach (DataColumn dc1 in dt.Columns)
                {
                    Console.Write(dr1[dc1] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("************Procedure Call************");
            da = new SqlDataAdapter("[ten most expensive products]", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            da.Fill(ds, "ExpensiveProducts");
            dt = ds.Tables["ExpensiveProducts"];

            foreach (DataRow drow in dt.Rows)
            {
                foreach (DataColumn dcol in dt.Columns)
                {
                    Console.Write(drow[dcol] + " ");
                }
                Console.WriteLine();
            }
        }


        //let us insert onw record intp table

        public static void AddRegion_withAdapter()
        {
            try
            {
                con = new SqlConnection("Data Source=ICS-LT-D72BJ84\\SQLEXPRESS; database=northwind;" +
                "user id=sa;password=Manohar@2004;");
                con.Open();
                da = new SqlDataAdapter("select * from Region", con);

                 ds = new DataSet();

                da.Fill(ds, "NRegion");
                DataTable dt = ds.Tables["NRegion"]; // the dt object points to the datatable of the dataset

                //to access the data 
                foreach (DataRow dr in dt.Rows)
                {
                    foreach (DataColumn dc in dt.Columns)
                    {
                        Console.Write(dr[dc] + " ");
                    }
                    Console.WriteLine();
                }

                //letus add one row
                DataRow row = ds.Tables["NRegion"].NewRow();

                row["regionid"] = 200;
                row["regiondescription"]="Cyclonic Region";

                //now add this row woth data to rows collection of data table

                ds.Tables["NRegion"].Rows.Add(row);

                SqlCommandBuilder scb = new SqlCommandBuilder(da);

                da.InsertCommand = scb.GetInsertCommand();//gives the function handler where the changes are made

                da.Update(ds, "NRegion");//updates the row in the datatable in dataset

                Console.WriteLine("-----post insertion-----");

                da.Fill(ds);//this refresehes the dataset after changes made to the database
                dt = ds.Tables["Nregion"];

                foreach (DataRow dr in dt.Rows)
                {
                    foreach (DataColumn dc in dt.Columns)
                    {
                        Console.Write(dr[dc] + " ");
                    }
                    Console.WriteLine();
                }


            }

            catch (SqlException se)
            {
                Console.WriteLine(se.Message);
            }
        }

        //update a values of region table

        public static void Update_Region()
        {
            try
            {
                con = new SqlConnection("Data Source=ICS-LT-D72BJ84\\SQLEXPRESS; database=northwind;" +
                "user id=sa;password=Manohar@2004;");
                con.Open();
                string query = "select * from Region";
                da = new SqlDataAdapter(query, con);

                ds = new DataSet();
                da.Fill(ds);

                //update a row

                DataTable dt = ds.Tables[0];
                dt.Rows[5]["regiondescription"] = "Cyclone Free Region";
                SqlCommandBuilder scb = new SqlCommandBuilder(da);

                da.UpdateCommand = scb.GetUpdateCommand();
                da.Update(ds);

                Console.WriteLine("-------post updation---");

                da.Fill(ds);

                foreach (DataRow dr in dt.Rows)
                {
                    foreach (DataColumn dc in dt.Columns)
                    {
                        Console.Write(dr[dc] + " ");
                    }
                    Console.WriteLine();
                }


            }
            catch(SqlException e)
            {
                Console.WriteLine(e.Message);
            }
        }

    }
}
