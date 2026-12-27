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




Console.WriteLine("1. View Profile");
Console.WriteLine("2. Edit Profile");
Console.WriteLine("3. Logout");

home:
Console.Write("Enter Your Choice: ");
string choice= Console.ReadLine();
switch (choice)
{
    case "1":
        Console.WriteLine("View Profile Selected.");
        break;
    case "2":
        Console.WriteLine("Edit Profile Selected.");
        break;
    case "3":
        Console.WriteLine("Logout Selected.");
        goto login;
      default:
       Console.WriteLine("Invalid choice.");
        goto home;
}



//Console.WriteLine("Press any key to continue...");
Console.ReadLine();