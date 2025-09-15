using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace ConnectedADO
{
    class Program
    {
        public static SqlConnection con;
        public static SqlCommand cmd;
        public static SqlDataReader dr;
        static void Main(string[] args)
        {
            InsertData();
            //SelectData();

            //DeleteData();
            //UpdateData();
            Console.Read();
        }
        //common function to get the connection
        static SqlConnection getConnection()
        {
            con = new SqlConnection("Data Source=ICS-LT-D72BJ84\\SQLEXPRESS;Initial Catalog=InfiniteDB;" +
                "user id=sa;password=Manohar@2004; ");
            con.Open();
            return con;
        }
        static void SelectData()
        {
            try
            {
                con = getConnection();
                Console.WriteLine("Enter the Department");
                int deptid = int.Parse(Console.ReadLine());

                cmd = new SqlCommand("select * from employee where departmentid=@did" , con);
                // cmd.Connection = con;
                cmd.Parameters.AddWithValue("@did", deptid);
                dr = cmd.ExecuteReader();
                bool status = dr.HasRows;
                if (status)
                {
                    Console.WriteLine("Starting to display records");
                    while (dr.Read())
                    {
                        Console.WriteLine(dr[0] + " " + dr[1]
                          + " " + dr[2] + " " + dr[3] + " " + dr[4] + " " + dr[5]);


                    }
                }
                else
                {
                    Console.WriteLine("No rows");
                }
            }
            catch(SqlException e)
            {
                Console.WriteLine(e.Message);
            }
        }
        static void InsertData()
        {
            try
            {
                con = getConnection();
                //hard coded values during insertion will lead violation

                // cmd = new SqlCommand("Insert into employee values(500,'Nandini','Female',6400,2,'5400')");
                Console.WriteLine("Please Enter Employee Details viz Empid,Name,Gender,Salary,Depid,Phone");
                int eid = Convert.ToInt32(Console.ReadLine());
                string ename = Console.ReadLine();
                string egender = Console.ReadLine();
                float esalary = Convert.ToSingle(Console.ReadLine());
                int edept = Convert.ToInt32(Console.ReadLine());
                string epone = Console.ReadLine();
                cmd = new SqlCommand("insert into employee values (@ecode,@empname,@egen,@esal,@edid,@eph)");
                cmd.Connection = con;
                cmd.Parameters.AddWithValue("@ecode", eid);
                cmd.Parameters.AddWithValue("@empname", ename);
                cmd.Parameters.AddWithValue("@egen", egender);
                cmd.Parameters.AddWithValue("@esal", esalary);
                cmd.Parameters.AddWithValue("@edid", edept);
                cmd.Parameters.AddWithValue("@eph", epone);
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    Console.WriteLine("Record Inserted successfully");
                }
                else
                {
                    Console.WriteLine("Could not insert");
                }

                con.Close();

                con.Open();
                Console.WriteLine("The records are.------------------------------------");
                SqlCommand cmd1 = new SqlCommand("select * from employee where empid=@ecode",con);
                cmd1.Parameters.AddWithValue("@ecode", eid);
                dr = cmd1.ExecuteReader();
                bool status = dr.HasRows;
                if (status)
                {
                    Console.WriteLine("Starting to display records");
                    while (dr.Read())
                    {
                        Console.WriteLine(dr[0] + " " + dr[1]
                          + " " + dr[2] + " " + dr[3] + " " + dr[4] + " " + dr[5]);


                    }
                }
                else
                {
                    Console.WriteLine("Failed");
                }


                //bind the c#  variables to sql parameters

               
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.Message);
            }

        }

        static void DeleteData()
        {
            try
            {
                con = getConnection();
                Console.WriteLine("Enter the Empid to delete:");
                int empid = int.Parse(Console.ReadLine());

                SqlCommand cmd1 = new SqlCommand("select * from employee where empid=@eid", con);
                cmd1.Parameters.AddWithValue("@eid", empid);
                SqlDataReader dr1 = cmd1.ExecuteReader();
                while (dr1.Read())
                {
                    for(int i = 0; i < dr1.FieldCount; i++)
                    {
                        Console.WriteLine(dr1[i]);
                    }
                }
                con.Close();
                Console.WriteLine();
                Console.WriteLine("Are you sure to delete this employee ?(Y/N)");
                string answer = Console.ReadLine();
                if(answer=="Y"|| answer == "y")
                {
                    cmd = new SqlCommand("delete from employee where empid=@eid", con);
                    cmd.Parameters.AddWithValue("@eid", empid);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    Console.WriteLine("Deleted the record");
                    con.Close();
                }
            }
            catch(SqlException e)
            {
                Console.WriteLine(e.Message);
            }
        }

        static void UpdateData()
        {
            try
            {
                con = getConnection();


                Console.WriteLine("Enter the Empid to update:");
                int empid = int.Parse(Console.ReadLine());

                SqlCommand cmd1 = new SqlCommand("select * from employee where empid=@eid", con);
                cmd1.Parameters.AddWithValue("@eid", empid);
                SqlDataReader dr1 = cmd1.ExecuteReader();
                while (dr1.Read())
                {
                    for (int i = 0; i < dr1.FieldCount; i++)
                    {
                        Console.WriteLine(dr1[i]);
                    }
                }
                dr1.Close();
                con.Close();
                Console.WriteLine();
                Console.WriteLine("enter the update details");
                Console.WriteLine("Enter the new name");
                string ename = Console.ReadLine();
                Console.WriteLine("Enter the new Salary");
                int salary = int.Parse(Console.ReadLine());
                cmd = new SqlCommand("update employee set empname=@ename,salary=@salary where empid=@eid ",con);
                cmd.Parameters.AddWithValue("@ename", ename);
                cmd.Parameters.AddWithValue("@salary", salary);
                cmd.Parameters.AddWithValue("@eid", empid);
                con.Open();
                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                    Console.WriteLine("Update success");
                else
                    Console.WriteLine("Failed");
                con.Close();
            }
            catch(SqlException e)
            {
                Console.WriteLine(e.Message);
            }

        }

    }
}
