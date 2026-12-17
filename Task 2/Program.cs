using Task_2_Practice;

Calculation calculation = new Calculation();

double number1;
Console.Write("Birinci ededi daxil edin: ");

while (!double.TryParse(Console.ReadLine(), out number1))
{
    Console.Write("Yanlis eded! Yeniden daxil edin: ");
}

Console.Write("Operation daxil edin (+, -, *, /): ");
string? operation = Console.ReadLine();

while (operation != "+" && operation != "-" && operation != "*" && operation != "/")
{
    Console.Write("Yanlis operation! Yeniden daxil edin: ");
    operation = Console.ReadLine();
}

double number2;
Console.Write("Ikinci ededi daxil edin: ");

while (!double.TryParse(Console.ReadLine(), out number2) || (operation == "/" && number2 == 0))
{
    Console.Write("Yanlis eded ve ya sifira bolme! Yeniden daxil edin: ");
}

double result = calculation.Calculator(number1, number2,operation);
Console.WriteLine($"Netice: {result}");