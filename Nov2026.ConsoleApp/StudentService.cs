using System;
using System.Collections.Generic;
using System.Text;

namespace Nov2026.ConsoleApp
{
        internal class StudentServie
        {
        public bool Login(string username,string password,bool isSave=false)
        {
            Console.WriteLine("hello mf");
            Console.WriteLine($"Username is {username}");

            if(username=="mgmg" && password=="mgmg@123")
            {
                if (isSave)
                {
                    Console.WriteLine("Usernmae saved.");
                }
                Console.WriteLine("Login Successful");//
                return true;
            }
            else
            {
                Console.WriteLine("Invalid Credentials");
                return false;
            }



        }

        }
}
