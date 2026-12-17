using Task_3;

Console.Write("Username daxil edin: ");
string username = Console.ReadLine();

Console.Write("Password daxil edin: ");
string password = Console.ReadLine();

int age;
Console.Write("Yas daxil edin: ");

while (!int.TryParse(Console.ReadLine(), out age))
{
    Console.Write("Yanlis eded! Yeniden daxil edin: ");
}

try
{
    User user = new User(username, password);
    user.Age = age;

    Console.WriteLine("User yaradildi!");
    Console.WriteLine($"Username: {user.Username}, Yas: {user.Age}");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
