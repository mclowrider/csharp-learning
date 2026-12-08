
// Testing section -- use the Door class
Console.WriteLine("Create a password for this door: ");
string? pwd = Console.ReadLine();
Door myDoor = new(pwd);
Console.WriteLine(myDoor.Current);
myDoor.Act(Door.Action.Open);
Console.WriteLine(myDoor.Current);
myDoor.Act(Door.Action.Close);
Console.WriteLine(myDoor.Current);
myDoor.Act(Door.Action.Unlock);
Console.WriteLine(myDoor.Current);
myDoor.Act(Door.Action.Open);
Console.WriteLine(myDoor.Current);
myDoor.Act(Door.Action.Lock);
Console.WriteLine(myDoor.Current);
myDoor.Act(Door.Action.Close);
Console.WriteLine(myDoor.Current);
myDoor.Act(Door.Action.Lock);
Console.WriteLine(myDoor.Current);
myDoor.ChangePasscode();
myDoor.ChangePasscode();
// Testing section -- use the Door class

public class Door
{
    public State Current { get; private set; } = default;
    private string _passcode {get; set;} = "0000";

    public Door()
    {
    }
    public Door(string passcode)
    {
        _passcode = passcode;
    }

    public string ChangePasscode()
    {   
        string passcode;
        for (int i = 3; i > 0; i--){
            Console.WriteLine($"Enter the current passcode (you have {i} more attempts): ");
            passcode = Console.ReadLine();
            if (passcode == _passcode)
            {
                Console.WriteLine("Enter the new passcode: ");
                _passcode = Console.ReadLine();
                break;
            }
            else if (i > 1)
            {
                Console.WriteLine("Invalid passcode. Please, try again.");
            }
            else
            {
                break;
            }
        }
        return _passcode ?? "0000";
    }

    public State Act(Action s)
    {
        if (Current == State.Locked && s == Action.Unlock)
        {
            Console.WriteLine("Enter the passcode: ");
            string? passcode = Console.ReadLine();
            if (passcode == _passcode)
            {
                Current = State.Unlocked;
                return Current;
            }
            else
            {
                return Current;
            }
        }
        else if ((Current == State.Unlocked || Current == State.Closed) && s == Action.Lock)
        {
            Current = State.Locked;
            return Current;
        }
        else if ((Current == State.Unlocked || Current == State.Closed) && s == Action.Open)
        {
            Current = State.Open;
            return Current;
        }
        else if (Current == State.Open && s == Action.Close)
        {
            Current = State.Closed;
            return Current;
        }
        else
        {
            return Current;
        }
    }
    public enum State { Locked, Unlocked, Closed, Open};
    public enum Action { Lock, Unlock, Close, Open };
}