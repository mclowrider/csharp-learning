// task 1

BoxState boxCurrent = BoxState.locked;

while (true)
{
    Console.WriteLine($"\n\nThe chest is {boxCurrent}. What do you wish to do? [lock / unlock / close / open]");
    string boxAction = Console.ReadLine();
    if (boxAction == "lock" || boxAction == "unlock" || boxAction == "close" || boxAction == "open")
    {



        if (boxAction == "lock" && boxCurrent != BoxState.locked && boxCurrent != BoxState.open)
        {
            boxCurrent = BoxState.locked;
        }

        // Lock mechanism peculiarities 
        // START
        else if (boxAction == "unlock" && (boxCurrent == BoxState.closed || boxCurrent == BoxState.unlocked))
        {
            Console.WriteLine("The lock is already open.");
            continue;
        }
        else if (boxAction == "close" && (boxCurrent == BoxState.closed || boxCurrent == BoxState.unlocked))
        {
            Console.WriteLine("The box is currently closed.");
            continue;
        }
        // Lock mechanism peculiarities 
        // END

        else if (boxAction == "unlock" && boxCurrent != BoxState.unlocked && boxCurrent != BoxState.open)
        {
            boxCurrent = BoxState.unlocked;
        }


        else if (boxAction == "close" && boxCurrent != BoxState.locked && boxCurrent != BoxState.closed)
        {
            boxCurrent = BoxState.closed;
        }


        else if (boxAction == "open" && boxCurrent != BoxState.locked && boxCurrent != BoxState.open)
        {
            boxCurrent = BoxState.open;
        }

        
        else
        {
            Console.WriteLine("Impossible action. Please, try again. ");
            continue;
        }
        
    }

    else
    {
        Console.WriteLine("Invalid input. Please, try again.");
        continue;
    }

}


enum BoxState { locked, unlocked, closed, open }

