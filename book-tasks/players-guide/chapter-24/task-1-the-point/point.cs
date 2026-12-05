
/*class Point: can: store a point in 2 dimensions, get distance from center ("origin"). Has: X and Y properties
class-collaborator -- Origin
*/

Origin origin = new Origin(0, 2);
Point point1 = new Point (22, -8);

Console.WriteLine(point1.DistanceFromOrigin(origin.GetPosition(), point1.GetPosition()));


public class Origin
{
    private int X { get; set; } = 0;
    private int Y { get; set; } = 0;


    public Origin()
    {
    }
    public Origin(int x, int y)
    {
        X = x;
        Y = y;
    }

    public (int, int) GetPosition() => (X, Y);

}


public class Point
{
    private int X { get; set; } = 0;
    private int Y { get; set; } = 0;

    public Point()
    {
    }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public (int, int) GetPosition() => (X, Y);
    public double DistanceFromOrigin((int a, int b) origin, (int x, int y) point) // Returns Point to Origin distance
    {
        double distance = Math.Sqrt(Math.Pow((point.Item1 - origin.Item1), 2) + Math.Pow((point.Item2 - origin.Item2), 2));
        distance = Math.Abs(distance);
        return distance;
    }

}