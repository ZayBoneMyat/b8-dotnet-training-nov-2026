using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Nov2026.ConsoleApp;

    internal class AdoDotNetService
    {
    SqlConnectionStringBuilder _sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
    { 
        DataSource = ".",//Server Name
        InitialCatalog = "Nov2026Db",//Database Name
        UserID = "sa",//User ID
        Password = "sasa@123",//Password
        TrustServerCertificate = true
    };



    public void Read() 
    {
        SqlConnection connection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        connection.Open();
        SqlCommand cmd = new SqlCommand("SELECT * FROM TblStudent", connection);
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(cmd);//Data receiver
        DataTable dt = new DataTable();
        sqlDataAdapter.Fill(dt);
        connection.Close();

        //DataSet
        //DataTable
        //DataRow
        //DataColumn
        int rowNo = 0;
        foreach (DataRow dr in dt.Rows)
        {
            Console.WriteLine("Student Name: " + (++rowNo) + ". " + dr["StudentName"] );
        }

    }
    public void Create()
    {
        SqlConnection connection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        connection.Open();
        string query = @"INSERT INTO [dbo].[TblStudent]
           ([StudentName]
           ,[Address]
           ,[DirthOfBirth]
           ,[Gender]
           ,[MobileNo]
           ,[Email]
           ,[FartherName]
           ,[CreatedDateTime]
           ,[CreatedBy]
           ,[ModifiedDateTime]
           ,[ModifiedBy]
           ,[DeleteFlag])
     VALUES
           (N'Aung Min Htet'
           ,N'No. 45, Pyay Road, Yangon'
           ,'2004-05-14 00:00:00'
           ,'Male'
           ,'09451234567'
           ,'aung.minhtet@example.com'
           ,N'U Kyaw Htet'
           ,GETDATE()
           ,'admin'
           ,NULL
           ,NULL
           ,0);";
        SqlCommand cmd = new SqlCommand(query, connection);
        int result = cmd.ExecuteNonQuery(); //execute the query
        string message = result > 0 ? "Data inserted successfully." : "Data inseted faiiled.";
        Console.WriteLine(message);
        connection.Close();
    }
    public void Edit()
    {
        SqlConnection connection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        connection.Open();
        connection.Close();
    }

    public void Update() 
    {
        SqlConnection connection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        connection.Open();
        connection.Close();
    }

    public void Delete() 
    {
        SqlConnection connection = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        connection.Open();
        connection.Close();
    }

}

