using ConsoleApp1;

Factorial factorial = new();

while (true)
{
 Console.WriteLine("Enter a number");
    string? number = Console.ReadLine();

    if (!int.TryParse(number, out int num) || num < 0)
    {
        Console.WriteLine("Please enter a valid number");
        continue;
    }

    long res = factorial.CalculateFactorial(num);

    Console.WriteLine($"Your result: {res}");
    break;
}










