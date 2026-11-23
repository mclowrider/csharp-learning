
Console.BackgroundColor = ConsoleColor.Black;
Console.ForegroundColor = ConsoleColor.Yellow;
int number;
int numberInRange;

int InputParser(string input)
{
    if (int.TryParse(input, out int parsedInput))
    {
        return parsedInput;
    }
    else
    {
        return 0;
    }
}



int AskForANumber (string systemTextInput)
{
    Console.WriteLine(systemTextInput);
    
    while (true){
        string userInput = Console.ReadLine();
        if (int.TryParse(userInput, out number)){
            return number;
        }
        else
        {
            Console.WriteLine("Invalid input. Please only enter integers. ");
            continue;
        }
    }
}



int AskForANumberInRange (string systemTextInput, int min, int max)
{
    Console.WriteLine(systemTextInput);
    Console.WriteLine($"Min value: {min}\nMax value: {max}");

    while (true){
        string userInput = Console.ReadLine();
        if (InputParser(userInput) <= max && InputParser(userInput) >= min)
        {
            numberInRange = InputParser(userInput);
            return numberInRange;
        }
        else
        {
            Console.WriteLine("Please only enter integers within the given range. ");
            continue;
        }
    }
}


// while (true)
// {
//     Console.ForegroundColor = ConsoleColor.Yellow;
//     AskForANumber("Try to guess a number between 1 and 100: ");
//     if (number == 33)
//     {
//         Console.ForegroundColor = ConsoleColor.Green;
//         Console.WriteLine($"{number} is correct! Congratulations!");
//         break;
//     }
//     else
//     {
//         Console.ForegroundColor = ConsoleColor.Red;
//         Console.WriteLine($"{number} is wrong! Try again.");
//         continue;
//     }
// }


while (true)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    AskForANumberInRange("Enter a number between 27 and 66: ", 27, 66);
    if (numberInRange == 33)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{numberInRange} is correct! Congratulations!");
        break;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"{numberInRange} is wrong! Try again.");
        continue;
    }
}