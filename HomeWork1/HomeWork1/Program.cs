// Home work 1.1

int age = 26;
const string wellcomeMessage = "Wellcome to C#";
Console.WriteLine($"Hello Reza {wellcomeMessage}");
Console.WriteLine($"Age variable is: {age}");


// Home work 1.2

Console.Write("Enter Your name:");
string name = Console.ReadLine();
Console.Write("How Old Are You? ");
string userAge = Console.ReadLine();
bool isValidAge = int.TryParse(userAge, out int result);

if (isValidAge)
{

    Console.WriteLine($"Hello, {name}. You are {result} years old.");
}
else
{
    Console.WriteLine("You entered invalid number press any key to exit");
}

Console.ReadKey();