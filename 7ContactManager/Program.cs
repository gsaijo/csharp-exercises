// Create a simple Contact Manager application using a dictionary, where contact names are keys and phone numbers are values. The application must handle adding, retrieving, updating, deleting, and viewing all contacts

bool exit = false;
Dictionary<string, string> phoneBook = [];
phoneBook.Add("Teste", "11 99678-2233");

do
{
    Console.WriteLine("\n 1. Add Contact \n 2. View Contact \n 3. Update Contact \n 4. Delete Contact \n 5. View Contact \n 6. Exit \n");
    Console.Write("Enter choice: ");
    string? choice = Console.ReadLine();

    if (choice.Equals("6"))
    {
        exit = true;
    } else if (choice.Equals("1"))
    {
        Console.Write("Enter name: ");
        string? name = Console.ReadLine();
        Console.Write("Enter phone number: ");
        string? phoneNumber = Console.ReadLine();
        phoneBook.Add(name, phoneNumber);
    } else if (choice.Equals("2"))
    {
        Console.Write("Enter name: ");
        string? name = Console.ReadLine();
        if (phoneBook.ContainsKey(name))
        {
            Console.WriteLine($"\nName: {name} \nPhone number: {phoneBook[name]}");
        } else
        {
            Console.WriteLine("Contact not found.");
        }
    } else if (choice.Equals("3"))
    {
        Console.Write("Enter name: ");
        string? name = Console.ReadLine();
        if (phoneBook.ContainsKey(name))
        {
            Console.Write("Enter new phone number: ");
            string? phoneNumber = Console.ReadLine();
            phoneBook[name] = phoneNumber;
        } else
        {
            Console.WriteLine("Contact not found.");
        }
    } else if (choice.Equals("4"))
    {
        Console.Write("Enter name: ");
        string? name = Console.ReadLine();
        if (phoneBook.ContainsKey(name))
        {
            phoneBook.Remove(name);
        } else
        {
            Console.WriteLine("Contact not found.");
        }
    } else if (choice.Equals("5"))
    {
        foreach (KeyValuePair<string, string> contact in phoneBook)
        {
            Console.WriteLine("-------------------------------");
            Console.WriteLine($"Name: {contact.Key} \nPhone number: {contact.Value}");
            Console.WriteLine("-------------------------------");
        }
    }

} while (exit == false);