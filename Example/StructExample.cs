struct Coordinate
{
    public int x;
    public int y;

    public Coordinate(int x, int y)
    {
        this.x = x;
        this.y = y;
    }
}
public class StructExample
{
    public static void Main()
    {
        Coordinate c1 = new Coordinate(1, 2);
        Coordinate c2 = c1;  // Value copy
        c2.x = 100;

        Console.WriteLine(c1.x);  // 1 — unaffected by c2 changes
    }
}