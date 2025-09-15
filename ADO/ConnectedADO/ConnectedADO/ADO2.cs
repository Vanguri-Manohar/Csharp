using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;


namespace ConnectedADO
{
    // client layer
    class ADO2
    {
        static void Main()
        {
            Region region = new Region();
            SqlDataReader ret_dr = region.SelectRegion();
            while (ret_dr.Read())
            {
                Console.WriteLine($"Region ID:{ret_dr["regionid"]}" +
                    $"and the Region Descriptiom is : {ret_dr["regiondescription"]}");
            }

            int res = region.InsertRegion();
            if (res > 0)
                Console.WriteLine("Added a record..");
            else
                Console.WriteLine("Failed to Add");

            Console.WriteLine("------------");

            Console.WriteLine($"The total regions are {region.GetRegionCount()}");
            Console.WriteLine("--procedures without parameters------");
            ret_dr = region.MostExpensiveProducts();

            while (ret_dr.Read())
            {
                Console.WriteLine($"Product Name:{ret_dr["TenMostExpensiveProducts"]}" +
                    $"and the price is : {ret_dr["unitprice"]}");
            }

            region.CallProcWithParameters();

            Console.WriteLine("-------------------------------------------");

            //region.Procedure();
            Console.Read();
        }
    }
    //business layer
    class Region
    {
        public int RegionID { get; set; }

        public string RegionDescription { get; set; }

        DataAccess da = new DataAccess();
        internal SqlDataReader SelectRegion()
        {
            SqlDataReader dr = da.SelectRegionData();
            return dr;
        }
        public int InsertRegion()
        {
            Console.WriteLine("Enter Region ID :");
            RegionID = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Region Description :");
            RegionDescription = Console.ReadLine();
            return da.InsertRegion(RegionID, RegionDescription);
        }
        public int GetRegionCount()
        {
            return da.GetRegionCount();
        }

        public SqlDataReader MostExpensiveProducts()
        {
            return da.MostExpensiveProducts();
        }

        public void CallProcWithParameters()
        {
             da.Procedure_with_parameter();
        }

        //public void Procedure()
        //{
        //    da.Procedure();
        //}
    }

    // data layer
    class DataAccess
    {
        static SqlConnection con = null;
        static SqlCommand cmd = null;
        static SqlDataReader dr;
        static int result;


        public SqlConnection getConnection()
        {
            string connect = "Data Source=ICS-LT-D72BJ84\\SQLEXPRESS; Initial Catalog = Northwind; " + "user id=sa;password=Manohar@2004; ";
            con = new SqlConnection(connect);
            con.Open();
            return con;
        }


        public SqlDataReader SelectRegionData()
        {
            try
            {
                con = getConnection();
                cmd = new SqlCommand("select * from Region", con);
                dr = cmd.ExecuteReader();
                

            }
            catch(SqlException se)
            {
                Console.WriteLine(se.Message);
            }

           

            return dr;
        }

        public int InsertRegion(int rid, string desc)
        {
            try
            {
                con = getConnection();
                cmd = new SqlCommand("insert into region values(@rid,@desc)");
                cmd.Connection = con;
                cmd.Parameters.AddWithValue("@rid", rid);
                cmd.Parameters.AddWithValue("@desc", desc);
                result = cmd.ExecuteNonQuery();
                // return result;
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.Message);
            }
            return result;
        }
        //executing scalar functions(ie returns only just one value)
        public int GetRegionCount()

        {
            con = getConnection();
            cmd = new SqlCommand("select count(regionid) from region", con);
            return Convert.ToInt32(cmd.ExecuteScalar());

        }

        //calling procedure without parameters

        public SqlDataReader MostExpensiveProducts()
        {
            con = getConnection();
            cmd = new SqlCommand("Ten Most Expensive Products", con);
            cmd.CommandType = CommandType.StoredProcedure;

            dr = cmd.ExecuteReader();
            return dr;
        }

        //procedures with parameters

        public void Procedure_with_parameter()
        {
            con = getConnection();
            Console.WriteLine("Enter Customer Id");
            string custid = Console.ReadLine();
            cmd = new SqlCommand("custordersorders", con);
            cmd.CommandType = CommandType.StoredProcedure;

            //option1

            //cmd.Parameters.AddWithValue("@customerid", custid);

            //option2 with sqlparameter class

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@customerid";
            param1.Value = custid;
            param1.DbType = DbType.String;
            param1.Direction = ParameterDirection.Input;
            cmd.Parameters.Add(param1);
            dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Console.WriteLine(dr["orderid"]+ " "+ dr["orderdate"]);

            }
        }

        //public void Procedure() //use infinite db
        //{
        //    con = getConnection();
        //    Console.WriteLine("Enter Dep Id");
        //    int deptid = int.Parse(Console.ReadLine());
        //    cmd = new SqlCommand("sp_getavgsal_empcount", con);
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    SqlParameter param1 = new SqlParameter();
        //    SqlParameter param2 = new SqlParameter();
        //    SqlParameter param3 = new SqlParameter();
        //    param1.ParameterName = "@did";
        //    param1.Value = deptid;
        //    param1.DbType = DbType.Int32;
        //    param1.Direction = ParameterDirection.Input;

        //    param2.ParameterName = "@avgsal";
        //    param2.DbType = DbType.Single;
        //    param2.Direction = ParameterDirection.Output;

        //    param3.ParameterName = "@Count";
        //    param3.DbType = DbType.Int32;
        //    param3.Direction = ParameterDirection.ReturnValue;

        //    cmd.Parameters.Add(param1);
        //    cmd.Parameters.Add(param2);
        //    cmd.Parameters.Add(param3);

        //    cmd.ExecuteNonQuery();
        //    Console.WriteLine(param2.Value);
        //    Console.WriteLine(param3.Value);
            
        //}
    }

  

   
}
