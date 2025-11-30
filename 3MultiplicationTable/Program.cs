// Create a program that takes the number of rows and the number of columns as input and prints a multiplication table, where each column represents a multiplier and each row shows the results for that multiplier up to the specified limit.

int rows, columns;
bool isValid;

do
{
    Console.Write("Enter the number of rows: ");
    isValid = int.TryParse(Console.ReadLine(), out rows);
} while (!isValid);

do
{
    Console.Write("Enter the number of columns: ");
    isValid = int.TryParse(Console.ReadLine(), out columns);
} while (!isValid);

for (int row = 1; row <= rows; row++)
{
    Console.Write($"{row, 5} |");
    for (int col = 2; col <= columns; col++)
    {
        Console.Write($"{row * col, 5} |");
    }
    Console.WriteLine();
}