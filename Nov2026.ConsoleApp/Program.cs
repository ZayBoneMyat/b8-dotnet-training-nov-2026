using Nov2026.ConsoleApp;
//DapperService dapperService = new DapperService();
////dapperService.Read();
//dapperService.Edit();

//login:
//Console.Write("Enter your name: ");
//string name = Console.ReadLine();

//Console.Write("Enter your Password: ");//
//string password = Console.ReadLine();

//Console.Write("Save Username? (y/n): ");
//string isSaveInput = Console.ReadLine();
//bool isSave = isSaveInput.ToLower() == "y";

//StudentServie stdService = new StudentServie();
//bool isSuccess = stdService.Login(name, password, isSave);

//if (!isSuccess)
//{
//    goto login;
//}




//Console.WriteLine("1. View Profile");
//Console.WriteLine("2. Edit Profile");
//Console.WriteLine("3. Logout");

//home:
//Console.Write("Enter Your Choice: ");
//string choice= Console.ReadLine();
//switch (choice)
//{
//    case "1":
//        Console.WriteLine("View Profile Selected.");
//        break;
//    case "2":
//        Console.WriteLine("Edit Profile Selected.");
//        break;
//    case "3":
//        Console.WriteLine("Logout Selected.");
//        goto login;
//      default:
//       Console.WriteLine("Invalid choice.");
//        goto home;
//}





List<Property> properties = new List<Property>()
{
    new Property()
    {
        PropertyID = 1,
        PropertyName = "Student House",
        Location = "Hlaing",
        MonthlyRent = 150000,
        RoomType = "Single",
        AvailableRooms = 3
    },

    new Property()
    {
        PropertyID = 2,
        PropertyName = "Campus Residence",
        Location = "Kamayut",
        MonthlyRent = 200000,
        RoomType = "Shared",
        AvailableRooms = 5
    },

    new Property()
    {
        PropertyID = 3,
        PropertyName = "Green Home",
        Location = "Insein",
        MonthlyRent = 120000,
        RoomType = "Single",
        AvailableRooms = 2
    }
};

Console.WriteLine("===== STAY NEAR =====");
Console.WriteLine("1. View All Accommodations");
Console.WriteLine("2. Search by Property Name");
Console.WriteLine("3. Search by Location");

Console.Write("Choose Option: ");
int choice = Convert.ToInt32(Console.ReadLine());

if (choice == 1)
{
    foreach (Property p in properties)
    {
        DisplayProperty(p);
    }
}
else if (choice == 2)
{
    PropertyName:
    Console.Write("Enter Property Name: ");
    string name = Console.ReadLine();

    bool found = false;

    foreach (Property p in properties)
    {
        if (p.PropertyName.ToLower().Contains(name.ToLower()))
        {
            DisplayProperty(p);
            found = true;
        }
    }

    if (!found)
    {
        Console.WriteLine("No Property Found!");
        goto PropertyName;
    }
}
else if (choice == 3)
{
    Town:
    Console.Write("Enter Township: ");
    string location = Console.ReadLine();

    bool found = false;

    foreach (Property p in properties)
    {
        if (p.Location.ToLower() == location.ToLower())
        {
            DisplayProperty(p);
            found = true;
        }
    }

    if (!found)
    {
        Console.WriteLine("No Property Found!");
        goto Town;
    }
}
else
{
    Console.WriteLine("Invalid Choice!");
}

void DisplayProperty(Property p)
{
    Console.WriteLine("Property ID: " + p.PropertyID);
    Console.WriteLine("Name: " + p.PropertyName);
    Console.WriteLine("Location: " + p.Location);
    Console.WriteLine("Monthly Rent: " + p.MonthlyRent);
    Console.WriteLine("Room Type: " + p.RoomType);
    Console.WriteLine("Available Rooms: " + p.AvailableRooms);
}

Console.WriteLine("Press any key to continue...");
Console.ReadLine();