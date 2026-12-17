using Task_1;

    DoctorService service = new DoctorService();

    Console.WriteLine("Butun hekimler");
foreach (Doctor doctor in service.GetAll())
{
    doctor.ShowInfo();
}
Console.Write("\nAxtarmaq ucun ad daxil edin: ");
string search = Console.ReadLine();
Doctor[] found = service.SearchByFullName(search);

if(found.Length == 0)
{
    Console.WriteLine("Hec bir hekim tapilmadi.");
}
else
{
    foreach (Doctor doctor in found)
    {
        doctor.ShowInfo();
    }
}
service.SortByAge();
Console.WriteLine("\n Yasa gore siralanmis ");
foreach (Doctor doctor in service.GetAll())
{
    doctor.ShowInfo();
}
double average = service.GetAverageByAge();
Console.WriteLine($"\n Orta yasi: {average:F2}");

