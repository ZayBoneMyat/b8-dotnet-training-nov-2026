using Microsoft.Data.SqlClient;
using System.Data;

Console.WriteLine("Hello, World!");
    


SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
sqlConnectionStringBuilder.DataSource= ".";//Server Name
sqlConnectionStringBuilder.InitialCatalog = "Nov2026Db";//Database Name
sqlConnectionStringBuilder.UserID = "sa";//User ID
sqlConnectionStringBuilder.Password = "sasa@123";//Password
sqlConnectionStringBuilder.TrustServerCertificate = true;

SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
connection.Open();

//Query, Execute 

#region Read
//SqlCommand cmd= new SqlCommand("SELECT * FROM TblStudent", connection);
//SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);//Data receiver
//DataTable dt = new DataTable();
//sqlDataAdapter.Fill(dt);//execure the query and Fill the data into the DataTable


#endregion
string query = @"DELETE FROM [dbo].[TblStudent]
      WHERE StudentId = 19";
SqlCommand cmd = new SqlCommand(query,connection);
int result= cmd.ExecuteNonQuery(); //execute the query


//string message = "";
//if (result > 0)
//{
//    message="Data inserted successfully."

//}
//else
//{
//    message="Data inseted faiiled."
//}

string message = result > 0 ? "Data inserted successfully." : "Data inseted faiiled.";
Console.WriteLine(message);
connection.Close();

Console.Write("Prwss any key to exit...");
Console.ReadLine();

//Client(CLI - Console App) => Server(Db) 

//CRUD
//Create
//Read
//Update
//Delete
