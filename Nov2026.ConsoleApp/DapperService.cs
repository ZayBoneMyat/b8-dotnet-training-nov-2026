using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Nov2026.ConsoleApp;

    internal class DapperService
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
        using IDbConnection db= new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();

        List<StudentDt> lst = db.Query<StudentDt>("SELECT * FROM TblStudent").ToList();
        int rollNo = 0;
        foreach (StudentDt student in lst)
        {
            Console.WriteLine("Student Name: " + (++rollNo) + " - "  + student.StudentName);
        }
    }
    public void Create()
    {
        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();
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
        int result = db.Execute(query);
        string message = result > 0 ? "Data inserted successfully." : "Data inseted faiiled.";
        Console.WriteLine(message);
        db.Close();
    }
    public void Edit()
    {
        using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);
        db.Open();

        StudentDt? item = db.Query<StudentDt>("SELECT * FROM TblStudent where StudentId = 1")
                            .FirstOrDefault();

        //if (item is null)
        if(item == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }


        
           Console.WriteLine("Student Name: "+ item.StudentName);
        
    }

    public void Update()
    {

    }

    public void Delete()
    {

    }
}

