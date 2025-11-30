// You must store the user’s name and age, then display both values.

Console.WriteLine("------------------------");
Console.Write("Enter your name: ");
string userName = Console.ReadLine();

Console.WriteLine("------------------------");
Console.Write("Enter your age: ");
int userAge = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("------------------------");
Console.WriteLine($"Hello {userName} you are {userAge}!");
Console.WriteLine("------------------------");
