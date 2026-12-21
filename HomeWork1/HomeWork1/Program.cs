// Home work 1.1
Console.WriteLine("====================== Home Work 1.1 ======================");

int age = 26;
const string wellcomeMessage = "Wellcome to C#";
Console.WriteLine($"Hello Reza {wellcomeMessage}");
Console.WriteLine($"Age variable is: {age}");

// Home work 1.2
Console.WriteLine("====================== Home Work 1.2 ======================");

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

// Home work 1.3
Console.WriteLine("====================== Home Work 1.3 ======================");

int randomNumber = Random.Shared.Next(1, 11);
int counter = 5;
Console.Write("Enter an integer number: ");
int userGuess = int.Parse(Console.ReadLine());

while (userGuess != randomNumber)
{
    for (int i = 1; i < counter; i++)
    {
        Console.Write("Enter an integer number: ");
        userGuess = int.Parse(Console.ReadLine());
    }
    Console.WriteLine($"Number was {randomNumber}");
    break;

}

if (userGuess == randomNumber)
{

    Console.WriteLine("Congrats");

}

Console.WriteLine("====================== Home Work 1.4 ======================");

string secretWord = "reza";
Console.Write("Guess the word: ");
string userInput = Console.ReadLine();
int counterSecretWord = 0;

do
{
    if (secretWord != userInput)
    {

        counterSecretWord++;
        Console.WriteLine($"Wrong! try again. try number {counterSecretWord}");
        Console.Write("Guess the word: ");
        userInput = Console.ReadLine();
    }

}
while (userInput != secretWord);

if (secretWord == userInput)
{
    Console.WriteLine($"Congratulations! you guessed the word correctly in {counterSecretWord+1} try");
}

Console.WriteLine("====================== Home Work 1.5 ======================");
List<int> oddNumbers = new List<int>();
Console.Write("Enter a number: ");
bool isValidInputNumber = int.TryParse(Console.ReadLine(), out int number);

do
{
    Console.Write("Enter a number: ");
    isValidInputNumber = int.TryParse(Console.ReadLine(), out number);
}
while (!isValidInputNumber || number < 1);

if (isValidInputNumber && number > 1)
{
    for (int i = 1; i <= number; i++)
    {
        if (i % 2 == 1) oddNumbers.Add(i);
    }

    if (oddNumbers.Count > 0)
    {
        foreach (int member in oddNumbers)
        {
            Console.WriteLine(member);
        }
        Console.WriteLine($"sum of odd number(s) between 1 and {number} is {oddNumbers.Sum()}");
    }
}
else { Console.WriteLine("Invalid number"); }
Console.ReadKey();