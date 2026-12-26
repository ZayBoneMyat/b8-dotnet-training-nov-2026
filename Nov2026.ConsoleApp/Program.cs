using Nov2026.ConsoleApp;
//DapperService dapperService = new DapperService();
////dapperService.Read();
//dapperService.Edit();

login:
Console.Write("Enter your name: ");
string name = Console.ReadLine();

Console.Write("Enter your Password: ");//
string password = Console.ReadLine();

Console.Write("Save Username? (y/n): ");
string isSaveInput = Console.ReadLine();
bool isSave = isSaveInput.ToLower() == "y";

StudentServie stdService = new StudentServie();
bool isSuccess = stdService.Login(name, password, isSave);

if (!isSuccess)
{
    goto login;
}



Console.WriteLine("Press any key to continue...");
Console.ReadLine();