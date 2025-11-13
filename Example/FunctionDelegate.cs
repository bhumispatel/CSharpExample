public class FunctionDelegate
{
    static int SumMethod(int x, int y)
    {
        return x + y;
    }
    public static void Main()
    {
        Func<int, int, int> add = SumMethod;
        Console.WriteLine(add(10, 20));
        Func<int> getRandomNumber = () => new Random().Next(1, 100);

        Func<int, int, int> Sum = (x, y) => x + y;

        Console.WriteLine(getRandomNumber());

        Console.WriteLine(Sum(10, 20));
    }
}