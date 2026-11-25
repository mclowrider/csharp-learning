
Console.BackgroundColor = ConsoleColor.Black;
Console.ForegroundColor = ConsoleColor.White;

int baseHealthManticore = 10;
int baseHealthTown = 15;
int baseDamageManticore = 1;
int baseDamageTownCannon = 1;

int currentDamageTownCannon = 1;

int InputParser(string userInput)
{
    while (true){
        if (int.TryParse(userInput, out int parsedUserInput))
        {
            return parsedUserInput;
        }
        else
        {
            return -1;
        }
    }
}

int TownCannonDamageModifier(int currentDamage, int turn)
{
    int modifiedDamage = currentDamage;

    if(turn % 3 == 0 && turn % 5 == 0)
    {
        modifiedDamage = 10;
    }
    else if (turn % 3 == 0)
    {
        modifiedDamage = 3;
    }
    else if (turn % 5 == 0)
    {
        modifiedDamage = 5;
    }

    return modifiedDamage;

}

// int positionValue = InputParser(Console.ReadLine());
// Console.WriteLine(positionValue);

int currentHealthManticore = baseHealthManticore; int currentHealthTown = baseHealthTown; 
int currentDamageManticore = baseDamageManticore;
int manticorePosition; int cannonPosition;

while (true)
{
    Console.WriteLine("\nPlayer #1, please position the Manticore (enter an integer from 0 to 100): ");
    int userOneInput = InputParser(Console.ReadLine());
    if (userOneInput >= 0 && userOneInput <= 100)
    {
        manticorePosition = userOneInput;
        Console.Clear();
        break;
    }
    else
    {
        Console.WriteLine("Invalid input. Please only enter integers ranging from 0 to 100. ");
        continue;
    }
}
// while (true)
// {
//     Console.WriteLine("\nPlayer #2, please position the your cannon (enter an integer from 0 to 100): ");
//     int userTwoInput = InputParser(Console.ReadLine());
//     if (userTwoInput >= 0 && userTwoInput <= 100)
//     {
//         cannonPosition = userTwoInput;
//         break;
//     }
//     else
//     {
//         Console.WriteLine("Invalid input. Please only enter integers ranging from 0 to 100. ");
//         continue;
//     }
// }

int turn = 1;
while (true)
{
    bool endCondition = currentHealthManticore <= 0 || currentHealthTown <= 0;
    if (endCondition){
        break;
    }

    Console.ForegroundColor = ConsoleColor.White;
    currentDamageTownCannon = TownCannonDamageModifier(baseDamageTownCannon, turn);
    Console.WriteLine($"STATUS: Current turn: {turn}    Town: {currentHealthTown}/{baseHealthTown}    Manticore: {currentHealthManticore}/{baseHealthManticore} \nExpected cannon damage: {currentDamageTownCannon}");
    Console.WriteLine("Please position your cannon: ");
    cannonPosition = InputParser(Console.ReadLine());

    if (cannonPosition == manticorePosition && cannonPosition <= 100 && cannonPosition >= 0)
    {
        currentHealthManticore = currentHealthManticore - currentDamageTownCannon;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("[Direct hit!]");
    }
    else if (cannonPosition < manticorePosition && cannonPosition <= 100 && cannonPosition >= 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("That round [fell short] of the target. ");
    }
    else if (cannonPosition > manticorePosition && cannonPosition <= 100 && cannonPosition >= 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("That round [overshot] the target. ");
    }
    else
    {
        Console.WriteLine("Invalid input. Please only enter integers ranging from 0 to 100.");
        continue;
    }

    currentHealthTown -= 1;


    turn++;
}

if (currentHealthManticore > currentHealthTown)
{
    currentHealthTown = 0; // a crutch
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"DEFEAT\nFinal results:\nRounds: {turn}\tTown: {currentHealthTown}/{baseHealthTown}\tManticore: {currentHealthManticore}/{baseHealthManticore}");
}
else if (currentHealthManticore < currentHealthTown)
{
    currentHealthManticore = 0; // a crutch
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"VICTORY\nFinal results:\nRounds: {turn}\tTown: {currentHealthTown}/{baseHealthTown}\tManticore: {currentHealthManticore}/{baseHealthManticore}");
}
