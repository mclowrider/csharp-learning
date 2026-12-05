
/*class Point: can: store a point in 2 dimensions, get distance from center ("origin"). Has: X and Y properties
class-collaborator -- Origin
*/

Origin origin = new Origin(0, 1);
Point point1 = new Point (8, 8);
Console.WriteLine(point1.GetPosition() + " asdasd " + origin.GetCoordinate());


public class Origin
{
    public int A { get; set; } = 0;
    public int B { get; set; } = 0;

    public (int A, int B) Coordinate => (A, B);


    public Origin()
    {
    }
    public Origin(int a, int b)
    {
        A = a;
        B = b;
    }

    public (int, int) GetCoordinate() => Coordinate;
}


public class Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point()
    {
    }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public (int, int) GetPosition() => (X, Y);
    public int DistanceFromOrigin(int a, int b, int x, int y)
    {
        int distance = (a-x) + (b-y);
        return distance;
    }

}

public class DistanceCalculator
{
    
}