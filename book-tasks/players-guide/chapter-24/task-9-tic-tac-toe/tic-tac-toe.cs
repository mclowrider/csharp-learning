// Console.WriteLine("""
//     | X |
//  ---+---+---
//     | O | X
//  ---+---+---
//   0 |   |
// """);


Player player1 = new(1);
Player player2 = new(2);
Game currentGame = new(player1, player2);

public class Game
{
    public Game(Player current1, Player current2)
    {
        Player[] players = {current1, current2}; // switching turns
        while (true)
        {   
            if (Ended())
            {
                break;
            }
            Round.DisplayBoard();
            Round.Move(players[0]);
            Array.Reverse(players);

        }
    }

    // TODO; Add win conditions and a title screen.
    private bool Ended()
    {
        // X wins
        return false;
        // O wins
    }
}

public static class Round
{

    public static void DisplayBoard()
    {
        char[] p = Board._positionList;
        Console.WriteLine($"""
        Current board:
          {p[0]} | {p[1]} | {p[2]} 
         ---+---+---
          {p[3]} | {p[4]} | {p[5]}
         ---+---+---
          {p[6]} | {p[7]} | {p[8]}
        Next move? (1-9, left-to-right, top-to-bottom) 
        """);
    }

    public static void Move(Player current) // parses and stores current player input in Board._positionList[]
    {
        while (true)
        {
            
            bool parsed = Int32.TryParse(Console.ReadLine(), out int m);
            if (!parsed || m > 9 || m < 1)
            {
                Console.WriteLine("Please enter a valid integer from 1 to 9.");
                continue;
            }
            m -= 1;
            if (Board._positionList[m] == ' ')
            {
                Board._positionList[m] = current.PlayerSymbol.ToString()[0];
                return;
            }
            else if (Board._positionList[m] != ' ')
            {
                Console.WriteLine("This square is already occupied.");
                continue;
            }
            else
            {
                continue;
            }

        }
    }
}

public static class Board
{
    public static char[] _positionList = {' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' '};
}

public class Player
{
    public Type PlayerSymbol { get; private set; } = Type.X;

    public Player(int oneOrTwo) // casting because I am a wizard
    {
        
        if ((Make)oneOrTwo == Make.One)
        {
            PlayerSymbol = Type.X;
        }
        else if ((Make)oneOrTwo == Make.Two)
        {
            PlayerSymbol = Type.O;
        }

    }

    public enum Make {One = 1, Two = 2}; // Player 1 or Player 2; choose
    public enum Type {X, O};
}