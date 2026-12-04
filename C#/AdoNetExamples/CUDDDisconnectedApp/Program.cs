using Microsoft.Data.SqlClient;
using System.Data;

namespace CUDDDisconnectedApp;

/// <summary>
/// we do have rowsttate which gives the state of row - modified, delete, inserted and unchanged
/// </summary>

internal class Program
{
    static void Main(string[] args)
    {
        //Data Source=localhost\SQLEXPRESS;Integrated Security=True;Persist Security Info=False;
        //Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;
        //Application Name="SQL Server Management Studio";Command Timeout=0

        Console.WriteLine("Disconnected Insert/Update/Delete Apps Examples!");
        string connectionString = "Server=SUPARSHVA96371D\\SQLEXPRESS;Database=DisconnectedCrudApp;Integrated Security=True;" +
            "Encrypt=True;TrustServerCertificate=True;";

        //using (SqlConnection CN = new SqlConnection(connectionString))
        //{
        //    using (SqlDataAdapter DA = new SqlDataAdapter("Select * from Customers", CN))
        //    {
        //        SqlCommandBuilder cmd_bld = new SqlCommandBuilder(DA);
        //        DataSet ds = new DataSet();
        //        DA.Fill(ds, "Customers");

        //        foreach (DataRow row in ds.Tables[0].Rows)
        //        {
        //            Console.WriteLine($"CustomerId is: {row[0]} and ContactName is {row[1]} belongs to City {row[2]}");
        //        }

        //        //Console.WriteLine("Inserting a row in datatable!");

        //        //DataRow newRow = ds.Tables[0].NewRow();
        //        //newRow["ContactName"] = "John Rambo";
        //        //newRow["City"] = "London";
        //        //ds.Tables[0].Rows.Add(newRow);
        //        //DA.Update(ds.Tables[0]);


        //        //Console.WriteLine("Updating existing row in datatable!");
        //        //DataRow existingRow = ds.Tables[0].Rows[5];
        //        //existingRow["ContactName"] = "Jenny";
        //        //DA.Update(ds.Tables[0]);


        //        //Console.WriteLine("Deleting existing row in datatable!");
        //        //ds.Tables[0].Rows[5].Delete();
        //        //DA.Update(ds.Tables[0]);


        //    }
        //}


        Console.WriteLine();
        using (SqlConnection CN = new SqlConnection(connectionString))
        {
            using (SqlDataAdapter DA = new SqlDataAdapter("Select * from Categories", CN))
            {
                SqlCommandBuilder cmd_bld = new SqlCommandBuilder(DA);
                DataSet ds = new DataSet();
                DA.Fill(ds, "Category");

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Console.WriteLine($"Category is: {row[0]} and CategoryName is {row[1]}");
                }

                //Console.WriteLine("Inserting a row in datatable!");

                //DataRow newRow = ds.Tables[0].NewRow();
                //newRow["CategoryName"] = "Electrical";
                //ds.Tables[0].Rows.Add(newRow);
                //DA.Update(ds.Tables[0]);

                //Console.WriteLine("Updating existing row in datatable!");
                //DataRow existingRow = ds.Tables[0].Rows[0];
                //existingRow["CategoryName"] = "Cooking";
                //DA.Update(ds.Tables[0]);


                //Console.WriteLine("Deleting existing row in datatable!");
                //ds.Tables[0].Rows[0].Delete();
                //DA.Update(ds.Tables[0]);

            }


        }



        Console.WriteLine();
        using (SqlConnection CN = new SqlConnection(connectionString))
        {
            using (SqlDataAdapter DA = new SqlDataAdapter("Select * from Products", CN))
            {
                SqlCommandBuilder cmd_bld = new SqlCommandBuilder(DA);
                DataSet ds = new DataSet();
                DA.Fill(ds, "Product");

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Console.WriteLine($"Product is: {row[0]} and ProductName is {row[1]}");
                }

                //Console.WriteLine("Inserting a row in datatable!");

                //DataRow newRow = ds.Tables[0].NewRow();
                //newRow["ProductName"] = "Geyser";
                //newRow["Price"] = 12000;
                //newRow["CategoryId"] = 1;
                //ds.Tables[0].Rows.Add(newRow);
                //DA.Update(ds.Tables[0]);

                //Console.WriteLine("Updating existing row in datatable!");
                //DataRow existingRow = ds.Tables[0].Rows[0];
                //existingRow["Price"] = 120;
                //existingRow["CategoryId"] = 2;
                //DA.Update(ds.Tables[0]);


                //Console.WriteLine("Deleting existing row in datatable!");
                //ds.Tables[0].Rows[0].Delete();
                //DA.Update(ds.Tables[0]);

            }
        }


    }
}
