// Create a program that prints numbers from 1 to N, replacing multiples of 3 with “Fizz,” multiples of 5 with “Buzz,” and multiples of both with “FizzBuzz.”

int limit;
Console.Write("Enter the limit number: ");
int.TryParse(Console.ReadLine(), out limit);

for (int list = 1; list <= limit; list++)
{
    if (list % 3 == 0 && list % 5 == 0)
    {
        Console.WriteLine("FizzBuzz");
    } else if (list % 3 == 0)
    {
        Console.WriteLine("Fizz");
    } else if (list % 5 == 0)
    {
        Console.WriteLine("Buzz");
    } else
    {
        Console.WriteLine(list);
    }
}