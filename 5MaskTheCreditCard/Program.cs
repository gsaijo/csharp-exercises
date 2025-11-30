// The challenge is to mask all but the last four digits of a credit card number (the others must be hidden with X's). This must work for card numbers of any length, including those with fewer than four digits.

string cardNumber;

do
{
    Console.WriteLine("Enter a credit card number: ");
    cardNumber = Console.ReadLine();
} while (String.IsNullOrEmpty(cardNumber));

string maskedNumber = String.Empty;

for (int index = 0; index < cardNumber.Length ; index++)
{
    if (cardNumber[index] == '-' || Char.IsWhiteSpace(cardNumber[index]) || index >= cardNumber.Length -4)
    {
        maskedNumber += cardNumber[index];
    } else
    {
        maskedNumber += 'X';
    }
}

Console.WriteLine(maskedNumber);