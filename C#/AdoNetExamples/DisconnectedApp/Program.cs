using Microsoft.Data.SqlClient;
using System.Data; //dataset, datatable, datacolumns and datarows, data relation

namespace DisconnectedApp;

internal class Program
{
    static void Main(string[] args)
    {
        //Data Source=localhost\SQLEXPRESS;Integrated Security=True;Persist Security Info=False;
        //Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;
        //Application Name="SQL Server Management Studio";Command Timeout=0

        Console.WriteLine("Disconnected Apps Examples!");
        string connectionString = "Server=SUPARSHVA96371D\\SQLEXPRESS;Database=AdoDotNetDb;Integrated Security=True;" +
            "Encrypt=True;TrustServerCertificate=True;";
        using (SqlConnection CN = new SqlConnection(connectionString)) 
        {
            using (SqlDataAdapter DA = new SqlDataAdapter("Select * from Customers", CN))
            {
                DataSet ds = new DataSet();
                DA.Fill(ds,"Customers");

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    Console.WriteLine($"CustomerId is: {row[0]} and ContactName is {row[1]} belongs to City {row[2]}");
                }

                Console.WriteLine();

               
            }
        }
         
        
    }
}
