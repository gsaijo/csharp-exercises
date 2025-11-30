// Given an array of integer scores, your task is to write a function that calculates four key metrics from this array: the best score, the worst score, the average score, and the sum of all scores.

int[] testScores = [100, 90, 30, 88, 75, 93];

Console.WriteLine("Test Scores: ");
foreach (int score in testScores)
{
    Console.Write(" " + score + ",");
}
Console.WriteLine();
Console.WriteLine();

Console.WriteLine($"The best score is: {testScores.Max()}");
Console.WriteLine($"The worst score is: {testScores.Min()}");
Console.WriteLine($"The average score is: {testScores.Average()}");
Console.WriteLine($"The sum of all scores is: {testScores.Sum()}");