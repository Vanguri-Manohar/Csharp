using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace Building_Datasets
{
    class DataSets_Manipulations
    {
        static void Main()
        {
            DataSet_Ops();
            Console.Read();
        }
        public static void DataSet_Ops()
        {
            DataTable tableCust = new DataTable("Customers");
            tableCust.Columns.Add("CustomerId", typeof(int));
            tableCust.Columns.Add("CustomerName", typeof(string));
            tableCust.Columns.Add("AID", typeof(int));

            tableCust.Columns["AID"].AutoIncrement = true;
            tableCust.Columns["AID"].AutoIncrementSeed = 5;
            tableCust.Columns["AID"].AutoIncrementStep = 5;

            //populate data

            DataRow row = tableCust.NewRow();
            row["CustomerId"] = 1;
            row["CustomerName"] = "Infinite Ltd.";

            tableCust.Rows.Add(row);
            row = tableCust.NewRow();
            row["CustomerId"] = 4;
            row["CustomerName"] = "CTS.Ltd";

            tableCust.Rows.Add(row);
            row = tableCust.NewRow();
            row["CustomerId"] = 3;
            row["CustomerName"] = "Infosys Ltd.";

            tableCust.Rows.Add(row);
            row = tableCust.NewRow();
            row["CustomerId"] = 2;
            row["CustomerName"] = "TCS Ltd.";

            tableCust.Rows.Add(row);

            DataTable tableOrders = new DataTable("Orders");

            tableOrders.Columns.Add("OrderId",typeof(int));
            tableOrders.Columns.Add("OrderValue",typeof(decimal));

            DataRow r = tableOrders.NewRow();
            r["OrderId"] = 100;
            r["OrderValue"] = 25000.75;

            tableOrders.Rows.Add(r);

            //sorting
            tableCust.DefaultView.Sort = "CustomerId DESC";

            //modifying data in datatable

            tableCust.Rows[2]["CustomerName"] = "Wipro";
            tableCust.AcceptChanges();
            //filtering

            DataRow[] result = tableCust.Select("CustomerId > 2","CustomerId DESC");

            //converting the datatable to the list

            List<DataRow> dtlist = tableCust.AsEnumerable().ToList();

            //var custList = tableCust.AsEnumerable().Select(r1 => new Customers
            //{
            //    CustomerId = r1.Field<int>("CustomerId"),
            //    CustomerName = r1.Field<string>("CustomerName")

            //}).ToList();

            foreach(DataRow var1 in result)
            {
                Console.WriteLine(var1["CustomerId"]+ " "+ var1["CustomerName"]);
            }
            Console.WriteLine("-----------");
            foreach (DataRowView var1 in tableCust.DefaultView)
            {
                Console.WriteLine(var1["CustomerId"] + " " + var1["CustomerName"]);
            }

            DataSet ds = new DataSet("CustOrders");
            ds.Tables.Add(tableCust);
            ds.Tables.Add(tableOrders);
            Console.WriteLine(ds.GetXml());

        }

    }
}
